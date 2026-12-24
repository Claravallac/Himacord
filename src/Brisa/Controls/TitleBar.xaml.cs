using System.Windows;
using System.Windows.Controls;

namespace Brisa.Controls;

/// <summary>
/// Brisa's own title bar, used instead of the Windows one. Close goes through
/// <see cref="Window.Close"/>, so each window keeps its own closing rules (tray, exit guard).
/// </summary>
public partial class TitleBar : UserControl
{
    private Window? _window;

    public TitleBar()
    {
        InitializeComponent();
        Loaded += OnLoaded;
        Unloaded += OnUnloaded;
    }

    /// <summary>Dialogs have no taskbar entry to come back from, so they hide this button.</summary>
    public bool CanMinimize
    {
        get => MinimizeButton.Visibility == Visibility.Visible;
        set => MinimizeButton.Visibility = value ? Visibility.Visible : Visibility.Collapsed;
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        _window = Window.GetWindow(this);
        if (_window is null) return;
        _window.StateChanged += OnWindowStateChanged;
        OnWindowStateChanged(_window, EventArgs.Empty);
    }

    private void OnUnloaded(object sender, RoutedEventArgs e)
    {
        if (_window is not null) _window.StateChanged -= OnWindowStateChanged;
        _window = null;
    }

    // With custom chrome a maximized window hangs past the screen edges by the resize border.
    private void OnWindowStateChanged(object? sender, EventArgs e)
    {
        if (_window?.Content is FrameworkElement root)
            root.Margin = _window.WindowState == WindowState.Maximized ? SystemParameters.WindowResizeBorderThickness : default;
    }

    private void Minimize_Click(object sender, RoutedEventArgs e)
    {
        if (_window is not null) SystemCommands.MinimizeWindow(_window);
    }

    private void Close_Click(object sender, RoutedEventArgs e) => _window?.Close();
}
