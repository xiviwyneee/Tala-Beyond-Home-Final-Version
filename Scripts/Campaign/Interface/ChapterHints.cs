using Godot;

namespace TalaRover;

public partial class Prologue
{
    private static readonly (string Topic, string Advice)[][] MissionHints =
    [
        [
            ("Braking distance", "Start braking before the bay. The faster the rover is moving, the more ground it needs to come to a stop."),
            ("Launch angle", "A steeper throw gives the battery more upward speed. Use that to clear the rock piles in front of the receiver."),
            ("Range", "Change one thing at a time. If the battery clears the rocks but falls short, keep the angle and try a little more launch speed.")
        ],
        [
            ("Momentum across the crater", "Build speed on solid ground before the gap. Once the wheels leave the surface, the rover carries its forward momentum."),
            ("Landing pitch", "Use the arrow keys in the air to line the wheels up with the far slope. Brake after the wheels touch down."),
            ("Over and under", "Watch both obstacles. The capsule has to rise above the rubble, then descend beneath the beam before reaching the tray.")
        ],
        [
            ("Gravity on the climb", "Build momentum before the uphill section. Gravity pulls the rover back along the slope, so it is harder to accelerate partway up."),
            ("Crest control", "Ease off near the top. The same speed that helps on the climb can carry the rover past the parking bay once the ground flattens."),
            ("Moving receiver", "Watch the tray make a full pass. Aim for where it will be when the capsule comes down.")
        ],
        [
            ("Grip on loose dust", "Loose ground gives the tires less grip. Approach the narrow handoff bays more slowly so both wheels come to rest inside."),
            ("Clearing the service gate", "Watch where a missed cell strikes. If it hits the face of the gate, increase the upward part of the launch to clear the top."),
            ("Payload and momentum", "The rover carries less mass after a handoff. Ease back into the throttle and judge your braking again on the way to Survey Crew.")
        ],
        [
            ("Torque in the washouts", "Slow down before the washouts. If the rover leaves the ground, tap an arrow key to rotate it so the wheels meet the slope together."),
            ("Basalt and canopy", "The capsule needs enough height to clear the basalt early, then it needs to be descending before it reaches the clinic canopy."),
            ("Reading a miss", "If the capsule clears the basalt but clips the canopy, lower the arc slightly and check the first obstacle again.")
        ],
        [
            ("Approaching the final bay", "Brake early on the approach. A settled rover gives the launcher a consistent starting point for both shots."),
            ("Timing the lower dock", "Try to have the cell arrive while the lower dock is within reach. Watch how the lift moves and allow for the cell’s time in flight."),
            ("Adjusting for the upper dock", "The second dock is higher and narrower. Recheck the drop-in point and make small aim changes from the first shot.")
        ]
    ];

    private void OpenMissionHints()
    {
        if (modal != null) return;
        ClearChapterInput();
        audio?.StopMotor();
        audio?.PlayCue();

        var hints = MissionHints[missionIndex];
        int unlocked = missionRun.PickupCount;
        var panel = OpenModal(760, 438);
        Ui.Text(panel, "Mission hints", 26, 13, 450, 45, 29);
        var count = Ui.Text(panel, $"{unlocked}/{hints.Length} UNLOCKED", 510, 18, 222, 34, 15, Ui.Mint);
        count.HorizontalAlignment = HorizontalAlignment.Right;
        Ui.Text(panel, RelayMission.All[missionIndex].Title, 26, 59, 706, 28, 16, Ui.Lavender);

        for (int i = 0; i < hints.Length; i++)
        {
            int y = 96 + i * 95;
            bool ready = i < unlocked;
            Ui.Rule(panel, 26, y, 708, 1, Ui.Line);
            Ui.Text(panel, $"{i + 1}", 26, y + 8, 28, 26, 17, ready ? Ui.Mint : Ui.Lavender);
            Ui.Text(panel, ready ? hints[i].Topic : "Locked hint", 61, y + 7, 671, 26, 19, ready ? Ui.Ivory : Ui.Lavender);
            string advice = ready ? hints[i].Advice : $"Collect {i + 1} survey {(i == 0 ? "chip" : "chips")} on this route to unlock.";
            Ui.Text(panel, advice, 61, y + 32, 671, 54, 17, Ui.Lavender, true);
        }
        Ui.Button(panel, "Back to mission", 528, 385, 206, 39, ResumeMission, true, 17).GrabFocus();
    }
}
