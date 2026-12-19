using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using Point = System.Windows.Point;
using Vector = System.Windows.Vector;
using Brush = System.Windows.Media.Brush;
using KeySpline = System.Windows.Media.Animation.KeySpline;
using UserControl = System.Windows.Controls.UserControl;

namespace Cadence.App;

/// <summary>
/// Tempo — the app's animated mascot (matches macOS CadenceUI/Tempo).
///
/// Drawing box: 100 × 124 viewBox units, plus an overflow margin on all four sides
/// so poses can draw past the box. Nothing is clipped.
///
/// The gesture plays for 8 beats when the view appears or the spec changes, then
/// Tempo holds still. An idle Tempo costs no CPU — there is no idle loop, no
/// breathing timer, no blinking. Reduce Motion shows the held pose with level water.
///
/// Flat colours, no outlines on every prop. Drawn only from the 49 poses below.
/// </summary>
public partial class TempoView : UserControl
{
    // ── Geometry (viewBox units, matches CadenceTempoTokens) ──────────────────
    private static readonly Point GlassCenter = new(50, 58);
    private const double GlassRadius = 36;
    private const double WaterRadius = 32.5;
    private const double ShoulderOffsetX = 33.5;
    private const double ShoulderY = 66;
    private const double UpperArm = 10.5;
    private const double Forearm = 9.5;
    private const double EyeLine = 54;
    private static readonly Point BadgeCenter = new(83, 21);

    // ── Animation state ───────────────────────────────────────────────────────
    private Storyboard? _gestureStoryboard;
    private bool _reduceMotion;
    private double _cycleSeconds;

