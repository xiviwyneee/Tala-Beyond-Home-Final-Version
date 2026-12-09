using Godot;

namespace TalaRover;

public partial class Prologue
{
    private static readonly Rect2[] LandmarkCrops =
    [
        new(85, 60, 580, 270), new(410, 510, 620, 289), new(944, 430, 615, 286),
        new(1240, 387, 432, 201), new(941, 99, 670, 312), new(401, 62, 515, 240)
    ];

    private void BuildCampaignMap()
    {
        stage.Hide();
        Ui.Rule(page, 0, 0, 1280, 720, new Color("14101e"));
        Ui.Text(page, "HIRAYA  /  CAMPAIGN", 31, 22, 385, 22, 14, Ui.Lavender);
        Ui.Text(page, "Chapter Map", 30, 42, 392, 53, 39);
        DrawChapterProgress(0, 673, "Restore the Signal", Ui.Mint);
        DrawChapterProgress(1, 970, "Hiraya Together", Ui.Orange);
        Ui.Rule(page, 30, 105, 1220, 1, Ui.Line);

        var terrain = Art.Load("hiraya-terrain");
        var map = Ui.Place(page, new CampaignRouteView
        {
            Terrain = terrain, TextureFilter = TextureFilterEnum.Nearest,
            MouseFilter = MouseFilterEnum.Ignore
        }, 30, 127, 842, 474);
        const int LocatorWidth = 132;
        var locator = Ui.Panel(map, 0, 0, LocatorWidth, 22);
        var locatorText = Ui.Text(locator, "", 0, 0, LocatorWidth, 22, 14);
        locatorText.HorizontalAlignment = HorizontalAlignment.Center;
        var detail = Ui.Deck(page, 895, 127, 355, 474, Ui.Mint);
        int activeLevel = chapter.Active is { } checkpoint ? RelayMission.Find(checkpoint.MissionId) : -1;
        int selected = chapter.Unlocked(activeLevel) ? activeLevel :
            Enumerable.Range(0, RelayMission.All.Length).FirstOrDefault(level =>
                chapter.Unlocked(level) && chapter.Record(level) == null, -1);
        if (selected < 0) selected = RelayMission.All.Length - 1;

        var progress = Ui.Text(detail, "", 22, 17, 311, 26, 14, Ui.Lavender);
        var title = Ui.Text(detail, "", 21, 44, 313, 38, 27);
        var location = Ui.Text(detail, "", 22, 84, 311, 25, 17, Ui.Lavender);
        var image = new AtlasTexture { Atlas = terrain, FilterClip = true };
        Ui.Place(detail, new TextureRect
        {
            Texture = image, ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.Scale, TextureFilter = TextureFilterEnum.Nearest,
            MouseFilter = MouseFilterEnum.Ignore
        }, 22, 128, 311, 145);
        Ui.Rule(detail, 22, 294, 311, 1, Ui.Line);
        var status = Ui.Text(detail, "", 22, 308, 311, 26, 14, Ui.Mint);
        var stars = Ui.Place(detail, new MissionStarsView { MouseFilter = MouseFilterEnum.Ignore },
            21, 343, 85, 26);
        var summary = Ui.Text(detail, "", 22, 343, 311, 27, 16, Ui.Lavender);
        var action = Ui.Button(detail, "", 22, 399, 311, 50,
            () => SelectMapMission(selected, selected == activeLevel), primary: true);

        var stops = new Button[RelayMission.All.Length];
        var stopNames = new Label[stops.Length];
        var markers = new Button[stops.Length];
        var markerNumbers = new Label[stops.Length];
        for (int i = 0; i < stops.Length; i++)
        {
            int level = i;
            var mission = RelayMission.All[i];
            var site = map.MapPoint(CampaignRouteView.Stops[i]);
            var marker = Ui.Button(map, "", site.X - 13, site.Y - 13, 26, 26, () => Choose(level));
            marker.Name = $"MapStop{i + 1}";
            marker.FocusMode = FocusModeEnum.None;
            marker.TooltipText = $"Level {i + 1} · {mission.Outpost}";
            markers[i] = marker;
            var number = Ui.Text(marker, $"{i + 1}", 0, 0, 26, 26, 15);
            number.HorizontalAlignment = HorizontalAlignment.Center;
            markerNumbers[i] = number;

            var stop = Ui.Button(page, $"{i + 1}", 30 + 141 * i, 611, 135, 46, () => Choose(level), fontSize: 16);
            stop.Name = $"Mission{i + 1}";
            stop.Alignment = HorizontalAlignment.Left;
            stop.TooltipText = mission.Title + (chapter.Unlocked(i) ? "" : " · Locked");
            stop.FocusEntered += () => Select(level);
            stops[i] = stop;
            stopNames[i] = Ui.Text(stop, mission.Outpost, 30, 0, 100, 46, 14);
        }
        for (int i = 0; i < stops.Length; i++)
        {
            var stop = stops[i];
            var next = i < stops.Length - 1 ? stops[i + 1] : action;
            stop.FocusNext = stop.GetPathTo(next);
            stop.FocusNeighborRight = stop.FocusNext;
            if (i > 0) stop.FocusNeighborLeft = stop.GetPathTo(stops[i - 1]);
        }

        Ui.Button(page, "Back to prologue", 30, 674, 197, 34, () => Enter(Screen.Complete), fontSize: 15);
        Ui.Button(page, "Replay briefing", 240, 674, 180, 34, () => OpeningBriefing(true), fontSize: 15);
        if (chapter.Finished)
            Ui.Button(page, "Replay ending", 1053, 674, 197, 34, StartCampaignEnding, fontSize: 15);
        Select(selected);
        action.GrabFocus();

        void Choose(int level)
        {
            Select(level);
            if (action.Disabled) stops[level].GrabFocus();
            else action.GrabFocus();
        }

        void Select(int level)
        {
            selected = level;
            var mission = RelayMission.All[level];
            var result = chapter.Record(level);
            bool open = chapter.Unlocked(level);
            bool resume = level == activeLevel;
            Color chapterColor = level < 3 ? Ui.Mint : Ui.Orange;
            var site = map.MapPoint(CampaignRouteView.Stops[level]);
            locator.Position = level == 3
                ? site + new Vector2(-LocatorWidth - 19, -11)
                : site + new Vector2(-LocatorWidth * .5f, level is 0 or 2 ? -42 : 18);
            locator.AddThemeStyleboxOverride("panel", Ui.Box(new("20182e"), open ? chapterColor : Ui.Line));
            locatorText.Text = mission.Outpost;
            progress.Text = $"CHAPTER {level / 3 + 1}   /   LEVEL {level + 1:00}";
            title.Text = mission.Title;
            location.Text = mission.Outpost;
            image.Region = LandmarkCrops[level];
            status.Text = resume ? "CHECKPOINT SAVED" : result != null ? "MISSION COMPLETE" :
                open ? "READY TO START" : "LOCKED";
            status.AddThemeColorOverride("font_color", result != null && !resume ? MissionStarsView.Gold :
                open ? chapterColor : Ui.Lavender);
            stars.Earned = result?.StarRating ?? 0;
            stars.Visible = result != null;
            stars.QueueRedraw();
            summary.Text = result != null ? $"Best {result.StarRating}/3" :
                open ? (resume ? "Continue from your saved position." : "Complete the mission to earn stars.") :
                $"Complete Level {level} to unlock.";
            summary.Position = new(result != null ? 117 : 22, 343);
            summary.Size = new(result != null ? 216 : 311, 27);
            action.Text = !open ? "Locked" : resume ? "Resume" : result != null ? "Replay" : "Start mission";
            action.Disabled = !open;
            action.FocusNeighborLeft = action.GetPathTo(stops[level]);

            for (int i = 0; i < stops.Length; i++)
            {
                bool current = i == selected;
                Color accent = !chapter.Unlocked(i) ? new Color("a494b5") :
                    current ? chapterColor : chapter.Record(i) != null ? MissionStarsView.Gold :
                    i < 3 ? Ui.Mint : Ui.Orange;
                var normal = Ui.Box(current ? new("332a40") : new("211b2c"), current ? accent : Ui.Line, current ? 2 : 1);
                normal.ContentMarginLeft = 11;
                var hover = Ui.Box(new("3c3147"), accent, 2);
                hover.ContentMarginLeft = 11;
                var stop = stops[i];
                stop.AddThemeStyleboxOverride("normal", normal);
                stop.AddThemeStyleboxOverride("hover", hover);
                stop.AddThemeStyleboxOverride("pressed", hover);
                stop.AddThemeStyleboxOverride("focus", Ui.Box(Colors.Transparent, Ui.Ivory, 2));
                stop.AddThemeColorOverride("font_color", accent);
                stop.AddThemeColorOverride("font_hover_color", accent);
                stop.AddThemeColorOverride("font_pressed_color", accent);
                stop.AddThemeColorOverride("font_focus_color", accent);
                stopNames[i].AddThemeColorOverride("font_color", current ? Ui.Ivory : Ui.Lavender);

                var marker = markers[i];
                marker.AddThemeStyleboxOverride("normal", Ui.Box(current ? accent : Ui.Ink, accent, current ? 2 : 1, 13));
                marker.AddThemeStyleboxOverride("hover", Ui.Box(current ? accent : new("40304d"), Ui.Ivory, 2, 13));
                marker.AddThemeStyleboxOverride("pressed", Ui.Box(current ? accent : new("51405c"), Ui.Ivory, 2, 13));
                markerNumbers[i].AddThemeColorOverride("font_color", current ? Ui.Ink : accent);
            }
        }
    }

    private void DrawChapterProgress(int group, int x, string title, Color accent)
    {
        int completed = Enumerable.Range(group * 3, 3).Count(i => chapter.Record(i) != null);
        Ui.Text(page, $"CHAPTER {group + 1}", x, 21, 190, 20, 13, accent);
        Ui.Text(page, title, x, 43, 234, 32, 22);
        var count = Ui.Text(page, $"{completed}/3", x + 233, 44, 46, 29, 17, Ui.Lavender);
        count.HorizontalAlignment = HorizontalAlignment.Right;
        for (int i = 0; i < 3; i++)
            Ui.Rule(page, x + i * 94, 83, 91, 3, i < completed ? accent : Ui.Line);
    }
}
