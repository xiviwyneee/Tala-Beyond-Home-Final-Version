using Godot;

namespace TalaRover;

internal partial class MissionAudio : Node
{
    internal enum TitleCue { Arrival, Navigate, Confirm }
    internal enum StoryCue { Distress, Departure, Restored, Mars }
    internal enum FlightCue { Controls, Ignition, Cutoff, Touchdown, FailedApproach }
    internal enum RoverCue { Load, Survey, Stabilizers, Launch, Miss, Receipt, Reload, Impact }

    private readonly AudioStreamPlayer cue = new();
    private readonly AudioStreamPlayer motor = new() { Name = "Motor" };
    private readonly AudioStreamPlayer gameplayEffects = new() { Name = "GameplayEffects" };
    private readonly AudioStreamPlayer titleEffects = new() { Name = "TitleEffects" };
    private readonly AudioStreamPlayer storyEffects = new() { Name = "StoryEffects" };
    private bool audible;
    private readonly AudioStreamWav click = Sound(13230, false, (t, envelope) =>
        .15 * envelope * (Math.Sin(t * 530 * Math.Tau) + .40 * Math.Sin(t * 795 * Math.Tau)));
    private readonly AudioStreamWav rumble = Sound(22050, true, (t, _) =>
        .17 * (Tone(52 * t) + .35 * Tone(74 * t) + .30 * Tone(104 * t) +
            .15 * Tone(157 * t) + .08 * Tone(211 * t)) * (.86 + .14 * Math.Cos(t * 3 * Math.Tau)));
    private readonly AudioStreamWav lunarTone = Sound(22050, true, (t, _) =>
        .12 * (Tone(84 * t + .10 * Tone(5 * t)) + .31 * Tone(168 * t) + .17 * Tone(252 * t)));
    private readonly AudioStreamWav roverTone = Sound(22050, true, (t, _) =>
        (.10 * Tone(92 * t + .18 * Tone(11 * t)) + .05 * Tone(138 * t) + .032 * Tone(230 * t)) *
            (.84 + .16 * Tone(8 * t)));

    private readonly AudioStreamWav[] flightCues =
    [
        NamedCue("Controls ready", 8300, (t, _) =>
            .15 * Chime(t, 440) + .14 * Chime(t - .105, 587.33)),
        NamedCue("Thruster ignition", 11300, (t, e) =>
            .29 * e * (Tone(75 * t + 84 * t * t) + .33 * Tone(160 * t + 140 * t * t)) + .10 * Chime(t, 420)),
        NamedCue("Thruster cutoff", 6500, (t, e) =>
            .19 * e * (Tone(154 * t - 160 * t * t) + .40 * Tone(220 * t - 250 * t * t))),
        NamedCue("Lunar touchdown", 17900, (t, _) =>
            Impact(t, 83, .26) + .15 * Chime(t - .14, 392) + .17 * Chime(t - .29, 587.33)),
        NamedCue("Approach warning", 17700, (t, _) =>
            Impact(t, 68, .28) + .16 * Chime(t - .15, 349.23) + .18 * Chime(t - .36, 261.63))
    ];

    private readonly AudioStreamWav[] roverCues =
    [
        NamedCue("Cargo secured", 8400, (t, _) =>
            Impact(t, 131, .25) + Impact(t - .105, 223, .20) + .13 * Chime(t - .12, 532)),
        NamedCue("Survey chip collected", 10000, (t, _) =>
            .16 * Chime(t, 659.25) + .16 * Chime(t - .067, 880)),
        NamedCue("Stabilizers deployed", 12500, (t, e) =>
            .13 * e * Tone(126 * t - 79 * t * t + .11 * Tone(42 * t)) + Impact(t - .22, 121, .25)),
        NamedCue("Capsule launch", 7900, (t, e) =>
            .31 * e * Tone(225 * t - 230 * t * t) + Impact(t, 152, .26)),
        NamedCue("Capsule missed", 10500, (t, _) =>
            Impact(t, 106, .24) + .12 * Chime(t - .11, 311.13) + .10 * Chime(t - .21, 233.08)),
        NamedCue("Delivery received", 18700, (t, _) =>
            Impact(t, 125, .18) + .18 * Chime(t - .07, 440) + .17 * Chime(t - .185, 587.33) +
            .16 * Chime(t - .31, 739.99)),
        NamedCue("Capsule reloaded", 5000, (t, _) =>
            Impact(t, 275, .20) + Impact(t - .085, 434, .16)),
        NamedCue("Rover impact", 13200, (t, _) =>
            Impact(t, 74, .35) + Impact(t - .099, 128, .21) + .12 * Chime(t - .22, 246.94))
    ];

