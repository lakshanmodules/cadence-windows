using System;
using System.Windows;
using Cadence.App.State;
using Cadence.Core.Store;

namespace Cadence.App;

/// <summary>
/// Failure actions — what each failure action does on Windows.
/// Matches macOS CadenceApp.FailureActions.
/// </summary>
public static class FailureActions
{
    public enum FailureAction
    {
        CopyText,
        ShowFolder,
        ShowDamagedFile,
        RunDoctor,
        UpdateSteps,
        RestoreBackup,
        TryAgain,
        Quit,
    }

    public static void Perform(FailureAction action, AppState app, Action<string> openSettings)
    {
        switch (action)
        {
            case FailureAction.CopyText:
                // No unsaved text property on AppState; clipboard copy is a no-op on Windows
                break;

            case FailureAction.ShowFolder:
                try
                {
                    System.Diagnostics.Process.Start("explorer", Cadence.Core.Store.StoreLocation.DataDir);
                }
                catch { /* best effort */ }
                break;

            case FailureAction.ShowDamagedFile:
                try
                {
                    System.Diagnostics.Process.Start("explorer", "/select,\"" + Cadence.Core.Store.StoreLocation.DbPath + "\"");
                }
                catch { /* best effort */ }
                break;

            case FailureAction.RunDoctor:
                try { System.Windows.Clipboard.SetText("cadence doctor"); } catch { }
                System.Windows.MessageBox.Show(
                    "cadence doctor is copied.",
                    "Cadence",
                    System.Windows.MessageBoxButton.OK,
                    System.Windows.MessageBoxImage.Information);
                break;

            case FailureAction.UpdateSteps:
                System.Windows.MessageBox.Show(
                    "Update the app and the command-line tool together.\n\nFrom your Cadence checkout, run the installer, then open Cadence again. Your log is not touched.",
                    "Cadence",
                    System.Windows.MessageBoxButton.OK,
                    System.Windows.MessageBoxImage.Information);
                break;

            case FailureAction.RestoreBackup:
                openSettings("Data");
                break;

            case FailureAction.TryAgain:
                _ = app.ReloadAsync();
                break;

            case FailureAction.Quit:
                System.Windows.Application.Current.Shutdown();
                break;
        }
    }
}

/// <summary>
/// Failure copy actions referenced by FailureActions.
/// Matches macOS CadenceApp.FailureCopy.
/// </summary>
public static class FailureCopy
{
    public enum Action
    {
        CopyText,
        ShowFolder,
        ShowDamagedFile,
        RunDoctor,
        UpdateSteps,
        RestoreBackup,
        TryAgain,
        Quit,
    }
}
