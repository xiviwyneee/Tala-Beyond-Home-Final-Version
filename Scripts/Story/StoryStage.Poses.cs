using Godot;

namespace TalaRover;

public partial class StoryStage
{
    // Mask edges follow the collars in the original sprites.
    private static readonly Vector2[] TalaCollar = [new(0,144),new(51,144),new(76,151),new(112,159),
        new(159,172),new(179,169),new(197,153),new(231,144)];
    private static readonly Vector2[] SinagCollar = [new(0,174),new(52,174),new(75,184),new(112,191),
        new(155,194),new(184,187),new(218,174)];
    private static readonly Vector2[] EngineerCollar = [new(0,69),new(23,68),new(39,73),new(50,78),
        new(82,78),new(98,73),new(113,64),new(126,64)];

    private void DrawArticulatedActor(Texture2D texture, Rect2 source, Rect2 body, Vector2 feet,
        float facing, Crew actor, Color grade)
    {
        bool speaking = Speaker == actor;
        bool moduleCheck = View == Screen.Story && Beat == 3;
        float scan = actor == Crew.Sinag && moduleCheck ? Cue(.27f, .76f, 1.28f, 1.89f) : 0;
        float angle = actor switch
        {
            Crew.Tala when speaking => .045f * Cue(.23f, .48f, .58f, .9f) + .084f * Cue(1.03f, 1.29f, 1.4f, 1.86f),
            Crew.Tala when moduleCheck => .064f * Cue(.43f, .81f, 1.28f, 1.97f),
            Crew.Sinag when View == Screen.Title => -.09f * Cue(1.75f, 2.15f, 2.5f, 3.1f),
            Crew.Sinag when moduleCheck => .16f * scan - .065f * Cue(1.54f, 1.83f, 1.91f, 2.42f),
            Crew.Sinag when speaking => .1f * Cue(.33f, .68f, .91f, 1.43f),
            Crew.Engineer when EngineerAtRadio => .079f * Cue(.31f, .65f, .91f, 1.35f) + .052f * Cue(1.71f, 1.93f, 2.03f, 2.36f),
            Crew.Engineer when speaking => .06f * Cue(.46f, .75f, .93f, 1.43f),
            _ => 0
        };
        if (angle == 0 && !(actor == Crew.Engineer && EngineerAtRadio))
        {
            DrawTextureRectRegion(texture, body, source, grade);
            return;
        }

        var (collar, joint) = actor switch
        {
            Crew.Sinag => (SinagCollar, new Vector2(128, 191)),
            Crew.Engineer => (EngineerCollar, new Vector2(71, 74)),
            _ => (TalaCollar, new Vector2(128, 161))
        };
        float width = source.Size.X;
        Vector2[] torso = [.. collar, source.Size, new(0, source.Size.Y)];
        DrawCutout(texture, source, body, torso, grade);

        // Rotate the helmet from its collar while the suit and boots stay in the original pose.
        Vector2 pivot = (body.Position + joint * (body.Size / source.Size)).Round();
        var offset = pivot - pivot.Rotated(angle);
        DrawSetTransform(feet + offset * new Vector2(facing, 1), angle * facing, new Vector2(facing, 1));
        Vector2[] helmet = [Vector2.Zero, new(width, 0), .. collar.Reverse().Select(point => point + Vector2.Down * 2)];
        DrawCutout(texture, source, body, helmet, grade);
        if (scan > 0)
            DrawCompressedFeature(texture, source, body, new(669, 680, 77, 54), 8, 38, 1 - .64f * scan, grade);

    }

    private void DrawCutout(Texture2D texture, Rect2 source, Rect2 body, Vector2[] mask, Color tint)
    {
        var draw = new Vector2[mask.Length];
        var uv = new Vector2[mask.Length];
        Vector2 scale = body.Size / source.Size;
        Vector2 atlas = texture.GetSize();
        for (int i = 0; i < mask.Length; i++)
        {
            draw[i] = body.Position + mask[i] * scale;
            uv[i] = (source.Position + mask[i]) / atlas;
        }
        DrawPolygon(draw, new[] { tint }, uv, texture);
    }
}