    // ── Pose data — all 49 poses from TempoPose.all, prototype order ──────────
    // Constructor order: name, left, right, legs, eyes, mouth, heldLeft, heldRight,
    //   head, front, badge, tilt, gesture, periodMs, level, surface
    private static readonly Dictionary<string, TempoPose> Poses = new(StringComparer.OrdinalIgnoreCase)
    {
        // ── Day states (25) ──
        ["hello"]   = new("hello",   Arm(62, -112), Arm(150, 18), Legs.Stand, Eyes.Happy, TempoMouth.Grin,
                          null, null, null, null, null, 0, new Gesture(right: 16), 520, 0, null),
        ["sync"]    = new("sync",    Arm(-36, -58, true), Arm(-36, -58, true), Legs.Sit, Eyes.Open, TempoMouth.O,
                          null, null, null, "hourglass", null, 0, new Gesture(body: BodyMove.Breathe), 1100, 0.3, Surface.Dotted),
        ["learn"]   = new("learn",   Arm(24, 8), Arm(-96, -26, front: true), Legs.Stand, Eyes.Wide, TempoMouth.O,
                          null, "magnifier", null, null, "question", -5, new Gesture(body: BodyMove.Rock), 1200, 0.3, null),
        ["stretch"] = new("stretch", Arm(166, 6), Arm(166, 6), Legs.Tiptoe, Eyes.Closed, TempoMouth.Yawn,
                          null, null, null, null, "sun", 0, new Gesture(left: 6, right: 6, body: BodyMove.Breathe), 1000, 0, null),
        ["ponder"]  = new("ponder",  Arm(24, 8), Arm(-60, -88, front: true), Legs.Stand, Eyes.Aside, TempoMouth.Smile,
                          null, null, null, null, "sun", 4, new Gesture(body: BodyMove.Rock), 1300, 0, null),
        ["clipboard"]=new("clipboard", Arm(-30, -62, true), Arm(-64, -10, true), Legs.Stand, Eyes.Open, TempoMouth.Smile,
                          "clipboard", null, null, null, null, 3, new Gesture(right: 6), 700, 0, Surface.Calm),
        ["walk"]    = new("walk",    Arm(22, 10), Arm(22, 10), Legs.Stride, Eyes.Open, TempoMouth.Smile,
                          null, null, null, null, null, 0, new Gesture(left: 18, right: -18, feet: true), 650, 0.55, null),
        ["brisk"]   = new("brisk",   Arm(46, 62), Arm(46, 62), Legs.Stride, Eyes.Happy, TempoMouth.Smile,
                          null, null, null, null, null, 0, new Gesture(left: 24, right: -24, feet: true), 420, 0.7, Surface.Choppy),
        ["mug"]     = new("mug",     Arm(22, 8), Arm(20, -120, front: true), Legs.Stride, Eyes.Calm, TempoMouth.Smile,
                          null, "mug", null, null, null, 0, new Gesture(left: 10, feet: true), 1300, 0.4, Surface.Calm),
        ["lantern"] = new("lantern", Arm(70, -30), Arm(22, 8), Legs.Stride, Eyes.Calm, TempoMouth.Smile,
                          "lantern", null, null, null, null, 0, new Gesture(left: 6, feet: true), 1400, 0.4, Surface.Calm),
        ["tada"]    = new("tada",    Arm(138, -12), Arm(138, -12), Legs.Hop, Eyes.Happy, TempoMouth.Grin,
                          null, null, null, null, null, 0, new Gesture(body: BodyMove.Hop), 560, 1, null),
        ["bell"]    = new("bell",    Arm(24, 8), Arm(124, 34), Legs.Stand, Eyes.Open, TempoMouth.O,
                          null, "bell", null, null, null, 0, new Gesture(right: 14), 300, 0.6, null),
        ["sleep"]   = new("sleep",   Arm(6, 0), Arm(6, 0), Legs.Lie, Eyes.Closed, TempoMouth.Rest,
                          null, null, null, null, "z", 0, new Gesture(body: BodyMove.Breathe), 1600, 1, Surface.Still),
        ["peek"]    = new("peek",    Arm(6, 0), Arm(150, 8), Legs.Lie, Eyes.One, TempoMouth.Smile,
                          null, "note", null, null, null, 0, new Gesture(right: 8), 900, 1, Surface.Still),
        ["lookback"]= new("lookback", Arm(58, 30), Arm(22, 8), Legs.Stand, Eyes.Aside, TempoMouth.O,
                          "page", null, null, null, null, -9, new Gesture(left: 6), 1100, 0, null),
        ["headset"] = new("headset", Arm(30, 10), Arm(146, -96), Legs.Tiptoe, Eyes.Open, TempoMouth.O,
                          null, null, "headset", null, null, 0, new Gesture(left: 10, body: BodyMove.Rock), 600, 0.5, null),
        ["lounge"]  = new("lounge",  Arm(150, -128), Arm(10, -120, front: true), Legs.Sit, Eyes.Shades, TempoMouth.Grin,
                          null, "drink", null, null, null, -6, new Gesture(body: BodyMove.Rock), 1500, 0, null),
        ["sick"]    = new("sick",    Arm(-34, -50, true), Arm(-34, -50, true), Legs.Sit, Eyes.Droopy, TempoMouth.Rest,
                          null, null, "thermometer", "scarf", null, 0, new Gesture(body: BodyMove.Breathe), 1700, 0, null),
        ["party"]   = new("party",   Arm(156, 0), Arm(156, 0), Legs.Hop, Eyes.Happy, TempoMouth.Grin,
                          null, null, "hat", null, "confetti", 0, new Gesture(body: BodyMove.Hop), 480, 0, null),
        ["read"]    = new("read",    Arm(-40, -46, front: true), Arm(-40, -46, front: true), Legs.Sit, Eyes.Down, TempoMouth.Smile,
                          null, null, null, "book", null, 0, new Gesture(body: BodyMove.Breathe), 1500, 0, null),
        ["meditate"]= new("meditate",Arm(58, -70), Arm(58, -70), Legs.Cross, Eyes.Closed, TempoMouth.Rest,
                          null, null, null, null, "pause", 0, new Gesture(body: BodyMove.Breathe), 1800, 0.5, Surface.Still),
        ["lookout"] = new("lookout", Arm(24, 8), Arm(168, 62, front: true), Legs.Tiptoe, Eyes.Aside, TempoMouth.O,
                          null, null, null, null, null, 6, new Gesture(body: BodyMove.Rock), 1000, 0.5, null),
        ["shrug"]   = new("shrug",   Arm(104, -96), Arm(104, -96), Legs.Stand, Eyes.Down, TempoMouth.Rest,
                          null, null, null, null, null, 0, new Gesture(left: 6, right: 6), 1200, 0, null),
        ["scratch"] = new("scratch", Arm(24, 8), Arm(175, 40), Legs.Stand, Eyes.Calm, TempoMouth.O,
                          null, null, null, null, null, 7, new Gesture(right: 6), 500, 0, null),
        ["worried"] = new("worried", Arm(-120, 40, true), Arm(-120, 40, true), Legs.Tiptoe, Eyes.Worried, TempoMouth.Worry,
                          null, null, null, null, "bang", 0, null, 0, 0, Surface.Still),

        // ── First run (6) ──
        ["welcome"] = new("welcome", Arm(112, 6), Arm(112, 6), Legs.Stand, Eyes.Happy, TempoMouth.Grin,
                          null, null, null, null, null, 0, new Gesture(left: 8, right: 8), 800, 0.2, null),
        ["lock"]    = new("lock",    Arm(-40, -50, true), Arm(-40, -50, true), Legs.Stand, Eyes.Open, TempoMouth.Smile,
                          null, null, null, "lock", null, 0, null, 0, 0.2, null),
        ["plug"]    = new("plug",    Arm(24, 8), Arm(96, 20), Legs.Stride, Eyes.Open, TempoMouth.Smile,
                          null, "plug", null, null, null, 0, new Gesture(right: 6), 900, 0.2, null),
        ["laptop"]  = new("laptop",  Arm(-44, -42, front: true), Arm(-44, -42, front: true), Legs.Sit, Eyes.Down, TempoMouth.Smile,
                          null, null, null, "laptop", null, 0, null, 0, 0.2, null),
        ["carry"]   = new("carry",   Arm(-26, -66, true), Arm(-26, -66, true), Legs.Stride, Eyes.Open, TempoMouth.O,
                          null, null, null, "box", null, 0, new Gesture(feet: true), 900, 0.2, null),
        ["raise"]   = new("raise",   Arm(-50, -60, true), Arm(172, 0), Legs.Stand, Eyes.Open, TempoMouth.Smile,
                          null, null, null, null, null, 0, null, 0, 0.2, null),

        // ── Recaps (12) ──
        ["reviewer"]= new("reviewer", Arm(-56, -40, front: true), Arm(24, 8), Legs.Stand, Eyes.Open, TempoMouth.Smile,
                          "paper", null, "glasses", null, null, 0, null, 0, 0.5, null),
        ["tick"]    = new("tick",    Arm(-30, -62, front: true), Arm(-70, -24, front: true), Legs.Stand, Eyes.Down, TempoMouth.Smile,
                          "clipboard", "pencil", null, null, null, 0, null, 0, 0.78, null),
        ["parcel"]  = new("parcel",  Arm(-34, -56, front: true), Arm(-34, -56, front: true), Legs.Stride, Eyes.Happy, TempoMouth.Smile,
                          null, null, null, "parcel", null, 0, null, 0, 0.6, null),
        ["friend"]  = new("friend",  Arm(150, 14), Arm(150, 14), Legs.Stand, Eyes.Happy, TempoMouth.Grin,
                          null, null, null, null, "heart", 0, new Gesture(left: 14, right: -14), 600, 0.6, null),
        ["chat"]    = new("chat",    Arm(24, 8), Arm(76, -60), Legs.Stand, Eyes.Open, TempoMouth.O,
                          null, null, null, null, "bubble", 0, new Gesture(right: 8), 700, 0.6, null),
        ["scroll"]  = new("scroll",  Arm(-30, -64, front: true), Arm(24, 8), Legs.Stand, Eyes.Wide, TempoMouth.O,
                          "scroll", null, null, null, null, 0, null, 0, 0.84, null),
        ["stack"]   = new("stack",   Arm(-20, -74, front: true), Arm(-20, -74, front: true), Legs.Tiptoe, Eyes.Open, TempoMouth.O,
                          null, null, null, "stack", null, 0, null, 0, 0.7, null),
        ["calendar"]= new("calendar",Arm(24, 8), Arm(96, 4), Legs.Stand, Eyes.Happy, TempoMouth.Smile,
                          null, null, null, "calendar", null, 0, null, 0, 0.9, null),
        ["metronome"]= new("metronome",Arm(24, 8), Arm(24, 8), Legs.Stand, Eyes.Calm, TempoMouth.Smile,
                          null, null, null, "metronome", null, 0, new Gesture(body: BodyMove.Rock), 700, 0.84, null),
        ["stamp"]   = new("stamp",   Arm(24, 8), Arm(-20, -40, front: true), Legs.Stand, Eyes.Open, TempoMouth.Smile,
                          null, "stamp", null, "seal", null, 0, null, 0, 0.7, null),
        ["twoMugs"] = new("twoMugs", Arm(20, -120, front: true), Arm(20, -120, front: true), Legs.Stand, Eyes.Happy, TempoMouth.Smile,
                          "mug", "mug2", null, null, null, 0, null, 0, 0.5, null),
        ["cards"]   = new("cards",   Arm(24, 8), Arm(-60, -50, front: true), Legs.Stand, Eyes.Open, TempoMouth.Smile,
                          null, "cards", null, null, null, -4, null, 0, 0.5, null),

        // ── Other moments (6) ──
        ["blanket"] = new("blanket", Arm(-44, -60, front: true), Arm(-44, -60, front: true), Legs.Sit, Eyes.Closed, TempoMouth.Smile,
                          null, null, null, "blanket", null, 0, new Gesture(body: BodyMove.Breathe), 1600, 1, Surface.Still),
        ["broom"]   = new("broom",   Arm(-46, -26, front: true), Arm(-22, -30, front: true), Legs.Stride, Eyes.Happy, TempoMouth.Smile,
                          null, null, null, "broom", null, 0, new Gesture(left: 8, right: 8), 600, 0.3, null),
        ["chart"]   = new("chart",   Arm(-30, -62, front: true), Arm(24, 8), Legs.Stand, Eyes.Wide, TempoMouth.Smile,
                          "chart", null, null, null, null, 0, null, 0, 0.25, null),
        ["wrench"]  = new("wrench",  Arm(24, 8), Arm(96, -40), Legs.Stand, Eyes.Open, TempoMouth.Smile,
                          null, "wrench", null, null, null, 0, new Gesture(right: 10), 500, 0.5, null),
        ["icon"]    = new("icon",    Arm(24, 8), Arm(24, 8), Legs.Stand, Eyes.Open, TempoMouth.Smile,
                          null, null, null, null, null, 0, null, 0, 0.55, null),
        ["conduct"] = new("conduct", Arm(60, -30), Arm(130, 26), Legs.Tiptoe, Eyes.Happy, TempoMouth.Smile,
                          null, "baton", null, null, null, 0, new Gesture(left: -6, right: 18), 650, 0.55, null),
    };

