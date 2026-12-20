using System;

namespace Cadence.Core.Store;

/// <summary>
/// Where the store lives, resolved once.
/// Matches macOS Cadence Store.StoreLocation.
/// </summary>
public static class StoreLocation
{
    private static string? _dataDir;

    /// <summary>
    /// The Cadence data directory: %LOCALAPPDATA%\Cadence\
    /// </summary>
    public static string DataDir
    {
        get
        {
            if (_dataDir == null)
                _dataDir = System.IO.Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "Cadence");
            return _dataDir;
        }
    }

    /// <summary>
    /// Path to the main cadence.db store file.
    /// </summary>
    public static string DbPath => System.IO.Path.Combine(DataDir, "cadence.db");

    /// <summary>
    /// Path to the config file alongside the database.
    /// </summary>
    public static string ConfigPath => System.IO.Path.Combine(DataDir, "config.json");

    static StoreLocation()
    {
        if (!System.IO.Directory.Exists(DataDir))
            System.IO.Directory.CreateDirectory(DataDir);
    }
}
