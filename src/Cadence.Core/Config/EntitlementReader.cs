using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace Cadence.Core.Config
{
    /// <summary>
    /// Reads and validates user entitlements (Pro features, licenses).
    /// </summary>
    public class EntitlementReader
    {
        private static readonly string EntitlementFilePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "Cadence",
            "entitlements.json"
        );

        private Entitlements? _entitlements;

        /// <summary>
        /// Read entitlements from disk.
        /// </summary>
        public Entitlements Read()
        {
            if (_entitlements != null)
                return _entitlements;

            try
            {
                if (File.Exists(EntitlementFilePath))
                {
                    var json = File.ReadAllText(EntitlementFilePath);
                    _entitlements = JsonSerializer.Deserialize<Entitlements>(json) ?? new Entitlements();
                }
                else
                {
                    _entitlements = new Entitlements();
                }
            }
            catch
            {
                _entitlements = new Entitlements();
            }

            return _entitlements;
        }

        /// <summary>
        /// Check if user has Pro entitlement.
        /// </summary>
        public bool HasPro()
        {
            var entitlements = Read();
            return entitlements.Pro || entitlements.TrialUntil > DateTime.UtcNow;
        }

        /// <summary>
        /// Check if user has a specific feature entitlement.
        /// </summary>
        public bool HasFeature(string featureName)
        {
            var entitlements = Read();
            return entitlements.Features.ContainsKey(featureName) && entitlements.Features[featureName];
        }

        /// <summary>
        /// Get trial days remaining.
        /// </summary>
        public int TrialDaysRemaining()
        {
            var entitlements = Read();
            if (entitlements.TrialUntil <= DateTime.UtcNow)
                return 0;

            var days = (entitlements.TrialUntil - DateTime.UtcNow).TotalDays;
            return (int)Math.Ceiling(days);
        }

        /// <summary>
        /// Validate entitlement signature (simplified).
        /// </summary>
        public bool Validate()
        {
            var entitlements = Read();
            
            // Simplified validation: check if signature exists and is not empty
            if (string.IsNullOrEmpty(entitlements.Signature))
                return false;

            // In production, this would verify the signature cryptographically
            return true;
        }
    }

    /// <summary>
    /// User entitlements model.
    /// </summary>
    public class Entitlements
    {
        public bool Pro { get; set; } = false;
        public DateTime TrialUntil { get; set; } = DateTime.MinValue;
        public Dictionary<string, bool> Features { get; set; } = new();
        public string Signature { get; set; } = "";
        public DateTime IssuedAt { get; set; } = DateTime.UtcNow;
    }
}