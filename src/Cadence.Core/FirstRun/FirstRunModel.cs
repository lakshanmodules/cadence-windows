using System;
using System.Collections.Generic;

namespace Cadence.Core.FirstRun
{
    /// <summary>
    /// First run model: onboarding flow state management.
    /// </summary>
    public class FirstRunModel
    {
        private int _currentStep;
        private readonly List<FirstRunStep> _steps;

        public FirstRunModel()
        {
            _steps = new List<FirstRunStep>
            {
                new FirstRunStep { Title = "Welcome", Description = "Welcome to Cadence for Windows" },
                new FirstRunStep { Title = "Data Location", Description = "Choose where to store your data" },
                new FirstRunStep { Title = "Capture Setup", Description = "Configure global hotkey for capture" },
                new FirstRunStep { Title = "Notifications", Description = "Set up notification preferences" },
                new FirstRunStep { Title = "Complete", Description = "You're all set!" }
            };
            _currentStep = 0;
        }

        public int CurrentStep
        {
            get => _currentStep;
            set
            {
                if (value >= 0 && value < _steps.Count)
                    _currentStep = value;
            }
        }

        public int TotalSteps => _steps.Count;
        public bool IsFirstStep => _currentStep == 0;
        public bool IsLastStep => _currentStep == _steps.Count - 1;
        public FirstRunStep? CurrentStepInfo => _currentStep < _steps.Count ? _steps[_currentStep] : null;

        public void Next()
        {
            if (!IsLastStep)
                _currentStep++;
        }

        public void Previous()
        {
            if (!IsFirstStep)
                _currentStep--;
        }

        public void Skip()
        {
            _currentStep = _steps.Count - 1;
        }

        public void Complete()
        {
            _currentStep = _steps.Count;
        }

        public bool IsComplete => _currentStep >= _steps.Count;
    }

    public class FirstRunStep
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }
}