using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;

namespace LivingWorld;

internal enum Act { Idle, Walk, Run, Wave, Talk, Think, Point, Stretch, Shrug, Play, Dance, Sleep, LookAround, Sit }

internal sealed class Resident
{
    public string Name { get; set; } = "";
    public double X { get; set; }
    public double Energy { get; set; } = .8;
    public double Curiosity { get; set; } = .7;
    public double Social { get; set; } = .6;
    public double Mood { get; set; } = .7;
    public double Confidence { get; set; } = .6;
    public double Age { get; set; }
    public double Phase { get; set; }
    public double Facing { get; set; } = 1;
    public Act Action { get; set; } = Act.Idle;
    public Act Gesture { get; set; } = Act.Idle;
    public double ActionTime { get; set; }
    public double ActionDuration { get; set; } = 2;
    public double TargetX { get; set; }
    public int Partner { get; set; } = -1;
    public List<string> Memories { get; set; } = new();
    [JsonIgnore]
    public Random Rng { get; } = new();
    public string Goal { get; set; } = "explore";
}

internal sealed class WorldSave
{
    public double Elapsed { get; set; }
    public List<Resident> Residents { get; set; } = new();
}

public sealed class WorldView : FrameworkElement
{
    private readonly DispatcherTimer timer;
    private readonly List<Resident> residents = new();
    private readonly Random rng = new();
    private readonly StopwatchClock clock = new();
    private readonly string savePath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "LivingWorld", "world.json");
    private double elapsed;
    private double width = 1920, height = 1080;
    private double floor;
    private double saveTick;
    private double ambience;

    public WorldView()
    {
        Focusable = true;
        Loaded += (_, _) => { Focus(); InitializeWorld(); };
        timer = new DispatcherTimer(DispatcherPriority.Render) { Interval = TimeSpan.FromMilliseconds(16) };
        timer.Tick += (_, _) => Tick();
        timer.Start();
        CompositionTarget.Rendering += OnRendering;
        Unloaded += (_, _) => { CompositionTarget.Rendering -= OnRendering; Save(); };
    }

    private void OnRendering(object? sender, EventArgs e) => InvalidateVisual();

    private void InitializeWorld()
    {
        width = Math.Max(800, ActualWidth);
        height = Math.Max(600, ActualHeight);
        floor = height * .79;
        try
        {
            if (File.Exists(savePath))
            {
                var saved = JsonSerializer.Deserialize<WorldSave>(File.ReadAllText(savePath));
                if (saved != null && saved.Residents.Count >= 3)
                {
                    elapsed = saved.Elapsed;
                    residents.AddRange(saved.Residents.Take(5));
                }
            }
        }
        catch { }
        if (residents.Count == 0)
        {
            string[] names = { "Ari", "Nox", "Mira", "Echo" };
            for (int i = 0; i < names.Length; i++)
            {
                var r = new Resident
                {
                    Name = names[i], X = width * (i + 1) / (names.Length + 1),
                    Energy = .65 + rng.NextDouble() * .35,
                    Curiosity = .45 + rng.NextDouble() * .5,
                    Social = .35 + rng.NextDouble() * .6,
                    Mood = .55 + rng.NextDouble() * .4,
                    Confidence = .25 + rng.NextDouble() * .7,
                    Phase = rng.NextDouble() * Math.PI * 2
                };
                r.TargetX = r.X;
                residents.Add(r);
            }
        }
        foreach (var r in residents)
        {
            r.X = Math.Clamp(r.X, 70, width - 70);
            r.TargetX = r.X;
            if (r.Action == Act.Walk || r.Action == Act.Run) r.Action = Act.Idle;
            if (r.ActionDuration <= 0) r.ActionDuration = 2;
        }
    }

    private void Tick()
    {
        double dt = Math.Clamp(clock.Step(), .001, .05);
        if (ActualWidth > 0 && Math.Abs(ActualWidth - width) > 2)
        {
            width = ActualWidth; height = ActualHeight; floor = height * .79;
            foreach (var r in residents) r.X = Math.Clamp(r.X, 60, width - 60);
        }
        elapsed += dt;
        ambience += dt;
        foreach (var r in residents) UpdateResident(r, dt);
        saveTick += dt;
        if (saveTick >= 15) { Save(); saveTick = 0; }
    }

    private void UpdateResident(Resident r, double dt)
    {
        r.Age += dt;
        r.Phase += dt;
        r.ActionTime += dt;
        r.Energy = Math.Clamp(r.Energy + (r.Action == Act.Sleep ? dt * .065 : -dt * .0018), 0, 1);
        r.Curiosity = Math.Clamp(r.Curiosity + dt * (r.Action == Act.LookAround ? .018 : -.001), 0, 1);
        if (r.Action is Act.Walk or Act.Run)
        {
            double speed = r.Action == Act.Run ? 155 : 78;
            double dx = r.TargetX - r.X;
            if (Math.Abs(dx) > 3)
            {
                r.Facing = Math.Sign(dx);
                r.X += Math.Sign(dx) * Math.Min(Math.Abs(dx), speed * dt);
            }
            else { r.Action = Act.Idle; r.ActionTime = 0; r.ActionDuration = 1 + rng.NextDouble() * 2; }
        }
        if (r.Action == Act.Sleep) r.Energy = Math.Clamp(r.Energy + dt * .05, 0, 1);
        if (r.Action == Act.Play || r.Action == Act.Dance)
        {
            r.Mood = Math.Clamp(r.Mood + dt * .025, 0, 1);
            r.Energy = Math.Clamp(r.Energy - dt * .012, 0, 1);
        }
        if (r.Action == Act.Talk) r.Social = Math.Clamp(r.Social + dt * .025, 0, 1);

        if (r.ActionTime >= r.ActionDuration) Decide(r);
        r.X = Math.Clamp(r.X, 65, width - 65);
    }

    private void Decide(Resident r)
    {
        var nearby = residents.Where(x => x != r && Math.Abs(x.X - r.X) < width * .29)
            .OrderBy(x => Math.Abs(x.X - r.X)).ToList();
        double roll = r.Rng.NextDouble();
        if (r.Energy < .2)
        {
            Begin(r, Act.Sleep, 7 + r.Rng.NextDouble() * 7);
            Remember(r, "found a quiet place to sleep");
        }
        else if (r.Social < .3 && nearby.Count > 0 && roll < .75)
        {
            var friend = nearby[0];
            r.Partner = residents.IndexOf(friend);
            r.TargetX = Math.Clamp(friend.X - r.Facing * 92, 70, width - 70);
            Begin(r, Act.Walk, 2.5 + r.Rng.NextDouble() * 2);
            Remember(r, "wanted to see " + friend.Name);
        }
        else if (roll < .18)
        {
            Begin(r, Act.Play, 2.5 + r.Rng.NextDouble() * 3);
            r.Gesture = Act.Play;
        }
        else if (roll < .36 && nearby.Count > 0)
        {
            var friend = nearby[0];
            r.Facing = friend.X >= r.X ? 1 : -1;
            r.Partner = residents.IndexOf(friend);
            Begin(r, Act.Wave, 1.7 + r.Rng.NextDouble());
            Remember(r, "waved at " + friend.Name);
        }
        else if (roll < .53)
        {
            Begin(r, Act.Think, 2 + r.Rng.NextDouble() * 2);
            r.Gesture = Act.Think;
        }
        else if (roll < .66)
        {
            Begin(r, Act.Stretch, 2 + r.Rng.NextDouble() * 2);
            r.Gesture = Act.Stretch;
        }
        else if (roll < .78)
        {
            Begin(r, Act.LookAround, 1.5 + r.Rng.NextDouble() * 2.5);
            r.Gesture = Act.Point;
        }
        else
        {
            r.TargetX = Math.Clamp(r.X + (r.Rng.NextDouble() * 2 - 1) * width * .23, 70, width - 70);
            Begin(r, Act.Walk, 2.5 + r.Rng.NextDouble() * 4);
        }
        r.Social = Math.Clamp(r.Social + (r.Rng.NextDouble() - .4) * .08, .05, 1);
    }

    private static void Begin(Resident r, Act act, double duration)
    {
        r.Action = act; r.ActionTime = 0; r.ActionDuration = duration; r.Gesture = act;
    }

    private static void Remember(Resident r, string memory)
    {
        r.Memories.Add(memory);
        if (r.Memories.Count > 20) r.Memories.RemoveAt(0);
    }

    private void Save()
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(savePath)!);
            File.WriteAllText(savePath, JsonSerializer.Serialize(new WorldSave { Elapsed = elapsed, Residents = residents }));
        }
        catch { }
    }

    protected override void OnRender(DrawingContext dc)
    {
        base.OnRender(dc);
        width = ActualWidth > 0 ? ActualWidth : width;
        height = ActualHeight > 0 ? ActualHeight : height;
        floor = height * .79;
        dc.DrawRectangle(Brushes.Black, null, new Rect(0, 0, width, height));
        foreach (var r in residents) DrawResident(dc, r);
    }

    private void DrawResident(DrawingContext dc, Resident r)
    {
        double t = elapsed;
        double stride = Math.Sin(r.Phase * 7.0) * (r.Action is Act.Walk or Act.Run ? 19 : 1.2);
        double bob = r.Action is Act.Walk or Act.Run ? Math.Abs(Math.Sin(r.Phase * 7)) * 4 :
                     r.Action == Act.Play || r.Action == Act.Dance ? Math.Abs(Math.Sin(t * 7 + r.Phase)) * 11 :
                     Math.Sin(t * 1.8 + r.Phase) * 1.5;
        if (r.Action == Act.Sleep) bob = Math.Sin(t * 1.4 + r.Phase);
        double x = r.X, cy = floor - 112 + bob;
        Point head = new(x, cy - 35), neck = new(x, cy - 10), hip = new(x, cy + 45);
        Point sl = new(x - 14, cy), sr = new(x + 14, cy);
        Point le = new(x - 24, cy + 18), re = new(x + 24, cy + 18);
        Point lh = new(x - 32, cy + 40), rh = new(x + 32, cy + 40);
        Point kl = new(x - 12 + stride * .5, cy + 70), kr = new(x + 12 - stride * .5, cy + 70);
        Point fl = new(x - 14 + stride, floor - 3), fr = new(x + 14 - stride, floor - 3);

        if (r.Action == Act.Sleep)
        {
            head = new(x + 16, cy - 10); neck = new(x + 5, cy + 3); hip = new(x - 13, cy + 30);
            sl = new(x - 1, cy + 7); sr = new(x + 8, cy + 8);
            le = new(x - 17, cy + 14); lh = new(x - 28, cy + 22);
            re = new(x + 19, cy + 14); rh = new(x + 28, cy + 21);
            kl = new(x - 29, cy + 41); fl = new(x - 46, floor - 3);
            kr = new(x - 5, cy + 44); fr = new(x - 22, floor - 3);
        }
        else
        {
            double wave = Math.Sin(t * 8 + r.Phase);
            switch (r.Gesture)
            {
                case Act.Wave:
                    re = new(x + 26, cy - 26); rh = new(x + 34 + wave * 10, cy - 56 + wave * 5); break;
                case Act.Point:
                    re = new(x + 25, cy - 5); rh = new(x + 62, cy - 28); break;
                case Act.Think:
                    re = new(x + 24, cy + 12); rh = new(x + 12, cy - 20);
                    le = new(x - 24, cy + 18); lh = new(x - 32, cy + 40); break;
                case Act.Stretch:
                    le = new(x - 34, cy - 37); lh = new(x - 48, cy - 67);
                    re = new(x + 34, cy - 37); rh = new(x + 48, cy - 67); break;
                case Act.Shrug:
                    le = new(x - 36, cy - 15); lh = new(x - 50, cy - 31);
                    re = new(x + 36, cy - 15); rh = new(x + 50, cy - 31); break;
                case Act.Play:
                case Act.Dance:
                    double swing = Math.Sin(t * 6 + r.Phase) * 19;
                    le = new(x - 34, cy - 5 - swing * .25); lh = new(x - 51, cy - 23 - swing);
                    re = new(x + 34, cy + 3 + swing * .25); rh = new(x + 51, cy - 12 + swing); break;
            }
        }

        // Soft halo: layered white strokes produce a restrained neon bloom on pure black.
        var glow = new RadialGradientBrush(Color.FromArgb(24, 230, 245, 255), Color.FromArgb(0, 255, 255, 255));
        dc.DrawEllipse(glow, null, new Point(x, cy + 5), 76, 104);

        DrawLimb(dc, head, neck, 4.5);
        DrawLimb(dc, neck, hip, 4.5);
        DrawLimb(dc, sl, sr, 3.5);
        DrawLimb(dc, sl, le, 3.5); DrawLimb(dc, le, lh, 3.5);
        DrawLimb(dc, sr, re, 3.5); DrawLimb(dc, re, rh, 3.5);
        DrawLimb(dc, hip, kl, 3.5); DrawLimb(dc, kl, fl, 3.5);
        DrawLimb(dc, hip, kr, 3.5); DrawLimb(dc, kr, fr, 3.5);

        dc.DrawEllipse(null, new Pen(new SolidColorBrush(Color.FromRgb(235, 246, 255)), 3.5), head, 14, 14);
        if (r.Action != Act.Sleep)
        {
            double eyeX = head.X + r.Facing * 4;
            dc.DrawEllipse(Brushes.White, null, new Point(eyeX, head.Y - 1), 1.5, 1.5);
        }
        else
        {
            dc.DrawLine(new Pen(Brushes.White, 1.4), new Point(head.X - 4, head.Y + 2), new Point(head.X + 3, head.Y + 2));
            DrawText(dc, "z", new Point(head.X + 27, head.Y - 28), 13, .45);
            DrawText(dc, "z", new Point(head.X + 39, head.Y - 45), 10, .3);
        }
    }

    private static void DrawLimb(DrawingContext dc, Point a, Point b, double width)
    {
        var glowPen = new Pen(new SolidColorBrush(Color.FromArgb(28, 220, 240, 255)), width * 4);
        glowPen.StartLineCap = PenLineCap.Round; glowPen.EndLineCap = PenLineCap.Round;
        var pen = new Pen(Brushes.White, width);
        pen.StartLineCap = PenLineCap.Round; pen.EndLineCap = PenLineCap.Round;
        dc.DrawLine(glowPen, a, b);
        dc.DrawLine(pen, a, b);
        dc.DrawEllipse(Brushes.White, null, a, width * .52, width * .52);
    }

    private static void DrawText(DrawingContext dc, string text, Point p, double size, double opacity)
    {
        var ft = new FormattedText(text, System.Globalization.CultureInfo.InvariantCulture,
            FlowDirection.LeftToRight, new Typeface("Segoe UI"), size,
            new SolidColorBrush(Color.FromArgb((byte)(255 * opacity), 255, 255, 255)), 1.0);
        dc.DrawText(ft, p);
    }

    private sealed class StopwatchClock
    {
        private long last = System.Diagnostics.Stopwatch.GetTimestamp();
        public double Step()
        {
            long now = System.Diagnostics.Stopwatch.GetTimestamp();
            double dt = (now - last) / (double)System.Diagnostics.Stopwatch.Frequency;
            last = now; return dt;
        }
    }
}