    // ── Spec — matches CadenceTempoSpec ───────────────────────────────────────
    public sealed class TempoSpec
    {
        public string PoseName { get; }
        public double Level { get; }
        public int PeriodMs { get; }
        public Surface Surface { get; }
        public int Bubbles { get; }

        public TempoPose Pose => Poses.TryGetValue(PoseName, out var p) ? p : Poses["icon"];

        public double BeatSeconds => PeriodMs / 1000.0;
        public double CycleSeconds => BeatSeconds * 2;
        public double GestureDuration => Pose.Gesture != null ? CycleSeconds * 8 : 0;
        public bool Moves => Pose.Gesture != null;
        public bool ShowsBubbles => Moves && Bubbles > 0 && Level > 0.15;

        public TempoSpec(string poseName, double level = 0, int periodMs = 800,
            Surface surface = Surface.Wave, int bubbles = 0)
        {
            PoseName = poseName; Level = Math.Clamp(level, 0, 1); PeriodMs = periodMs;
            Surface = surface; Bubbles = bubbles;
        }
    }

    // ── Pose data classes ─────────────────────────────────────────────────────
    public sealed class TempoPose
    {
        public string Name { get; }
        public TempoArm Left { get; }
        public TempoArm Right { get; }
        public string? HeldLeft { get; }
        public string? HeldRight { get; }
        public string? Head { get; }
        public string? Front { get; }
        public Legs Legs { get; }
        public Eyes Eyes { get; }
        public TempoMouth Mouth { get; }
        public string? Badge { get; }
        public double Tilt { get; }
        public Gesture? Gesture { get; }
        public int? PeriodMs { get; }
        public double Level { get; }
        public Surface? Surface { get; }

