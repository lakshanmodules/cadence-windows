using System;
using System.IO;
using Microsoft.Win32;

namespace Cadence.App.Platform;

/// <summary>
/// Startup task: register Cadence to start with Windows.
/// Matches macOS CadenceUI.StartupTask.
/// </summary>
public sealed class StartupTask
{
    private const string RegistryKey = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Run";
    private const string AppName = "Cadence";

    /// <summary>
    /// Register Cadence to start with Windows.
    /// </summary>
    public static void Register()
    {
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(RegistryKey, true);
            if (key != null)
            {
                var exePath = Environment.ProcessPath;
                if (!string.IsNullOrEmpty(exePath))
                {
                    key.SetValue(AppName, $"\"{exePath}\"");
                }
            }
        }
        catch
        {
            // Best effort - startup registration is optional
        }
    }

    /// <summary>
    /// Unregister Cadence from startup.
    /// </summary>
    public static void Unregister()
    {
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(RegistryKey, true);
            if (key != null)
            {
                key.DeleteValue(AppName, false);
            }
        }
        catch
        {
            // Best effort - unregister is optional
        }
    }

    /// <summary>
    /// Check if Cadence is registered to start with Windows.
    /// </summary>
    public static bool IsRegistered()
    {
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(RegistryKey, false);
            if (key != null)
            {
                var value = key.GetValue(AppName) as string;
                return !string.IsNullOrEmpty(value);
            }
        }
        catch
        {
            // Best effort
        }
        return false;
    }
}