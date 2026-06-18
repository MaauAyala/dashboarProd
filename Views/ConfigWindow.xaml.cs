using ProductivityOverlay.Models;
using System.Windows;
using System.Windows.Media;

namespace ProductivityOverlay.Views;

public partial class ConfigWindow : Window
{
    private readonly OverlaySettings _settings;
    public event Action? OnApplied;

    public ConfigWindow(OverlaySettings settings)
    {
        InitializeComponent();
        _settings = settings;

        FontSlider.Value = settings.FontSize;
        OpacitySlider.Value = settings.Opacity;

        FontSlider.ValueChanged += (_, _) => FontLabel.Text = $"{(int)FontSlider.Value}px";
        OpacitySlider.ValueChanged += (_, _) => OpacityLabel.Text = $"{(int)(OpacitySlider.Value * 100)}%";

        FontLabel.Text = $"{(int)FontSlider.Value}px";
        OpacityLabel.Text = $"{(int)(OpacitySlider.Value * 100)}%";
    }

    private void Apply_Click(object sender, RoutedEventArgs e)
    {
        var item = (System.Windows.Controls.ComboBoxItem)ColorCombo.SelectedItem;
        var hex = item.Tag?.ToString() ?? "00FF41";
        _settings.AccentColor = (Color)ColorConverter.ConvertFromString($"#{hex}");
        _settings.FontSize = FontSlider.Value;
        _settings.Opacity = OpacitySlider.Value;
        OnApplied?.Invoke();
        Close();
    }

    private void Cancel_Click(object sender, RoutedEventArgs e) => Close();
}
