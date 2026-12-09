using Godot;

namespace TalaRover;

internal partial class MissionAudio
{
    internal enum Score { Hiraya, Flight, Rover }

    private readonly AudioStreamPlayer[] musicDecks =
    [
        new() { Name = "MusicA", VolumeDb = -100 },
        new() { Name = "MusicB", VolumeDb = -100 }
    ];
    private readonly float[] musicMix = new float[2];
    private readonly Dictionary<Score, AudioStreamWav> musicTracks = new();
    private Score? currentScore;
    private int activeDeck = 1;
    private float musicLevel, musicDuck;

    internal void SetMusic(Score score)
    {
        if (!audible || currentScore == score) return;
        if (!musicTracks.TryGetValue(score, out var stream))
            musicTracks[score] = stream = Compose(score);

        currentScore = score;
        activeDeck = 1 - activeDeck;
        var deck = musicDecks[activeDeck];
        deck.Stop();
        deck.Stream = stream;
        deck.VolumeDb = -100;
        musicMix[activeDeck] = 0;
        deck.Play();
    }

    public override void _Process(double delta) => UpdateMusic((float)delta);

    private void UpdateMusic(float delta)
    {
        musicDuck = Mathf.MoveToward(musicDuck, storyEffects.Playing ? -6 : 0, delta * 18);
        for (int i = 0; i < musicDecks.Length; i++)
        {
            var deck = musicDecks[i];
            if (!deck.Playing) continue;
            musicMix[i] = Mathf.MoveToward(musicMix[i], i == activeDeck ? 1 : 0, delta / .7f);
            float gain = musicMix[i] * musicLevel;
            deck.VolumeDb = gain <= 0 ? -100 : Decibels(gain) - 4 + musicDuck;
            if (i != activeDeck && musicMix[i] == 0) deck.Stop();
        }
    }

    private static AudioStreamWav Compose(Score score)
    {
        // D minor throughout. The same answering phrase follows Tala from Hiraya to the flight and the rover.
        (string Title, double Beat, int[][] Chords) arrangement = score switch
        {
            Score.Flight => ("Earth to Hiraya", .81,
                [[38, 57, 60, 65], [34, 53, 60, 62], [41, 57, 60, 64], [36, 55, 62, 64]]),
            Score.Rover => ("Across the regolith", .70,
                [[38, 53, 57, 64], [41, 57, 60, 64], [34, 57, 60, 62], [36, 55, 62, 67]]),
            _ => ("Lights of Hiraya", .90,
                [[38, 53, 57, 64], [34, 53, 57, 60], [43, 58, 62, 69], [36, 55, 62, 64]])
        };
        var (title, beat, chords) = arrangement;
        const int beatsPerChord = 8;
        float[] mix = new float[(int)Math.Round(chords.Length * beatsPerChord * beat * SampleRate)];
        for (int bar = 0; bar < chords.Length; bar++)
        {
            int[] chord = chords[bar];
            double start = bar * beatsPerChord;
            AddNote(chord[0], start, 8.8, .105, pad: true);
            for (int note = 1; note < chord.Length; note++)
                AddNote(chord[note], start + (note - 1) * .18, 8.55, .050, pad: true);

            AddNote(chord[2] + 12, start + .55, 2.5, .123, pad: false);
            AddNote(chord[3] + 12, start + 2.06, 2.1, .090, pad: false);
            AddNote(chord[bar % 2 + 1] + 12, start + 4.7, 2.5, .093, pad: false);
            if (score == Score.Flight)
                AddNote(chord[1] + 12, start + 3, 3.7, .047, pad: true);
            if (score == Score.Rover)
            {
                AddNote(chord[0] + 12, start + 2.7, 1.2, .055, pad: false);
                AddNote(chord[1], start + 6.45, 1.4, .052, pad: false);
            }
        }

        int index = 0;
        var stream = Sound(mix.Length, true, (_, _) => mix[index++]);
        stream.ResourceName = title;
        return stream;

        void AddNote(int midi, double start, double length, double volume, bool pad)
        {
            double frequency = 440 * Math.Pow(2, (midi - 69) / 12.0);
            int offset = (int)Math.Round(start * beat * SampleRate);
            int duration = (int)Math.Round(length * beat * SampleRate);
            for (int sample = 0; sample < duration; sample++)
            {
                double t = (double)sample / SampleRate;
                double remaining = (double)(duration - sample) / SampleRate;
                double envelope = pad
                    ? Math.Min(t / 1.25, 1) * Math.Min(remaining / 1.45, 1) * (.93 + .07 * Tone(t * .31))
                    : Math.Min(t / .035, 1) * Math.Exp(-2.65 * t) * Math.Min(remaining / .18, 1);
                double phase = frequency * t;
                double tone = pad
                    ? .72 * Tone(phase) + .18 * Tone(phase + t * .46) + .10 * Tone(phase * 2)
                    : .74 * Tone(phase) + .18 * Tone(phase * 2) + .08 * Tone(phase * 3.014);
                mix[(offset + sample) % mix.Length] += (float)(volume * envelope * tone);
            }
        }
    }
}
