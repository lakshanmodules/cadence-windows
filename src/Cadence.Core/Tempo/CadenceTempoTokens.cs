using System;
using System.Collections.Generic;

namespace Cadence.Core.Tempo
{
    /// <summary>
    /// Tempo tokens: design tokens for the Tempo mascot (colors, sizes, animations).
    /// </summary>
    public static class CadenceTempoTokens
    {
        // Box dimensions
        public const int BoxWidth = 100;
        public const int BoxHeight = 124;
        public const double HeightRatio = 1.24; // height = width * 1.24

        // Colors (flat, no outlines)
        public const string BodyColor = "#0A84FF";
        public const string EyeColor = "#FFFFFF";
        public const string MouthColor = "#FFFFFF";
        public const string WaterColor = "#32D74B";
        public const string BadgeColor = "#FF9F0A";

        // Animation timing
        public const int GestureBeats = 8;
        public const int BeatDurationMs = 150;
        public const int HoldDurationMs = 2000;

        // Pose names (49 poses)
        public static readonly List<string> Poses = new()
        {
            "hello", "sync", "learn", "stretch", "ponder", "wave", "nod", "shake",
            "celebrate", "think", "work", "rest", "focus", "break", "alert", "calm",
            "happy", "sad", "surprise", "confused", "determined", "tired", "energized", "bored",
            "excited", "nervous", "proud", "grateful", "curious", "skeptical", "amused", "annoyed",
            "relieved", "hopeful", "frustrated", "content", "anxious", "confident", "humble", "playful",
            "serious", "cheerful", "thoughtful", "engaged", "distracted", "motivated", "inspired", "neutral"
        };

        /// <summary>
        /// Get the default pose.
        /// </summary>
        public static string GetDefaultPose()
        {
            return "hello";
        }

        /// <summary>
        /// Get random pose.
        /// </summary>
        public static string GetRandomPose()
        {
            var random = new Random();
            return Poses[random.Next(Poses.Count)];
        }

        /// <summary>
        /// Validate pose name.
        /// </summary>
        public static bool IsValidPose(string poseName)
        {
            return Poses.Contains(poseName);
        }
    }
}