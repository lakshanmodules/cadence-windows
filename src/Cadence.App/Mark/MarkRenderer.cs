using System;
using System.IO;
using System.Windows;
using WpfMedia = System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Cadence.App.Mark;

/// <summary>
/// Color extensions for the mark renderer.
/// </summary>
public static class ColorExtensions
{
    public static WpfMedia.Color WithOpacity(this WpfMedia.Color color, double opacity)
    {
        opacity = Math.Clamp(opacity, 0, 1);
        return WpfMedia.Color.FromArgb((byte)(opacity * 255), color.R, color.G, color.B);
    }
}

/// <summary>
/// Renders a MarkForm to a RenderTargetBitmap at 18 pt (monitor DPI).
/// Matches macOS Cadence MarkRenderer: draws water, ring, arcs, centre, disc.
/// </summary>
public static class MarkRenderer
{
    private const double CanvasSize = 36;
    private const double CentreX = 18;
    private const double CentreY = 18;

    /// <summary>
    /// Render a MarkForm to a RenderTargetBitmap sized 18 pt at the monitor's DPI.
    /// </summary>
    public static RenderTargetBitmap Render(Cadence.Core.Mark.MarkForm form, double dpiScale = 1.0)
    {
        var size = Math.Max(1, (int)(CanvasSize * dpiScale));
        var rtb = new RenderTargetBitmap(size, size, 96 * dpiScale, 96 * dpiScale, WpfMedia.PixelFormats.Pbgra32);

        var drawing = new WpfMedia.DrawingVisual();
        using var ctx = drawing.RenderOpen();

        var scale = CanvasSize / 36.0;
        var stroke = form.HighContrast ? 2.0 : 1.2;

        var ringRadius = 6.9 * scale;
        var waterRadius = 5.3 * scale;
        var discRadius = 7.5 * scale;

        var colour = ColourFor(form.ColourRole);
        var ringOpacity = form.HighContrast ? 1.0 : form.Ring;
        var waterOpacity = form.HighContrast ? 1.0 : form.Water;

        // ── Disc (solid filled circle) ──────────────────────────────
        if (form.Disc > 0)
        {
            ctx.DrawEllipse(
                new WpfMedia.SolidColorBrush(colour.WithOpacity(form.Disc * waterOpacity)),
                null,
                new System.Windows.Point(CentreX * scale, CentreY * scale),
                discRadius * form.Disc, discRadius * form.Disc);
        }

        // ── Water (fill inside ring) ────────────────────────────────
        if (!form.Discreet && form.Water > 0)
        {
            ctx.DrawEllipse(
                new WpfMedia.SolidColorBrush(colour.WithOpacity(waterOpacity)),
                null,
                new System.Windows.Point(CentreX * scale, CentreY * scale),
                waterRadius * form.Water, waterRadius * form.Water);
        }

        // ── Ring ────────────────────────────────────────────────────
        if (form.Ring > 0)
        {
            var ringPen = new WpfMedia.Pen(
                new WpfMedia.SolidColorBrush(colour.WithOpacity(ringOpacity)), stroke * scale);
            ringPen.Freeze();
            ctx.DrawEllipse(null, ringPen,
                new System.Windows.Point(CentreX * scale, CentreY * scale),
                ringRadius, ringRadius);
        }

        // ── Centre dot ──────────────────────────────────────────────
        if (form.Centre > 0)
        {
            var centreRadius = 2.2 * scale * form.Centre;
            ctx.DrawEllipse(
                new WpfMedia.SolidColorBrush(colour.WithOpacity(form.Centre)),
                null,
                new System.Windows.Point(CentreX * scale, CentreY * scale),
                centreRadius, centreRadius);
        }

        ctx.Close();
        rtb.Render(drawing);
        return rtb;
    }

    private static WpfMedia.Color ColourFor(string role) => role switch
    {
        "ColorGood" => WpfMedia.Color.FromRgb(0x3E, 0xDD, 0x9F),
        "ColorWarn" => WpfMedia.Color.FromRgb(0xFF, 0x8C, 0x5A),
        "ColorAccent" => WpfMedia.Color.FromRgb(0xFF, 0x7A, 0x4D),
        "ColorTrack" => WpfMedia.Color.FromRgb(0x2B, 0x27, 0x38),
        "ColorInk" => WpfMedia.Color.FromRgb(0xF7, 0xF5, 0xFB),
        _ => WpfMedia.Color.FromRgb(0xF7, 0xF5, 0xFB),
    };

    /// <summary>
    /// Convert a RenderTargetBitmap to a Windows Forms Icon for the tray.
    /// </summary>
    public static System.Drawing.Icon ToIcon(RenderTargetBitmap bitmap)
    {
        using var ms = new System.IO.MemoryStream();
        var encoder = new System.Windows.Media.Imaging.PngBitmapEncoder();
        encoder.Frames.Add(System.Windows.Media.Imaging.BitmapFrame.Create(bitmap));
        encoder.Save(ms);
        ms.Position = 0;
        return new System.Drawing.Icon(ms);
    }
}