        public TempoPose(string name, TempoArm left, TempoArm right, Legs legs, Eyes eyes, TempoMouth mouth,
            string? heldLeft = null, string? heldRight = null, string? head = null,
            string? front = null, string? badge = null, double tilt = 0,
            Gesture? gesture = null, int? periodMs = null, double level = 0, Surface? surface = null)
        {
            Name = name; Left = left; Right = right; Legs = legs; Eyes = eyes; Mouth = mouth;
            HeldLeft = heldLeft; HeldRight = heldRight; Head = head; Front = front; Badge = badge;
            Tilt = tilt; Gesture = gesture; PeriodMs = periodMs; Level = level; Surface = surface;
        }
    }

    public sealed class TempoArm
    {
        public double Shoulder { get; }
        public double Elbow { get; }
        public bool Front { get; }
        public TempoArm(double shoulder, double elbow, bool front = false)
        { Shoulder = shoulder; Elbow = elbow; Front = front; }
    }
    private static TempoArm Arm(double shoulder, double elbow, bool front = false) => new(shoulder, elbow, front);

    public enum Legs { Stand, Stride, Tiptoe, Hop, Sit, Cross, Lie }
    public enum Eyes { Open, Wide, Aside, Down, Happy, Calm, Closed, Droopy, One, Worried, Shades }
    public enum TempoMouth { Smile, Grin, Yawn, Rest, O, Worry }
    public enum Surface { Wave, Choppy, Calm, Still, Dotted }
    public enum BodyMove { Breathe, Rock, Hop }

    public sealed class Gesture
    {
        public double Left { get; }
        public double Right { get; }
        public bool Feet { get; }
        public BodyMove? Body { get; }
        public Gesture(double left = 0, double right = 0, bool feet = false, BodyMove? body = null)
        { Left = left; Right = right; Feet = feet; Body = body; }
    }

    private bool _specSet;

    public TempoView()
    {
        InitializeComponent();
        Loaded += OnLoaded;
        Unloaded += OnUnloaded;
    }

    /// <summary>Set the tempo spec. Starts the 8-beat gesture, or shows the held pose.</summary>
    public void SetSpec(TempoSpec spec)
    {
        StopGesture();

        _specSet = true;
        _cycleSeconds = spec.CycleSeconds;

        ApplyPose(spec.Pose);
        ApplyWater(spec.Level, spec.Surface);

        if (spec.Moves && !_reduceMotion && spec.GestureDuration > 0)
        {
            StartGesture(spec);
        }
    }

    public void SetReduceMotion(bool reduce)
    {
        _reduceMotion = reduce;
        if (_reduceMotion) StopGesture();
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        // Default to the "hello" pose if no spec was set, so Tempo is never blank.
        if (!_specSet)
        {
            SetSpec(new TempoSpec("hello", level: 0.3, periodMs: 520, surface: Surface.Wave));
        }
    }
    private void OnUnloaded(object sender, RoutedEventArgs e) => StopGesture();

