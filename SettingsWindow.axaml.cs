using Avalonia.Controls;
using Avalonia.Media;
using System.IO;

namespace DensityCalculator
{
    public record SettingsResult(bool IsApplied, int WidthValue, IBrush Color);
    public partial class SettingsWindow : Window
    {
        public const int MinWidthValue = 400;
        public const int MaxWidthValue = 1600;

        public SettingsWindow() : this(700, Brushes.Silver)
        {
        }

        public SettingsWindow(int currentWidth, IBrush? currentColor)
        {
            InitializeComponent();
            DataContext = this;

            WidthValue = currentWidth;
            Color = currentColor ?? Brushes.Silver;
            WidthInput.Text = currentWidth.ToString();

            Color? current = (currentColor as ISolidColorBrush)?.Color;
            if (current == Colors.LightBlue) BlueRadio.IsChecked = true;
            else if (current == Colors.LightGreen) GreenRadio.IsChecked = true;
            else SilverRadio.IsChecked = true;
        }

        public int WidthValue { get; set; } = 700;
        public bool IsApplied { get; private set; }
        public IBrush Color { get; private set; } = Brushes.Silver;

        private SettingsResult CreateResult()
        {
            return new SettingsResult(
                IsApplied,
                WidthValue,
                Color
            );
        }

        public static bool IsWidthValid(int width) => width >= MinWidthValue && width <= MaxWidthValue;

        public static SettingsResult? LoadFromFile(string path = "settings.txt")
        {
            if (!File.Exists(path)) return null;

            var lines = File.ReadAllLines(path);
            if (lines.Length < 2) return null;

            if (int.TryParse(lines[0], out int width) && IsWidthValid(width) &&
                Avalonia.Media.Color.TryParse(lines[1].Trim(), out var color))
            {
                return new SettingsResult(true, width, new SolidColorBrush(color));
            }

            return null;
        }

        private void Button_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            if (!int.TryParse(WidthInput.Text?.Trim(), out int width) || !IsWidthValid(width))
            {
                ErrorText.Text = $"Ширина окна должна быть целым числом от {MinWidthValue} до {MaxWidthValue}.";
                return;
            }

            Color selected = Colors.Silver;
            if (BlueRadio.IsChecked == true)
            {
                selected = Colors.LightBlue;
            }
            else if (GreenRadio.IsChecked == true)
            {
                selected = Colors.LightGreen;
            }

            WidthValue = width;
            Color = new SolidColorBrush(selected);
            IsApplied = true;

            using (var writer = new StreamWriter("settings.txt", append: false))
            {
                writer.WriteLine(WidthValue);
                writer.WriteLine(selected.ToString());
            }
            Close(CreateResult());
        }

        private void Cancel_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            IsApplied = false;
            Close(CreateResult());
        }
    }
}
