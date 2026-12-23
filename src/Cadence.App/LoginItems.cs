using System;
using Microsoft.Win32;

namespace Cadence.App;

/// <summary>
/// Windows startup registration for Cadence.
/// Matches macOS CadenceApp.LoginItems.
/// </summary>
public sealed class LoginItems
{
    private const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
    private const string ValueName = "Cadence";

    /// <summary>Whether Cadence is registered to run at login.</summary>
    public bool IsEnabled
    {
        get
        {
            try
            {
                using var key = Registry.CurrentUser.OpenSubKey(RunKey, false);
                return key?.GetValue(ValueName) != null;
            }
            catch { return false; }
        }
    }

    /// <summary>Register Cadence to run at Windows login.</summary>
    public void Register()
    {
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(RunKey, true);
            key?.SetValue(ValueName, Environment.ProcessPath);
        }
        catch { /* best effort */ }
    }

    /// <summary>Unregister Cadence from Windows login.</summary>
    public void Unregister()
    {
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(RunKey, true);
            key?.DeleteValue(ValueName, false);
        }
        catch { /* best effort */ }
    }

    /// <summary>Opens Windows Settings at the Startup apps page.</summary>
    public static void OpenSystemSettings()
    {
        try
        {
            System.Diagnostics.Process.Start("ms-settings:startupapps");
        }
        catch { /* best effort */ }
    }
}