    // ── Pose application ──────────────────────────────────────────────────────
    private void ApplyPose(TempoPose pose)
    {
        BodyRotate.Angle = pose.Tilt;

        ApplyLegs(pose.Legs);

        // Arms behind (drawn under glass) — left = side -1, right = side +1
        ApplyArmBehind(pose.Left, pose.HeldLeft, -1);
        ApplyArmBehind(pose.Right, pose.HeldRight, +1);

        // Arms front (drawn over glass) — only used when pose arm has Front=true
        ArmLFront.Visibility = Visibility.Collapsed;
        ArmRFront.Visibility = Visibility.Collapsed;
        HandLFront.Visibility = Visibility.Collapsed;
        HandRFront.Visibility = Visibility.Collapsed;

        ApplyFace(pose.Eyes, pose.Mouth);

        BadgeContainer.Visibility = pose.Badge != null ? Visibility.Visible : Visibility.Collapsed;
        if (pose.Badge != null) ApplyBadge(pose.Badge);

        HeadProp.Data = null;
        FrontProp.Data = null;
    }

    private void ApplyLegs(Legs legs)
    {
        HideAllLegs();

        switch (legs)
        {
            case Legs.Stand:
                SetLeg(LegLBack, LegLBackTint, FootLBack, FootLBackTint,
                    "M43 88 L41 98", "M42.4 88 L40.4 98", 35, 96, 34.4, 95);
                SetLeg(LegRBack, LegRBackTint, FootRBack, FootRBackTint,
                    "M57 88 L59 98", "M56.4 88 L58.4 98", 57, 96, 58, 95);
                Show(LegLBack, LegLBackTint, FootLBack, FootLBackTint,
                     LegRBack, LegRBackTint, FootRBack, FootRBackTint);
                break;

            case Legs.Stride:
                SetLeg(LegLBack, LegLBackTint, FootLBack, FootLBackTint,
                    "M43 88 L37 98", "M42.4 88 L36.4 98", 33, 96, 32.4, 95);
                SetLeg(LegRBack, LegRBackTint, FootRBack, FootRBackTint,
                    "M57 88 L63 96", "M56.4 88 L62.4 95", 59, 94, 58.4, 93);
                Show(LegLBack, LegLBackTint, FootLBack, FootLBackTint,
                     LegRBack, LegRBackTint, FootRBack, FootRBackTint);
                break;

            case Legs.Hop:
                SetLeg(LegLBack, LegLBackTint, FootLBack, FootLBackTint,
                    "M44 88 L42 95", "M43.4 88 L41.4 94", 37, 92, 36.4, 91);
                SetLeg(LegRBack, LegRBackTint, FootRBack, FootRBackTint,
                    "M56 88 L58 95", "M55.4 88 L57.4 94", 54, 92, 53.4, 91);
                Show(LegLBack, LegLBackTint, FootLBack, FootLBackTint,
                     LegRBack, LegRBackTint, FootRBack, FootRBackTint);
                break;

            case Legs.Tiptoe:
                SetLeg(LegLBack, LegLBackTint, FootLBack, FootLBackTint,
                    "M44 88 L43 101", "M43.4 88 L42.4 100", 38, 98, 37.4, 97);
                SetLeg(LegRBack, LegRBackTint, FootRBack, FootRBackTint,
                    "M56 88 L57 101", "M55.4 88 L56.4 100", 52, 98, 51.4, 97);
                Show(LegLBack, LegLBackTint, FootLBack, FootLBackTint,
                     LegRBack, LegRBackTint, FootRBack, FootRBackTint);
                break;

            case Legs.Sit:
                LegLFront.Data = Geometry.Parse("M31 88 L31 100");
                FootLFront.Margin = new Thickness(27, 96, 0, 0);
                LegRFront.Data = Geometry.Parse("M69 88 L69 100");
                FootRFront.Margin = new Thickness(65, 96, 0, 0);
                Show(LegLFront, FootLFront, LegRFront, FootRFront);
                break;

            case Legs.Cross:
                FootLBack.Width = 25; FootLBack.Height = 6.4;
                FootLBack.Margin = new Thickness(37.5, 95, 0, 0);
                FootRBack.Visibility = Visibility.Collapsed;
                Show(FootLBack);
                break;

            case Legs.Lie:
                BodyRotate.Angle = -80;
                break;
        }
    }

    private void HideAllLegs()
    {
        LegLBack.Visibility = Visibility.Collapsed;
        LegLBackTint.Visibility = Visibility.Collapsed;
        FootLBack.Visibility = Visibility.Collapsed;
        FootLBackTint.Visibility = Visibility.Collapsed;
        LegRBack.Visibility = Visibility.Collapsed;
        LegRBackTint.Visibility = Visibility.Collapsed;
        FootRBack.Visibility = Visibility.Collapsed;
        FootRBackTint.Visibility = Visibility.Collapsed;
        LegLFront.Visibility = Visibility.Collapsed;
        FootLFront.Visibility = Visibility.Collapsed;
        LegRFront.Visibility = Visibility.Collapsed;
        FootRFront.Visibility = Visibility.Collapsed;
        FootLBack.Width = 7.4; FootLBack.Height = 4.4;
    }