    private readonly AudioStreamWav[] titleCues =
    [
        NamedCue("Title arrival", 11900, (t, e) =>
            e * (.20 * Chime(t, 392) + .18 * Chime(t - .14, 587.33))),
        NamedCue("Title navigation", 1764, (t, e) =>
            .11 * e * Math.Sin(Math.Tau * (470 * t - 750 * t * t))),
        NamedCue("Title confirmation", 6290, (t, e) =>
            e * (.20 * Chime(t, 523.25) + .16 * Chime(t - .052, 659.25)))
    ];

    private readonly AudioStreamWav[] storyCues =
    [
        RadioSignal("Hiraya distress signal", broken: false),
        NamedCue("Leaving Earth", 66150, (t, e) =>
            e * (.23 * Tone(163 * t + 17 * t * t + .09 * Tone(3.5 * t)) +
                .10 * Tone(244 * t + 25.5 * t * t) + .045 * Tone(326 * t + 34 * t * t)) +
            .12 * Chime(t - 1.48, 622.25) + .09 * Chime(t - 1.74, 698.46)),
        NamedCue("Signal restored", 44100, (t, e) =>
            .25 * Chime(t - .03, 392) + .24 * Chime(t - .20, 523.25) +
            .19 * Chime(t - .39, 659.25) + .075 * e * Tone(196 * t)),
        RadioSignal("Broken Mars transmission", broken: true)
    ];

    public override void _Ready()
    {
        foreach (AudioStreamPlayer player in musicDecks) AddChild(player);
        AddChild(cue);
        AddChild(motor);
        AddChild(gameplayEffects);
        AddChild(titleEffects);
        AddChild(storyEffects);
        audible = DisplayServer.GetName() != "headless";
        cue.Stream = click;
        SetProcess(audible);
    }

    internal void SetVolumes(float musicVolume, float effects)
    {
        float effectsDb = Decibels(effects);
        musicLevel = musicVolume;
        UpdateMusic(0);
        cue.VolumeDb = effectsDb - 9;
        motor.VolumeDb = effectsDb - 6;
        gameplayEffects.VolumeDb = effectsDb - 3;
        titleEffects.VolumeDb = effectsDb - 4;
        storyEffects.VolumeDb = effectsDb - 4;
        effectsEnabled = effects > 0;
        if (effects == 0)
        {
            titleEffects.Stop();
            storyEffects.Stop();
            gameplayEffects.Stop();
            cue.Stop();
            StopMotor();
        }
    }

    internal void PlayTitleCue(TitleCue sound)
    {
        if (!audible || !effectsEnabled) return;
        titleEffects.Stream = titleCues[(int)sound];
        titleEffects.Play();
    }

    internal void PlayCue()
    {
        if (!audible || !effectsEnabled) return;
        cue.Stream = click;
        cue.Play();
    }

    internal void PlayStoryCue(StoryCue? sound)
    {
        if (!audible) return;
        storyEffects.Stop();
        if (sound is not { } cue || !effectsEnabled) return;
        storyEffects.Stream = storyCues[(int)cue];
        storyEffects.Play();
    }

    internal void Play(FlightCue sound) => PlayEffect(flightCues[(int)sound]);
    internal void Play(RoverCue sound) => PlayEffect(roverCues[(int)sound]);

    private void PlayEffect(AudioStreamWav sound)
    {
        if (!audible || !effectsEnabled) return;
        gameplayEffects.Stream = sound;
        gameplayEffects.Play();
    }

