using System;
using System.Collections.Generic;

namespace Cadence.Core.FirstRun
{
    /// <summary>
    /// Sample first run data for testing and preview.
    /// </summary>
    public static class FirstRunSpecimens
    {
        /// <summary>
        /// Generate sample first run steps.
        /// </summary>
        public static List<FirstRunStep> GenerateSampleSteps()
        {
            return new List<FirstRunStep>
            {
                new FirstRunStep
                {
                    Title = "Welcome to Cadence",
                    Description = "Track your work automatically. Cadence logs your activity, plans your tasks, and helps you seal your day."
                },
                new FirstRunStep
                {
                    Title = "Data Location",
                    Description = "Your data will be stored locally in %LOCALAPPDATA%\\Cadence\\. Nothing leaves your machine."
                },
                new FirstRunStep
                {
                    Title = "Capture Setup",
                    Description = "Use Ctrl+Shift+C to quickly log something from anywhere. You can change this hotkey later in settings."
                },
                new FirstRunStep
                {
                    Title = "Notifications",
                    Description = "Cadence will notify you about findings, alerts, and things to do in your inbox."
                },
                new FirstRunStep
                {
                    Title = "You're All Set!",
                    Description = "Cadence is ready to track your work. Start by logging something or planning your day."
                }
            };
        }

        /// <summary>
        /// Generate a sample first run model.
        /// </summary>
        public static FirstRunModel GenerateSampleModel()
        {
            var model = new FirstRunModel();
            // Model starts at step 0 by default
            return model;
        }
    }
}