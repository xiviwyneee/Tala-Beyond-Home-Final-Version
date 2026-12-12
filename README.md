# TALA: Beyond Home

By Group 7. Berganio, Calzado, Cortez, Pacon, Silveron.

Tala Reyes and Sinag launch from the Philippine coast to deliver a replacement communications module to Hiraya. The playable prologue leads into two chapters with six rover missions. **Restore the Signal** reopens communications and the crater crossing. **Hiraya Together** supplies the stranded crews and lights the route home. The lunar story ends at Level 6, followed by credits and a short teaser.

## Campaign at a glance

| Chapter | Mission | Goal |
| --- | --- | --- |
| Restore the Signal | 1. First Connection | Launch a battery into the relay tray at Outpost A. |
| Restore the Signal | 2. Across the Crater | Cross the damaged route and deliver the module that reopens the crossing. |
| Restore the Signal | 3. Higher Ground | Reach the terrace and deliver the last relay module. |
| Hiraya Together | 4. Emergency Supplies | Make two medical handoffs and power the gate between them. |
| Hiraya Together | 5. Over the Ridge | Drive the fragile crate across washouts and launch a capsule into the clinic target. |
| Hiraya Together | 6. The Last Delivery | Power both docks to turn on the beacon. |

See the [campaign guide](docs/CAMPAIGN.md) for route details, star requirements, and how to replay the ending.

## Play on Windows

If you have the packaged desktop build, open **TALA Beyond Home.exe** beside the Source folder. If you cloned this repository, follow [Open the Godot project](#open-the-godot-project) to run from source.

Music and Effects have separate volume sliders under **Settings**.

## Open the Godot project

Use Godot **4.6.3 .NET** and the **.NET 8 SDK**. The project supplies its Godot build packages through the `Dependencies` feed. Import `project.godot` into Godot Project Manager, open it and press **F5**. For PowerShell, run the following from this directory with the path to your installed Godot console executable.

```powershell
.\Launch.ps1 -Godot 'C:\path\to\Godot_v4.6.3-stable_mono_win64_console.exe'
```

You can also set the `GODOT_DOTNET` environment variable to that executable or add `godot-mono` to `PATH`.

## Source layout

| To find | Start here |
| --- | --- |
| The scene Godot opens at startup | [Scenes/Prologue.tscn](Scenes/Prologue.tscn), set in [project.godot](project.godot) |
| The C# coordinator attached to that scene | [Scripts/Application/Prologue.cs](Scripts/Application/Prologue.cs) |
| The rover mission and its controls | [Scripts/Campaign/Gameplay/ChapterMission.cs](Scripts/Campaign/Gameplay/ChapterMission.cs) |
| The files that store player profiles | [Scripts/Model/Saves/ProfileStore.cs](Scripts/Model/Saves/ProfileStore.cs) |

| Folder | What lives there |
| --- | --- |
| `Scenes/` | Godot scene files wired to the C# scripts |
| `Scripts/Application/` | Main scene coordinator, menus, settings, and shared screen flow |
| `Scripts/Flight/` | Launch, transfer, landing, and flight presentation |
| `Scripts/Story/` | Story scene drawing, characters, poses, and the outpost illustration |
| `Scripts/Campaign/` | Chapter flow, rover and delivery gameplay, mission UI, and views |
| `Scripts/Model/` | Physics, mission records, and save data in plain C# |
| `Scripts/Audio/` and `Scripts/Shared/` | Music, sound effects, and shared helpers for artwork and controls |
| `Scripts/Verification/` and `Tests/` | In-game verification and model checks |
| `Assets/`, `Dependencies/`, and `Tools/` | Game artwork, offline build packages, and art tools |

## Build and check

From the repository root, use the same commands as the VS Code build and **Check game models** tasks:

```sh
dotnet build TalaRoverEdition.sln
dotnet run --project Tests/Checks.csproj
```

## Controls

Controls appear just before the Earth launch, Level 1, and Level 4. Each full-screen guide covers the inputs for that section. Open **Menu → Controls** during play to revisit the relevant guide.

### Prologue flight

| Input | Action |
| --- | --- |
| **Space**, **W**, **↑** or hold the **Thrust** button | Apply upward thrust. Release to cut thrust. |
| **R** or **Menu → Retry checkpoint** | Restart the current flight checkpoint. |
| **Esc** or **Menu** | Pause or resume flight. |
| **H** or **Menu → Physics overlay** | Show or hide the force and motion overlay. |
| **Tab**, arrow keys, **Enter** or mouse | Navigate menus and advance the story. |

Hold thrust until the Earth release prompt at **200 m**. Release to coast and watch the rocket keep rising as gravity slows it. The automatic cinematic continues the ascent before following the Earth-to-Moon flight and the approach to Hiraya from the captain’s seat. Sinag aligns the rocket horizontally while you manage the playable descent. The safe touchdown limit is **5 m/s down**.

Settings and progress use the existing Godot user directory. Continue loads the latest prologue checkpoint. After completing the prologue, open **Chapter Map** from its completion screen. Existing Chapter 1 records carry forward into the six-mission campaign.

### Rover missions

After the prologue, open **Chapter Map** and start **First Connection**. Hold **D** or the on-screen **Drive** button to load cargo and accelerate. Hold **S** or **Space** to brake. Hold **A** to brake and reverse from a stop. Press **E** in a marked bay to deploy the launcher or hand over a medical crate. In Level 4, the first handoff sets up a shot that powers the gate to Survey Crew. In Level 5, the garage handoff sets up the medical capsule shot. Pull the cargo back and down, then release to launch. **V** toggles the lane overview. You can also use **← / →** to aim, **↑ / ↓** to adjust speed and tap **Space** to launch with stabilizers deployed. Each mission ends with an earned star rating, measured driving data and the successful flight trace.

Each survey chip unlocks a physics hint for the current level. Press **Q** or select **Hints** to read it again at any time during the mission. The three chips also count toward the survey star.

The dotted guide shows the opening of the arc. Follow the recorded trail after each shot to judge your next adjustment. After a miss, the launcher automatically readies the next capsule. Choose **Retry delivery** to restock at the bay after the final capsule is spent.

## Documentation

- [Chapter 1 controls, physics and verified routes](docs/CHAPTER_ONE.md)
- [Six-level campaign and controls](docs/CAMPAIGN.md)
- [In-engine screenshots at 1280×720 and 960×540](docs/SCREENSHOTS.md)
- [Verification and known limitations](docs/VERIFICATION.md)
- [Flight physics](docs/PHYSICS.md)
- [Art direction](docs/ART_DIRECTION.md)
- [Migration inventory](docs/MIGRATION.md)
- [Asset and license credits](docs/CREDITS.md)
