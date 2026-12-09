using Godot;

namespace TalaRover;

public partial class Prologue
{
    private static readonly string[] GroupSeven = ["Berganio", "Calzado", "Cortez", "Pacon", "Silveron"];
    private bool medicalBriefingResume;

    private void BuildMedicalBriefing()
    {
        stage.UseChapterRover = true;
        Ui.SceneTitle(page, "CHAPTER 2  /  HIRAYA TOGETHER", "Emergency Supplies", 448);
        if (beat == 0)
        {
            Dialogue(Crew.Coordinator, "The service gate to Survey Crew has lost power. Field Aid has a spare cell for the receiver beyond the gate.",
                "Continue", () => NextBeat(Screen.MedicalBriefing), "Skip briefing", FinishMedicalBriefing);
        }
        else
        {
            Dialogue(Crew.Tala, "I’ll drop off the first crate at Field Aid, launch the power cell, then take the second crate through the gate.",
                "Start route", FinishMedicalBriefing);
        }
    }

    private void FinishMedicalBriefing()
    {
        PrepareMission(3, medicalBriefingResume);
    }

    private void StartCampaignEnding()
    {
        beat = 0;
        Enter(Screen.CampaignFinale);
    }

    private void BuildCampaignFinale()
    {
        stage.UseChapterRover = true;
        Ui.SceneTitle(page, "HIRAYA TOGETHER  /  CHAPTER COMPLETE", "The route home", 482);
        if (beat == 0)
            Dialogue(Crew.Coordinator, "Every crew is accounted for. Follow the beacon lights back to Hiraya.",
                "Continue", () => NextBeat(Screen.CampaignFinale));
        else
            Dialogue(Crew.Tala, "Copy that, Hiraya. We’re coming home.", "Credits", () =>
            {
                beat = 0;
                Enter(Screen.CampaignCredits);
            });
    }

    private void BuildCampaignCredits()
    {
        stage.Hide();
        Ui.Rule(page, 0, 0, 1280, 720, new Color("100d19"));
        Ui.Place(page, new HirayaClosingShot
        {
            ReducedMotion = settings.ReducedMotion, ClipContents = true, MouseFilter = MouseFilterEnum.Ignore,
            TextureFilter = TextureFilterEnum.Nearest
        }, 0, 29, 1280, 517);
        Ui.Text(page, "HIRAYA  /  LUNAR BASE", 42, 511, 310, 25, 14, Ui.Ivory);
        Ui.Rule(page, 0, 546, 1280, 1, new Color("564962"));

        var logo = new TextureRect
        {
            Texture = Art.Load("tala-pixel-logo"),
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
            MouseFilter = MouseFilterEnum.Ignore,
            AccessibilityName = "TALA: Beyond Home"
        };
        Ui.Place(page, logo, 43, 574, 255, 97);
        Ui.Rule(page, 326, 577, 1, 103, Ui.Line);

        var group = Ui.Text(page, "By Group 7", 347, 567, 641, 28, 19, Ui.Mint);
        group.HorizontalAlignment = HorizontalAlignment.Center;
        for (int i = 0; i < GroupSeven.Length; i++)
        {
            var name = Ui.Text(page, GroupSeven[i], 347 + 128 * i, 605, 126, 35, 21);
            name.HorizontalAlignment = HorizontalAlignment.Center;
        }
        var tools = Ui.Text(page, "C# (.NET 8)  ·  Godot Engine 4.6", 347, 656, 641, 24, 16, Ui.Lavender);
        tools.HorizontalAlignment = HorizontalAlignment.Center;

        var advance = Ui.Button(page, "Continue", 1053, 611, 184, 46, null, primary: true, fontSize: 18);
        advance.Pressed += () =>
        {
            if (settings.ReducedMotion)
            {
                Enter(Screen.MarsTeaser);
                return;
            }
            advance.Disabled = true;
            var cover = CinematicMatte(0);
            var transition = cover.CreateTween();
            transition.TweenProperty(cover, "modulate:a", 1f, .42);
            transition.TweenCallback(Callable.From(() => Enter(Screen.MarsTeaser)));
        };
        advance.GrabFocus();
        FadeInCinematic(.75);
    }

    private void BuildMarsTeaser()
    {
        Ui.Place(page, new MarsOutpostView { MouseFilter = MouseFilterEnum.Ignore }, 0, 0, 1280, 720);
        if (beat == 0)
        {
            Ui.SceneTitle(page, "MARS  /  OUTPOST SEVEN", "Emergency transmission", 499);
            var caption = Ui.Deck(page, 30, 569, 1220, 121, Ui.Orange);
            Ui.Text(caption, "MARS OUTPOST SEVEN  ·  RADIO", 23, 15, 920, 25, 15, Ui.Orange);
            Ui.Text(caption, "Hiraya… if anyone’s listening… this is Mars Outpost Seven. Our relay is down.",
                23, 46, 905, 56, 23, Ui.Ivory, true);
            Ui.Button(caption, "Continue", 977, 40, 220, 46, () => NextBeat(Screen.MarsTeaser), true).GrabFocus();
            FadeInCinematic(.52);
            return;
        }
        var title = Ui.Deck(page, 51, 199, 517, 252, Ui.Orange);
        Ui.Text(title, "TALA", 24, 21, 464, 34, 20, Ui.Orange);
        Ui.Text(title, "Signal from Mars", 24, 56, 464, 64, 43);
        Ui.Text(title, "A new story is coming.", 24, 129, 464, 38, 22, Ui.Lavender);
        Ui.Button(title, "Chapter Map", 24, 184, 217, 44, () => Enter(Screen.Map), true).GrabFocus();
        Ui.Button(title, "Main Menu", 255, 184, 217, 44, () => Enter(Screen.Title));
    }

    private ColorRect CinematicMatte(float opacity)
    {
        var matte = Ui.Place(page, new ColorRect
        {
            Color = new Color("0c0915"), Modulate = new Color(Colors.White, opacity),
            MouseFilter = MouseFilterEnum.Ignore
        }, 0, 0, 1280, 720);
        return matte;
    }

    private void FadeInCinematic(double duration)
    {
        if (settings.ReducedMotion) return;
        var matte = CinematicMatte(1);
        var fade = matte.CreateTween();
        fade.TweenProperty(matte, "modulate:a", 0f, duration);
        fade.TweenCallback(Callable.From(matte.QueueFree));
    }

    private static void ShowGroupCredits(Control parent, int x, int y, int width, string action, Action advance)
    {
        Ui.Text(parent, "TALA: Beyond Home", x, y, width, 59, 42);
        Ui.Text(parent, "By Group 7", x, y + 65, width, 31, 22, Ui.Mint);
        Ui.Rule(parent, x, y + 110, 60, 2, Ui.Mint);
        for (int i = 0; i < GroupSeven.Length; i++)
            Ui.Text(parent, GroupSeven[i], x, y + 135 + i * 37, width, 35, 27);
        Ui.Text(parent, "C# (.NET 8)  ·  Godot Engine 4.6", x, y + 339, width, 38, 19, Ui.Lavender);
        Ui.Button(parent, action, x, y + 411, 214, 47, advance, true).GrabFocus();
    }
}
