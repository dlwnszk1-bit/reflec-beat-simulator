using System;
using System.Collections.Generic;
using System.Linq;
using ReflecBeatSimulator.Core;
using UnityEngine;

namespace ReflecBeatSimulator.Gameplay
{
    /// <summary>Settings for the lightweight runtime chart generator.</summary>
    public sealed class AutoChartOptions
    {
        public string Title = "Imported Song";
        public string Artist = "Unknown Artist";
        public string Charter = "REFLEC M AUTO";
        public string AudioFile = "song.audio";
        public string Difficulty = "AUTO";
        public int Level = 5;
        public bool CreateRivalNotes = true;
        public float MinimumNoteGapSec = 0.12f;
        public float StartTrimSec = 0.35f;
    }

    /// <summary>
    /// Creates a playable first-pass chart from an imported AudioClip. It intentionally favors
    /// readable spacing over maximum density; the result can be edited later as rbchart JSON.
    /// </summary>
    public static class AutoChartGenerator
    {
        private const int WindowSamples = 1024;
        private const int HopSamples = 512;
        private const int HistoryFrames = 24;
        private const float MinBpm = 70f;
        private const float MaxBpm = 180f;
        private const int Ppq = Constants.Ppq;

        public static Chart Generate(AudioClip clip, AutoChartOptions options = null)
        {
            if (clip == null)
                throw new ArgumentNullException(nameof(clip));

            options ??= new AutoChartOptions();
            float[] energy = ReadEnergy(clip);
            List<float> onsets = FindOnsets(energy, clip.frequency);
            float bpm = EstimateBpm(energy, clip.frequency);
            Chart chart = new Chart
            {
                Meta = new ChartMeta
                {
                    Title = string.IsNullOrWhiteSpace(options.Title) ? clip.name : options.Title,
                    Artist = string.IsNullOrWhiteSpace(options.Artist) ? "Unknown Artist" : options.Artist,
                    Charter = options.Charter,
                    AudioFile = options.AudioFile,
                    Difficulty = options.Difficulty,
                    Level = Math.Max(1, options.Level)
                },
                Timing = new ChartTiming
                {
                    Ppq = Ppq,
                    AudioOffsetMs = 0,
                    BpmChanges = new List<BpmChange> { new BpmChange { Tick = 0, Bpm = bpm } }
                },
                Rival = options.CreateRivalNotes ? RivalConfig.Default : null
            };

            float lastTime = -100f;
            for (int i = 0; i < onsets.Count; i++)
            {
                float time = onsets[i];
                if (time < options.StartTrimSec || time - lastTime < options.MinimumNoteGapSec)
                    continue;

                int tick = Math.Max(0, (int)Math.Round(time * bpm / 60f * Ppq));
                float x = PlaceFor(i);
                bool gold = i % 8 == 7;
                chart.Notes.Add(new Note { Tick = tick, Type = NoteType.Tap, X = x, IsGold = gold });

                // A lighter opposing stream turns the generated song into a readable duel
                // without making every onset consume player and CPU HP at once.
                if (options.CreateRivalNotes && i % 3 == 2)
                {
                    chart.Notes.Add(new Note
                    {
                        Tick = tick + Ppq / 2,
                        Type = NoteType.Tap,
                        X = 1f - x,
                        IsRival = true,
                        IsGold = i % 9 == 8
                    });
                }

                lastTime = time;
            }

            return chart;
        }

        private static float[] ReadEnergy(AudioClip clip)
        {
            int frameCount = Math.Max(1, (clip.samples - WindowSamples) / HopSamples + 1);
            var energy = new float[frameCount];
            int channels = Math.Max(1, clip.channels);
            float[] buffer = new float[WindowSamples * channels];
            for (int frame = 0; frame < frameCount; frame++)
            {
                int offset = frame * HopSamples;
                if (!clip.GetData(buffer, offset))
                    break;

                double sum = 0.0;
                int count = 0;
                for (int sample = 0; sample < WindowSamples; sample++)
                {
                    for (int channel = 0; channel < channels; channel++)
                    {
                        float value = buffer[sample * channels + channel];
                        sum += value * value;
                        count++;
                    }
                }
                energy[frame] = Mathf.Sqrt((float)(sum / Math.Max(1, count)));
            }
            return energy;
        }

        private static List<float> FindOnsets(float[] energy, int sampleRate)
        {
            float frameSec = HopSamples / (float)Math.Max(1, sampleRate);
            var onsets = new List<float>();
            float last = -100f;
            for (int i = 1; i < energy.Length; i++)
            {
                int first = Math.Max(0, i - HistoryFrames);
                float average = 0f;
                for (int j = first; j < i; j++)
                    average += energy[j];
                average /= Math.Max(1, i - first);

                float flux = Mathf.Max(0f, energy[i] - energy[i - 1]);
                float threshold = Mathf.Max(0.018f, average * 0.48f);
                float time = i * frameSec;
                if (flux >= threshold && time - last >= 0.12f)
                {
                    onsets.Add(time);
                    last = time;
                }
            }
            return onsets;
        }

        private static float EstimateBpm(float[] energy, int sampleRate)
        {
            float frameRate = sampleRate / (float)HopSamples;
            float bestScore = float.MinValue;
            float bestBpm = 120f;
            for (float bpm = MinBpm; bpm <= MaxBpm; bpm += 1f)
            {
                int lag = Math.Max(1, Mathf.RoundToInt(frameRate * 60f / bpm));
                float score = 0f;
                for (int i = lag; i < energy.Length; i++)
                    score += energy[i] * energy[i - lag];
                if (score > bestScore)
                {
                    bestScore = score;
                    bestBpm = bpm;
                }
            }
            return bestBpm;
        }

        private static float PlaceFor(int index)
        {
            // Golden-ratio spacing avoids repetitive left-center-right patterns.
            double value = (index + 1) * 0.61803398875;
            return 0.12f + 0.76f * (float)(value - Math.Floor(value));
        }
    }
}
