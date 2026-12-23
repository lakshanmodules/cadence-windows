using System;

namespace Cadence.App;

/// <summary>
/// Windows toast notifications.
/// Matches macOS CadenceApp.Notifications.
/// </summary>
public sealed class Notifications : IDisposable
{
    private bool _disposed;
    private bool _accessRequested;
    private NotificationAccess _access = NotificationAccess.NotDetermined;

    public NotificationAccess Access => _access;

    public Notifications()
    {
        // On Windows, notifications are enabled by default
        _access = NotificationAccess.Allowed;
    }

    public async System.Threading.Tasks.Task<NotificationAccess> AuthorizeAsync()
    {
        if (!_accessRequested)
        {
            _accessRequested = true;
            _access = NotificationAccess.Allowed;
        }
        return _access;
    }

    public static void Show(string title, string body)
    {
        try
        {
            // Simple fallback: write to console and debug output
            System.Diagnostics.Debug.WriteLine($"[Cadence Notification] {title}: {body}");
            Console.WriteLine($"[Cadence Notification] {title}: {body}");
        }
        catch { /* best effort — notifications are optional */ }
    }

    public void Dispose()
    {
        if (!_disposed)
        {
            _disposed = true;
        }
    }
}

/// <summary>
/// Notification access level.
/// Matches macOS CadenceApp.NotificationAccess.
/// </summary>
public enum NotificationAccess
{
    NotDetermined,
    Allowed,
    Denied,
}

/// <summary>
/// A notification route from tapping a toast.
/// Matches macOS CadenceApp.NotificationRoute.
/// </summary>
public enum NotificationRoute
{
    OpenWindow,
    OpenPlanSheet,
    OpenWrapUp,
    OpenRecap,
    OpenSettings,
}