    private static void SetLeg(Path leg, Path tint, Ellipse foot, Ellipse footTint,
        string legData, string tintData, double fx, double fy, double tfx, double tfy)
    {
        leg.Data = Geometry.Parse(legData);
        tint.Data = Geometry.Parse(tintData);
        foot.Margin = new Thickness(fx, fy, 0, 0);
        footTint.Margin = new Thickness(tfx, tfy, 0, 0);
    }

    private static void Show(params Shape[] shapes)
    {
        foreach (var s in shapes) s.Visibility = Visibility.Visible;
    }

    // ── Arms ──────────────────────────────────────────────────────────────────
    // macOS: shoulder at (50 ± 33.5, 66); arm = shoulder→elbow→hand, two-tone capsule.
    // side = -1 for left arm, +1 for right arm.
    private void ApplyArmBehind(TempoArm arm, string? prop, double side)
    {
        var shoulder = new Point(GlassCenter.X + side * ShoulderOffsetX, ShoulderY);

        // Upper arm direction: side * sin(angle), cos(angle)
        var uDir = VectorFromAngle(arm.Shoulder, side);
        var elbow = new Point(shoulder.X + UpperArm * uDir.X, shoulder.Y + UpperArm * uDir.Y);

        // Forearm: shoulder + elbow bend
        var foreAngle = arm.Shoulder + arm.Elbow;
        var wDir = VectorFromAngle(foreAngle, side);
        var hand = new Point(elbow.X + Forearm * wDir.X, elbow.Y + Forearm * wDir.Y);

        var geom = CapsuleGeometry(shoulder, elbow, hand);
        var tintGeom = CapsuleGeometry(
            new Point(shoulder.X - 0.8, shoulder.Y - 1),
            new Point(elbow.X - 0.8, elbow.Y - 1),
            new Point(hand.X - 0.8, hand.Y - 1));

        // Pick elements by side
        (Path armEl, Path tintEl, Ellipse handEl, Ellipse tintHandEl) = side > 0
            ? (ArmRBack, ArmRBackTint, HandRBack, HandRBackTint)
            : (ArmLBack, ArmLBackTint, HandLBack, HandLBackTint);

        armEl.Data = geom;
        tintEl.Data = tintGeom;

        var hSize = 5.6;
        handEl.Margin = new Thickness(hand.X - hSize / 2, hand.Y - hSize / 2, 0, 0);
        var thSize = 4.2;
        tintHandEl.Margin = new Thickness(hand.X - thSize / 2 - 0.9, hand.Y - thSize / 2 - 1, 0, 0);

        Show(armEl, tintEl, handEl, tintHandEl);
    }

    // macOS vector(deg, side) = (side * sin(r), cos(r))
    private static Vector VectorFromAngle(double degrees, double side)
    {
        var r = degrees * Math.PI / 180.0;
        return new Vector(side * Math.Sin(r), Math.Cos(r));
    }

    private static StreamGeometry CapsuleGeometry(Point shoulder, Point elbow, Point hand)
    {
        var g = new StreamGeometry();
        using (var ctx = g.Open())
        {
            ctx.BeginFigure(shoulder, isFilled: false, isClosed: false);
            ctx.LineTo(elbow, isStroked: true, isSmoothJoin: false);
            ctx.LineTo(hand, isStroked: true, isSmoothJoin: false);
        }
        g.Freeze();
        return g;
    }

