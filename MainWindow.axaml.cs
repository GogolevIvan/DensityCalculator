using Avalonia.Controls;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace DensityCalculator
{

    public partial class MainWindow : Window
    {
        List<(string Name, double MinDensity, double MaxDensity)> materialCategories = new List<(string Name, double MinDensity, double MaxDensity)>
{
    ("Сверхлёгкие", 0.0, 1.0),
    ("Лёгкие", 1.0, 2.5),
    ("Средней тяжести", 2.5, 5.0),
    ("Тяжёлые", 5.0, 10.0),
    ("Сверхтяжёлые", 10.0, double.MaxValue)
};
        public MainWindow()
        {
            InitializeComponent();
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

        private void Button_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            if (!TryParsePositiveDouble(InputM.Text, "Масса", out double m_value, out string error)
                || !TryParsePositiveDouble(InputV.Text, "Объем", out double v_value, out error))
            {
                result.Text = error;
                return;
            }
            string? detail = InputD.Text;
            double m = Convert.ToSingle(InputM.Text);
            double v = Convert.ToSingle(InputV.Text);
            if (string.IsNullOrWhiteSpace(detail))
            {
                result.Text = "Введите значение.";
                return;
            }


            if (calc.IsChecked == true)
            {
                double p = m / v;
                result.Text = $"{Convert.ToString(p)} (г/см³)";
                FormulaText.Text = "Плотность (г/см³) = Масса (г) / Объём (см³)";
            }
            else if (transfer.IsChecked == true)
            {
                double p_kg = (m / v) * 1000;
                result.Text = $"{Convert.ToString(p_kg)} (кг/м³)";
                FormulaText.Text = "Плотность (кг/м³) = (Масса (г) / Объём (см³)) × 1000";
            }
            else if (material.IsChecked == true)
            {
                double p = m / v;
                var category = materialCategories.Find(x => p >= x.MinDensity && p < x.MaxDensity);
                result.Text = $"Категория {category.Name}";
                FormulaText.Text = "Условие категории: Минимальная плотность ≤ Плотность < Максимальная плотность";
            }
        }
    }
}