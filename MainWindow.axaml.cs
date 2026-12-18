using Avalonia.Controls;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;

namespace DensityCalculator
{

    public partial class MainWindow : Window, INotifyPropertyChanged
    {
        List<(string Name, double MinDensity, double MaxDensity)> materialCategories = new List<(string Name, double MinDensity, double MaxDensity)>
        {
        ("Сверхлёгкие", 0.0, 1.0),
        ("Лёгкие", 1.0, 2.5),
        ("Средней тяжести", 2.5, 5.0),
        ("Тяжёлые", 5.0, 10.0),
        ("Сверхтяжёлые", 10.0, double.MaxValue)
        };
        private Button? _activeButton;

        private string _massText = string.Empty;
        private string _volumeText = string.Empty;
        private string _detailText = string.Empty;

        private string _resultText = string.Empty;
        private string _formulaText = string.Empty;

        public string MassText
        {
            get => _massText;
            set { if (_massText != value) { _massText = value; OnPropertyChanged(); Calculate(); } }
        }

        public string VolumeText
        {
            get => _volumeText;
            set { if (_volumeText != value) { _volumeText = value; OnPropertyChanged(); Calculate(); } }
        }

        public string DetailText
        {
            get => _detailText;
            set { if (_detailText != value) { _detailText = value; OnPropertyChanged(); Calculate(); } }
        }

        private string _currentOperation = string.Empty;

        public string CurrentOperation
        {
            get => _currentOperation;
            set
            {
                if (_currentOperation == value) return;
                _currentOperation = value;

                UpdateOperationUi(value);
                OnPropertyChanged();
                Calculate();
            }
        }

        public string ResultText
        {
            get => _resultText;
            private set { if (_resultText != value) { _resultText = value; OnPropertyChanged(); } }
        }

        public string FormulaText
        {
            get => _formulaText;
            private set { if (_formulaText != value) { _formulaText = value; OnPropertyChanged(); } }
        }

        public MainWindow()
        {
            InitializeComponent();
            if (File.Exists("settings.txt"))
            {
                var saved = SettingsWindow.LoadFromFile();
                if (saved != null)
                {
                    Width = saved.WidthValue;
                    Background = saved.Color;
                }
            }
            CurrentOperation = "Calc";
            DataContext = this;
        }

        private async void Settings_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            var window = new SettingsWindow();
            var result = await window.ShowDialog<SettingsResult>(this);
            if (result.IsApplied)
            {
                Width = result.WidthValue;
                Background = result.Color;
            }
        }

        private void OnSelectOperation(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            if (sender is Control { Tag: string operation })
            {
                CurrentOperation = operation;
            }
        }

        private void UpdateOperationUi(string operation)
        {
            _activeButton?.Classes.Remove("active");

            var targetButton = InstrumentsPanel.Children
                .OfType<Button>()
                .FirstOrDefault(b => b.Tag?.ToString() == operation);

            if (targetButton != null)
            {
                targetButton.Classes.Add("active");
                _activeButton = targetButton;
            }

            var targetMenuItem = MenuPanel.Items
                .OfType<MenuItem>()
                .FirstOrDefault(m => m.Tag?.ToString() == operation);

            if (targetMenuItem != null)
            {
                targetMenuItem.IsChecked = true;
            }
        }

        private bool TryParsePositiveDouble(string? input, string fieldName, out double value, out string errorMessage)
        {
            value = 0;

            if (string.IsNullOrWhiteSpace(input))
            {
                errorMessage = $"Поле «{fieldName}» не должно быть пустым.";
                return false;
            }

            string normalized = input.Trim().Replace(',', '.');

            if (!double.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out value)
            || !double.IsFinite(value))
            {
                errorMessage = $"Поле «{fieldName}»: введите корректное число.";
                return false;
            }

            if (value <= 0)
            {
                errorMessage = $"Поле «{fieldName}» должно быть больше нуля.";
                return false;
            }

            errorMessage = string.Empty;
            return true;
        }
        private void Calculate()
        {
            if (!TryParsePositiveDouble(MassText, "Масса", out double m, out string error)
             || !TryParsePositiveDouble(VolumeText, "Объем", out double v, out error))
            {
                ResultText = error;
                FormulaText = string.Empty;
                return;
            }

            if (string.IsNullOrWhiteSpace(DetailText))
            {
                ResultText = "Введите название детали.";
                FormulaText = string.Empty;
                return;
            }
            ResultText = $"Деталь {DetailText}: ";
            switch (CurrentOperation)
            {
                case "Calc":
                    {
                        double p = m / v;
                        ResultText += $"{p} (г/см³)";
                        FormulaText = "Плотность (г/см³) = Масса (г) / Объём (см³)";
                        break;
                    }
                case "Transfer":
                    {
                        double p_kg = (m / v) * 1000;
                        ResultText += $"{p_kg} (кг/м³)";
                        FormulaText = $"Плотность (кг/м³) = (Масса (г) / Объём (см³)) × 1000";
                        break;
                    }
                case "Category":
                    {
                        double p = m / v;
                        var category = materialCategories.Find(x => p >= x.MinDensity && p < x.MaxDensity);
                        ResultText = !string.IsNullOrEmpty(category.Name)
             ? $"{ResultText} Категория {category.Name}"
             : "Категория не найдена";
                        FormulaText = "Условие категории: Минимальная плотность ≤ Плотность < Максимальная плотность";
                        break;
                    }
            }
        }
        public new event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}