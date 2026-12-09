using Godot;

namespace TalaRover;

internal partial class HirayaClosingShot : Control
{
    private const double ArrivalDuration = 7.2;
    private const float StartX = 422, HomeX = 1160, ServiceRoadY = 531;
    private static readonly Color FilmGrade = new("eedfe9");
    private static readonly Color RoverGrade = new("ddcfe2");
    private Texture2D pad = null!, body = null!, wheel = null!, rail = null!;
    private double time;

    internal bool ReducedMotion { get; init; }
    internal bool HasArrived => ReducedMotion || time >= ArrivalDuration;
    internal float RoverWorldX => Mathf.Lerp(StartX, HomeX, ArrivalEase(.35, ArrivalDuration));
    internal Rect2 SourceRegion
    {
        get
        {
            float pullback = ArrivalEase(0, ArrivalDuration);
            float width = Mathf.Lerp(1485, 1672, pullback);
            float height = width * Size.Y / Size.X;
            return new Rect2(Mathf.Lerp(60, 0, pullback), Mathf.Lerp(77, 65, pullback), width, height);
        }
    }

    public override void _Ready()
    {
        pad = Art.Load("hiraya-pad");
        body = Art.Load("chapter-rover-body");
        wheel = Art.Load("chapter-rover-wheel");
        rail = Art.Load("chapter-cargo-rail");
        SetProcess(!ReducedMotion);
    }

    public override void _Process(double delta)
    {
        time = Math.Min(time + delta, ArrivalDuration);
        QueueRedraw();
        if (HasArrived) SetProcess(false);
    }

    public override void _Draw()
    {
        Rect2 source = SourceRegion;
        var frame = new Rect2(Vector2.Zero, Size);
        DrawTextureRectRegion(pad, frame, source, FilmGrade);

        // The service road runs behind the lit edge of the landing pad.
        float scale = Size.X / source.Size.X;
        Vector2 feet = (new Vector2(RoverWorldX, ServiceRoadY) - source.Position) * scale;
        DrawRover(feet, scale);
        DrawLowerGrade();
    }

    private void DrawRover(Vector2 feet, float sceneScale)
    {
        const float roverScale = .81f;
        float unit = sceneScale * roverScale;
        Vector2 origin = (feet - new Vector2(114, 110) * unit).Round();
        float spin = (RoverWorldX - StartX) / (22 * roverScale);
        DrawSetTransform(feet.Round(), 0, new Vector2(1, .12f));
        DrawCircle(Vector2.Zero, 94 * unit, new Color("181225a5"));
        foreach (int x in new[] { 42, 186 })
        {
            DrawSetTransform((origin + new Vector2(x, 88) * unit).Round(), spin);
            DrawTextureRect(wheel, new Rect2(-24 * unit, -24 * unit, 48 * unit, 48 * unit), false, RoverGrade);
        }
        DrawSetTransform(Vector2.Zero);
        Vector2 saddle = origin + new Vector2(58, 18) * unit;
        Vector2 mount = origin + new Vector2(75, 61) * unit;
        DrawLine(saddle, mount, new Color("2a2134"), 13 * unit);
        DrawLine(saddle, mount, new Color("b37d78"), 7 * unit);
        DrawTextureRect(body, new Rect2(origin, body.GetSize() * unit), false, RoverGrade);
        DrawTextureRect(rail, new Rect2(origin + new Vector2(30, 1) * unit, new Vector2(71, 25) * unit), false, RoverGrade);
    }

    private void DrawLowerGrade()
    {
        Vector2[] edge = [new(0, Size.Y - 78), new(Size.X, Size.Y - 78), Size, new(0, Size.Y)];
        Color shade = new("100c1d89");
        Color clear = new(shade, 0);
        DrawPolygon(edge, [clear, clear, shade, shade]);
    }

    private float ArrivalEase(double start, double end) =>
        ReducedMotion ? 1 : Mathf.SmoothStep(0, 1, (float)Math.Clamp((time - start) / (end - start), 0, 1));
}