    internal void FlightEngine(bool active, bool moon) =>
        SetMotor(!active ? null : moon ? lunarTone : rumble, 1);

    internal void RoverEngine(bool active, double speed) =>
        SetMotor(active ? roverTone : null, Mathf.Clamp(.72f + (float)Math.Abs(speed) * .051f, .72f, 1.23f));

    internal void StopMotor() => SetMotor(null, 1);

    private bool effectsEnabled;

    private void SetMotor(AudioStreamWav? stream, float pitch)
    {
        if (!audible) return;
        if (stream == null || !effectsEnabled)
        {
            if (motor.Playing) motor.Stop();
            return;
        }
        motor.PitchScale = pitch;
        if (motor.Playing && motor.Stream == stream) return;
        motor.Stream = stream;
        motor.Play();
    }

    private static float Decibels(float linear) => linear == 0 ? -80 : Mathf.LinearToDb(linear);

    private static double Impact(double time, double pitch, double volume)
    {
        if (time < 0) return 0;
        double shape = Math.Min(time / .005, 1) * Math.Exp(-35 * time);
        return volume * shape * (Tone(pitch * time - 100 * time * time) + .39 * Tone(pitch * 3.17 * time));
    }

    private static AudioStreamWav NamedCue(string name, int samples, Func<double, double, double> sample)
    {
        var stream = Sound(samples, false, sample);
        stream.ResourceName = name;
        return stream;
    }

    private static double Chime(double time, double pitch)
    {
        if (time < 0) return 0;
        double decay = Math.Min(time / .008, 1) * Math.Exp(-9 * time);
        double phase = Math.Tau * pitch * time;
        return decay * (Math.Sin(phase) + .24 * Math.Sin(phase * 2));
    }

    private static AudioStreamWav RadioSignal(string name, bool broken)
    {
        int samples = broken ? 61740 : 50715;
        double frequency = broken ? 217 : 311.13;
        uint seed = broken ? 91u : 19u;
        double previous = 0;
        double filtered = 0;
        return NamedCue(name, samples, (t, envelope) =>
        {
            seed = unchecked(1664525u * seed + 1013904223u);
            double noise = (seed >> 8) / 8388608.0 - 1;
            filtered += .18 * (noise - previous - filtered);
            previous = noise;
            double bursts = broken
                ? Window(t, .04, .23) + Window(t, .43, .57) + Window(t, 1.04, 1.38) + Window(t, 1.72, 1.82)
                : Window(t, .04, .33) + Window(t, .72, .94) + Window(t, 1.13, 1.46);
            double carrier = Tone(frequency * t + .12 * Tone(7 * t));
            double undertone = Tone(147 * t) + .44 * Tone((broken ? 207.65 : 220) * t);
            return envelope * (.10 * undertone + .18 * bursts * (carrier + .42 * Tone(frequency * 2 * t))) +
                .45 * bursts * filtered + .13 * Window(t, 1.85, broken ? 2.65 : 2.14) * filtered;
        });
    }

    private static double Tone(double cycles) => Math.Sin(Math.Tau * cycles);

    private static double Window(double time, double start, double end) =>
        Math.Clamp((time - start) / .024, 0, 1) * Math.Clamp((end - time) / .063, 0, 1);

    private const int SampleRate = 22050;

    private static AudioStreamWav Sound(int samples, bool loop, Func<double, double, double> sample)
    {
        byte[] data = new byte[samples * 2];
        for (int i = 0; i < samples; i++)
        {
            var value = (short)(short.MaxValue * Math.Clamp(sample((double)i / SampleRate, Math.Sin(Math.PI * i / samples)), -1, 1));
            data[2 * i] = (byte)value;
            data[2 * i + 1] = (byte)(value >> 8);
        }
        return new AudioStreamWav
        {
            Data = data, MixRate = SampleRate, Format = AudioStreamWav.FormatEnum.Format16Bits,
            LoopMode = loop ? AudioStreamWav.LoopModeEnum.Forward : AudioStreamWav.LoopModeEnum.Disabled, LoopEnd = samples
        };
    }
}
