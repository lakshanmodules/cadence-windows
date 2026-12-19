using System.Windows.Controls;
using UserControl = System.Windows.Controls.UserControl;

namespace Cadence.App;

/// <summary>
/// Notification horizon — wrap-up reminder planning (16:00, 17:30 default, 18:00).
/// Matches macOS CadenceUI/Notifications/NotificationHorizon.swift.
/// </summary>
public partial class NotificationHorizon : UserControl
{
    public NotificationHorizon()
    {
        InitializeComponent();
    }
}
