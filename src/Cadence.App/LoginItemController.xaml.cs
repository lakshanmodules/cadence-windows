using System.Windows.Controls;
using UserControl = System.Windows.Controls.UserControl;

namespace Cadence.App;

/// <summary>
/// Login item controller — Windows startup registration UI.
/// Matches macOS CadenceUI/LoginItems/LoginItemController.swift.
/// </summary>
public partial class LoginItemController : UserControl
{
    public LoginItemController()
    {
        InitializeComponent();
    }
}
