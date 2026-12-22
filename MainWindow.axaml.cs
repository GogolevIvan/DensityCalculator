using Avalonia.Controls;
using Avalonia.Interactivity;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace DensityCalculator
{
    public partial class MainWindow : Window
    {

        private readonly List<(string Name, double MinDensity, double MaxDensity)> _materialCategories = new()
        {
            ("Сверхлёгкие", 0.0, 1.0),
            ("Лёгкие", 1.0, 2.5),
            ("Средней тяжести", 2.5, 5.0),
            ("Тяжёлые", 5.0, 10.0),
            ("Сверхтяжёлые", 10.0, double.MaxValue)
        };

        private string _mode = "Calc";

        public bool IsCalcSelected { get => _mode == "Calc"; set { if (value) { _mode = "Calc"; Calculate(); } } }
        public bool IsTransferSelected { get => _mode == "Transfer"; set { if (value) { _mode = "Transfer"; Calculate(); } } }
        public bool IsCategorySelected { get => _mode == "Category"; set { if (value) { _mode = "Category"; Calculate(); } } }

        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;

            if (File.Exists("settings.txt"))
            {
                var saved = SettingsWindow.LoadFromFile();
                if (saved != null)
                {
                    Width = saved.WidthValue;
                    Background = saved.Color;
                }
            }
        }

        private async void Settings_Click(object? sender, RoutedEventArgs e)
        {
            var window = new SettingsWindow((int)Width, Background);
            var settingsResult = await window.ShowDialog<SettingsResult?>(this);
            if (settingsResult is { IsApplied: true })
            {
                Width = settingsResult.WidthValue;
                Background = settingsResult.Color;
            }
        }

        private void Calculate()
        {
            if (result == null || FormulaBlock == null) return;

            if (!TryParsePositiveDouble(InputM.Text, "Масса", out double m, out string error)
                || !TryParsePositiveDouble(InputV.Text, "Объем", out double v, out error))
            {
                result.Text = error;
                FormulaBlock.Text = "отсутствует";
                return;
            }

            if (string.IsNullOrWhiteSpace(InputD.Text))
            {
                result.Text = "Введите название детали.";
                FormulaBlock.Text = "отсутствует";
                return;
            }

            string prefix = $"Деталь {InputD.Text}: ";

            if (IsCalcSelected)
            {
                double p = m / v;
                result.Text = $"{prefix}{p} (г/см³)";
                FormulaBlock.Text = "Плотность (г/см³) = Масса (г) / Объём (см³)";
            }
            else if (IsTransferSelected)
            {
                double p_kg = (m / v) * 1000;
                result.Text = $"{prefix}{p_kg} (кг/м³)";
                FormulaBlock.Text = "Плотность (кг/м³) = (Масса (г) / Объём (см³)) × 1000";
            }
            else if (IsCategorySelected)
            {
                double p = m / v;
                var category = _materialCategories.Find(x => p >= x.MinDensity && p < x.MaxDensity);
                result.Text = !string.IsNullOrEmpty(category.Name)
                    ? $"{prefix}Категория {category.Name}"
                    : "Категория не найдена";
                FormulaBlock.Text = "Условие категории: Минимальная плотность ≤ Плотность < Максимальная плотность";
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
    }
}