    // ── Face ──────────────────────────────────────────────────────────────────
    private void ApplyFace(Eyes eyes, TempoMouth mouth)
    {
        EyeL.Visibility = Visibility.Visible;
        EyeR.Visibility = Visibility.Visible;
        EyeLGlint.Visibility = Visibility.Visible;
        EyeRGlint.Visibility = Visibility.Visible;

        EyeL.Width = 3.2; EyeL.Height = 4.4;
        EyeR.Width = 3.2; EyeR.Height = 4.4;
        EyeL.Margin = new Thickness(36, 51.8, 0, 0);
        EyeR.Margin = new Thickness(60.8, 51.8, 0, 0);
        EyeLGlint.Margin = new Thickness(37, 50.2, 0, 0);
        EyeRGlint.Margin = new Thickness(61.8, 50.2, 0, 0);

        switch (eyes)
        {
            case Eyes.Wide:
                EyeL.Width = 4.2; EyeL.Height = 4.6;
                EyeR.Width = 4.2; EyeR.Height = 4.6;
                break;
            case Eyes.Aside:
                EyeL.Margin = new Thickness(33, 51.8, 0, 0);
                EyeR.Margin = new Thickness(57.8, 51.8, 0, 0);
                break;
            case Eyes.Down:
                EyeL.Margin = new Thickness(36, 54.2, 0, 0);
                EyeR.Margin = new Thickness(60.8, 54.2, 0, 0);
                break;
            case Eyes.Closed:
                EyeL.Visibility = Visibility.Collapsed;
                EyeR.Visibility = Visibility.Collapsed;
                EyeLGlint.Visibility = Visibility.Collapsed;
                EyeRGlint.Visibility = Visibility.Collapsed;
                break;
            case Eyes.Droopy:
                EyeL.Margin = new Thickness(36, 53, 0, 0);
                EyeR.Margin = new Thickness(60.8, 53, 0, 0);
                break;
            case Eyes.One:
                EyeR.Visibility = Visibility.Collapsed;
                EyeRGlint.Visibility = Visibility.Collapsed;
                break;
        }

        double my = EyeLine + 10;
        switch (mouth)
        {
            case TempoMouth.Smile:
                Mouth.Data = Geometry.Parse($"M{GlassCenter.X - 5} {my - 1} q5 4.5 10 0");
                Mouth.Stroke = (Brush)FindResource("TempoInk");
                Mouth.StrokeThickness = 3;
                Mouth.Fill = null;
                break;
            case TempoMouth.Grin:
                Mouth.Data = Geometry.Parse($"M{GlassCenter.X - 7} {my - 2.5} h14 q0 9 -7 9 t-7 -9 z");
                Mouth.Stroke = null;
                Mouth.Fill = (Brush)FindResource("TempoInk");
                break;
            case TempoMouth.Rest:
                Mouth.Data = Geometry.Parse($"M{GlassCenter.X - 3.5} {my} h7");
                Mouth.Stroke = (Brush)FindResource("TempoInk");
                Mouth.StrokeThickness = 3;
                Mouth.Fill = null;
                break;
            case TempoMouth.O:
                Mouth.Data = Geometry.Parse($"M{GlassCenter.X - 2.4} {my - 2.9} a2.4 2.9 0 1 0 4.8 0 a2.4 2.9 0 1 0 -4.8 0");
                Mouth.Stroke = (Brush)FindResource("TempoInk");
                Mouth.StrokeThickness = 1;
                Mouth.Fill = null;
                break;
            case TempoMouth.Worry:
                Mouth.Data = Geometry.Parse($"M{GlassCenter.X - 5} {my + 2} q5 -4 10 0");
                Mouth.Stroke = (Brush)FindResource("TempoInk");
                Mouth.StrokeThickness = 3;
                Mouth.Fill = null;
                break;
            case TempoMouth.Yawn:
                Mouth.Data = null;
                break;
        }
    }

    private void ApplyBadge(string kind)
    {
        BadgeSymbol.Data = null;
        switch (kind)
        {
            case "sun":
                BadgeSymbol.Data = Geometry.Parse("M83 18 a3 3 0 1 0 6 0 a3 3 0 1 0 -6 0 z");
                BadgeSymbol.Stroke = (Brush)FindResource("TempoSun");
                BadgeSymbol.StrokeThickness = 1.6;
                BadgeSymbol.Fill = null;
                break;
            case "z":
                BadgeSymbol.Fill = (Brush)FindResource("TempoInk");
                break;
            case "bang":
                BadgeSymbol.Fill = (Brush)FindResource("TempoAlarm");
                break;
            case "question":
                BadgeSymbol.Fill = (Brush)FindResource("TempoInk");
                break;
        }
    }

    // ── Water ─────────────────────────────────────────────────────────────────
    private void ApplyWater(double level, Surface? surface)
    {
        double cy = GlassCenter.Y;
        double ri = WaterRadius;
        double y = cy + ri - 2 * ri * level;

        WaterFill.Data = Geometry.Parse($"{SurfacePath(surface ?? Surface.Wave, y)} V104 H2 Z");
        WaterSurface.Data = Geometry.Parse(SurfacePath(surface ?? Surface.Wave, y));

        WaterClip.Width = 2 * ri;
        WaterClip.Height = 2 * ri;
        WaterClip.Margin = new Thickness(GlassCenter.X - ri, cy - ri, 0, 0);
    }

    private static string SurfacePath(Surface surface, double y)
    {
        return surface switch
        {
            Surface.Choppy => $"M2 {y} q6 -4.6 12 0 t12 0 t12 0 t12 0 t12 0 t12 0 t12 0 t12 0",
            Surface.Calm   => $"M2 {y} q12 -1.4 24 0 t24 0 t24 0 t24 0",
            Surface.Still  => $"M2 {y} H98",
            Surface.Dotted => $"M2 {y} q12 -2 24 0 t24 0 t24 0 t24 0 t24 0",
            _ => $"M2 {y} q12 -3.2 24 0 t24 0 t24 0 t24 0 t24 0",
        };
    }

