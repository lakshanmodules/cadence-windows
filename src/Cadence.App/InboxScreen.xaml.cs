using System.Windows.Controls;
using UserControl = System.Windows.Controls.UserControl;

namespace Cadence.App;

/// <summary>
/// Inbox screen — proposed entries card list.
/// Matches macOS CadenceUI/Inbox/InboxScreen.swift.
/// </summary>
public partial class InboxScreen : UserControl
{
    public InboxScreen()
    {
        InitializeComponent();
    }
}
