using System.Collections.Generic;
using System.Windows.Controls;
using Cadence.Core.Mark;

namespace Cadence.App.Mark;

/// <summary>
/// WPF view for MarkSpecimen — displays all 24 mark specimens with their rendered marks.
/// Matches macOS Cadence MarkSpecimen view.
/// </summary>
public partial class MarkSpecimen : System.Windows.Controls.UserControl
{
    public MarkSpecimen()
    {
        InitializeComponent();
        var specimens = new List<object>();
        foreach (var s in MarkSpecimens.All)
        {
            var form = Cadence.Core.Mark.MarkForm.FromSpecimen(s);
            var bitmap = MarkRenderer.Render(form, 1.0);
            specimens.Add(new
            {
                Name = s.Name,
                ColourRole = s.ColourRole,
                MarkImage = bitmap
            });
        }
        SpecimenList.ItemsSource = specimens;
    }
}