    // ── Gesture animation ─────────────────────────────────────────────────────
    // The gesture plays ONCE for 8 beats, then Tempo holds still. No RepeatBehavior,
    // no loop, no idle animation. FillBehavior.Stop leaves the end state as the held pose.
    private void StartGesture(TempoSpec spec)
    {
        var pose = spec.Pose;
        var gesture = pose.Gesture!;
        double beat = spec.BeatSeconds;
        double cycle = spec.CycleSeconds;

        var sb = new Storyboard();

        // Body move
        if (gesture.Body == BodyMove.Breathe)
        {
            // scale: 1 → 1.025 (x), 1 → 0.975 (y), → 1 ; per cycle, 8 cycles
            AddKeyFrame(sb, BodyScale, ScaleTransform.ScaleXProperty,
                new[] { 0d, 0.5d, 1d }, new[] { 1d, 1.025d, 1d }, cycle);
            AddKeyFrame(sb, BodyScale, ScaleTransform.ScaleYProperty,
                new[] { 0d, 0.5d, 1d }, new[] { 1d, 0.975d, 1d }, cycle);
        }
        else if (gesture.Body == BodyMove.Rock)
        {
            // rotate: 0 → +4 → 0 → -4 → 0 (degrees) per cycle
            AddKeyFrame(sb, BodyRotate, RotateTransform.AngleProperty,
                new[] { 0d, 0.25d, 0.5d, 0.75d, 1d },
                new[] { 0d, 4d, 0d, -4d, 0d }, cycle);
        }
        else if (gesture.Body == BodyMove.Hop)
        {
            // translate Y: 0 → -7 → 0 → 0 per cycle
            AddKeyFrame(sb, BodyTranslate, TranslateTransform.YProperty,
                new[] { 0d, 0.3d, 0.6d, 1d },
                new[] { 0d, -7d, 0d, 0d }, cycle);
        }

        // Arm swings (left & right arms swing in opposite directions)
        if (gesture.Left != 0)
        {
            var swingLeft = new RotateTransform();
            ArmLBack.RenderTransform = swingLeft;
            AddKeyFrame(sb, swingLeft, RotateTransform.AngleProperty,
                new[] { 0d, 0.25d, 0.5d, 0.75d, 1d },
                new[] { 0d, gesture.Left * -1, 0d, gesture.Left, 0d }, cycle);
        }
        if (gesture.Right != 0)
        {
            var swingRight = new RotateTransform();
            ArmRBack.RenderTransform = swingRight;
            AddKeyFrame(sb, swingRight, RotateTransform.AngleProperty,
                new[] { 0d, 0.25d, 0.5d, 0.75d, 1d },
                new[] { 0d, gesture.Right, 0d, -gesture.Right, 0d }, cycle);
        }

        // Water slosh
        double slosh = surfaceSloshAmount(spec.Surface);
        if (slosh != 0)
        {
            var sloshXform = new RotateTransform();
            WaterClip.RenderTransform = sloshXform;
            AddKeyFrame(sb, sloshXform, RotateTransform.AngleProperty,
                new[] { 0d, 0.25d, 0.5d, 0.75d, 1d },
                new[] { 0d, slosh, 0d, -slosh, 0d }, cycle);
        }

        // Duration = 8 cycles; animation runs once, then stops
        sb.Duration = TimeSpan.FromSeconds(cycle * 8);
        sb.FillBehavior = FillBehavior.Stop;
        sb.Completed += (_, _) => { /* hold pose — transforms stay at final keyframe values */ };
        sb.Begin(this, isControllable: true);
        _gestureStoryboard = sb;
    }

    private double surfaceSloshAmount(Surface? surface) => surface switch
    {
        Surface.Choppy => 14,
        Surface.Calm => 6,
        Surface.Wave => 12,
        _ => 0
    };

    private void StopGesture()
    {
        _gestureStoryboard?.Stop();
        _gestureStoryboard = null;

        BodyRotate.Angle = 0;
        BodyScale.ScaleX = 1;
        BodyScale.ScaleY = 1;
        BodyTranslate.X = 0;
        BodyTranslate.Y = 0;

        ArmLBack.RenderTransform = null;
        ArmRBack.RenderTransform = null;
        WaterClip.RenderTransform = null;
    }

    // ── Helpers ───────────────────────────────────────────────────────────────
    private static void AddKeyFrame(Storyboard sb, DependencyObject target, DependencyProperty property,
        double[] keyTimes, double[] keyValues, double cycleSeconds)
    {
        if (keyTimes.Length == 0) return;
        var ease = new KeySpline(0.22, 0.61, 0.36, 1);
        var anim = new DoubleAnimationUsingKeyFrames
        {
            Duration = TimeSpan.FromSeconds(cycleSeconds),
            FillBehavior = FillBehavior.Stop
        };
        for (int i = 0; i < keyTimes.Length; i++)
        {
            anim.KeyFrames.Add(new SplineDoubleKeyFrame
            {
                KeyTime = KeyTime.FromTimeSpan(TimeSpan.FromSeconds(keyTimes[i] * cycleSeconds)),
                Value = keyValues[i],
                KeySpline = ease
            });
        }
        Storyboard.SetTarget(anim, target);
        Storyboard.SetTargetProperty(anim, new PropertyPath(property.Name));
        sb.Children.Add(anim);
    }
}
