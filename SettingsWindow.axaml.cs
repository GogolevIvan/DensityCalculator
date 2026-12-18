using Avalonia.Controls;
using Avalonia.Media;
using System.IO;

namespace DensityCalculator
{
    public record SettingsResult(bool IsApplied, int WidthValue, IBrush Color);
    public partial class SettingsWindow : Window
    {
        public SettingsWindow()
        {
            InitializeComponent();
            DataContext = this;
        }

        public int WidthValue { get; set; } = 700;
        public bool IsApplied { get; private set; }
        public IBrush Color { get; private set; }

        private SettingsResult CreateResult()
        {
            return new SettingsResult(
                IsApplied,
                WidthValue,
                Color
            );
        }

        public static SettingsResult? LoadFromFile(string path = "settings.txt")
        {
            if (!File.Exists(path)) return null;

            var lines = File.ReadAllLines(path);
            if (lines.Length < 2) return null;

            if (int.TryParse(lines[0], out int width) &&
                Avalonia.Media.Color.TryParse(lines[1], out var color))
            {
                return new SettingsResult(true, width, new SolidColorBrush(color));
            }

            return null;
        }

        private void Button_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            IsApplied = true;
            if (SilverRadio.IsChecked == true)
            {
                Color = Brushes.Silver;
            }
            else if (WhiteRadio.IsChecked == true)
            {
                Color = Brushes.White;
            }
            else if (GreenRadio.IsChecked == true)
            {
                Color = Brushes.Green;
            }
            using var writer = new StreamWriter("settings.txt", append: false);
            writer.WriteLine($"{WidthValue}\n{Color}");
            Close(CreateResult());
        }
        private void Cancel_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            IsApplied = false;
            Close(CreateResult());
        }
    }
}