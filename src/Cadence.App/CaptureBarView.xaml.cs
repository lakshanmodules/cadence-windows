using System.Windows;
using System.Windows.Controls;
using UserControl = System.Windows.Controls.UserControl;

namespace Cadence.App;

/// <summary>
/// Capture bar — its own surface with its own shortcut (Ctrl+Shift+C), not the main window toggled.
/// Matches macOS CadenceUI/Capture/CaptureBarView.swift + CaptureBarModel.swift.
/// </summary>
public partial class CaptureBarView : UserControl
{
    public CaptureBarView()
    {
        InitializeComponent();
    }

    public string? CaptureText => CaptureInput.Text?.Trim();

    public event Action? Accepted;
    public event Action? Dismissed;

    private void Accept_Click(object sender, RoutedEventArgs e)
    {
        Accepted?.Invoke();
    }

    private void Dismiss_Click(object sender, RoutedEventArgs e)
    {
        Dismissed?.Invoke();
    }
}
