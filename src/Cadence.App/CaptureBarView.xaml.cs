using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Cadence.Core.Parse;
using UserControl = System.Windows.Controls.UserControl;
using KeyEventArgs = System.Windows.Input.KeyEventArgs;

namespace Cadence.App;

/// <summary>
/// Capture bar view with token chips support.
/// Matches macOS CadenceUI/Capture/CaptureBarView.swift + CaptureBarModel.swift.
/// </summary>
public partial class CaptureBarView : UserControl
{
    private readonly CaptureParser _parser = new();
    private readonly ObservableCollection<ChipViewModel> _chips = new();
    private CaptureParser.Candidate? _currentCandidate;

    public CaptureBarView()
    {
        InitializeComponent();
        ChipsPanel.ItemsSource = _chips;
    }

    public string? CaptureText => CaptureInput.Text?.Trim();

    public event Action? Accepted;
    public event Action? Dismissed;

    private void CaptureInput_TextChanged(object sender, TextChangedEventArgs e)
    {
        ParseAndShowChips();
    }

    private void CaptureInput_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            SaveCapture();
            e.Handled = true;
        }
        else if (e.Key == Key.Escape)
        {
            Dismissed?.Invoke();
            e.Handled = true;
        }
        else if (e.Key == Key.Tab && _chips.Count > 0)
        {
            // Cycle through chips (simplified: just focus first chip)
            e.Handled = true;
        }
    }

    private void ParseAndShowChips()
    {
        var text = CaptureInput.Text?.Trim();
        if (string.IsNullOrWhiteSpace(text))
        {
            _chips.Clear();
            _currentCandidate = null;
            return;
        }

        _currentCandidate = _parser.Parse(text);
        UpdateChips();
    }

    private void UpdateChips()
    {
        _chips.Clear();

        if (_currentCandidate == null) return;

        // Add ticket chip
        if (!string.IsNullOrEmpty(_currentCandidate.Ticket))
        {
            _chips.Add(new ChipViewModel { Text = $"🎫 {_currentCandidate.Ticket}", Type = ChipType.Ticket });
        }

        // Add time chip
        if (!string.IsNullOrEmpty(_currentCandidate.Time))
        {
            _chips.Add(new ChipViewModel { Text = $"🕐 {_currentCandidate.Time}", Type = ChipType.Time });
        }

        // Add duration chip
        if (!string.IsNullOrEmpty(_currentCandidate.Duration))
        {
            _chips.Add(new ChipViewModel { Text = $"⏱️ {_currentCandidate.Duration}", Type = ChipType.Duration });
        }

        // Add tag chips
        foreach (var tag in _currentCandidate.Tags)
        {
            _chips.Add(new ChipViewModel { Text = $"#{tag}", Type = ChipType.Tag });
        }
    }

    private void Chip_Click(object sender, MouseButtonEventArgs e)
    {
        if (sender is FrameworkElement element && element.DataContext is ChipViewModel chip)
        {
            // Simplified: just remove the chip for now
            // Full implementation would cycle or edit the chip
            _chips.Remove(chip);
        }
    }

    private void SaveCapture()
    {
        var text = CaptureInput.Text?.Trim();
        if (string.IsNullOrWhiteSpace(text))
        {
            ShowEmptyLineMessage();
            return;
        }

        Accepted?.Invoke();
    }

    private void Accept_Click(object sender, RoutedEventArgs e)
    {
        SaveCapture();
    }

    private void Dismiss_Click(object sender, RoutedEventArgs e)
    {
        Dismissed?.Invoke();
    }

    private void CopyText_Click(object sender, RoutedEventArgs e)
    {
        var text = CaptureInput.Text;
        if (!string.IsNullOrWhiteSpace(text))
        {
            System.Windows.Clipboard.SetText(text);
            ShowMessage("Text copied to clipboard");
        }
    }

    public void ShowEmptyLineMessage()
    {
        ShowMessage("Write a few words first, and I will work out the rest.");
    }

    public void ShowCopyOption()
    {
        ShowMessage("Failed to save. You can copy your text below.");
        CopyButton.Visibility = Visibility.Visible;
    }

    private void ShowMessage(string message)
    {
        MessageText.Text = message;
        MessageText.Visibility = Visibility.Visible;
    }

    private class ChipViewModel
    {
        public string Text { get; set; } = string.Empty;
        public ChipType Type { get; set; }
    }

    private enum ChipType
    {
        Ticket,
        Time,
        Duration,
        Tag
    }
}