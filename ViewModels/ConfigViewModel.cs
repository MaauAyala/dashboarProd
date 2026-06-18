using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ProductivityOverlay.Models;
using System.Windows.Media;

namespace ProductivityOverlay.ViewModels;

public partial class ConfigViewModel : ObservableObject
{
    public OverlaySettings Settings { get; }

    [ObservableProperty] private Color _accentColor;
    [ObservableProperty] private double _fontSize;
    [ObservableProperty] private double _opacity;

    public event Action? Applied;

    public ConfigViewModel(OverlaySettings settings)
    {
        Settings = settings;
        _accentColor = settings.AccentColor;
        _fontSize = settings.FontSize;
        _opacity = settings.Opacity;
    }

    [RelayCommand]
    private void Apply()
    {
        Settings.AccentColor = AccentColor;
        Settings.FontSize = FontSize;
        Settings.Opacity = Opacity;
        Applied?.Invoke();
    }
}
