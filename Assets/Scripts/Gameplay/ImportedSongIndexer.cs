using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using ReflecBeatSimulator.Core;
using UnityEngine;

namespace ReflecBeatSimulator.Gameplay
{
    /// <summary>Turns user-provided audio files into persistent chart entries.</summary>
    public static class ImportedSongIndexer
    {
        private static readonly string[] AudioExtensions = { ".wav", ".mp3", ".ogg" };

        public static string ImportRoot => Path.Combine(Application.persistentDataPath, "imports");

        /// <summary>Creates the import folder and indexes new audio files. Existing charts are never overwritten.</summary>
        public static async Task<int> IndexAsync(CancellationToken cancellationToken = default)
        {
            Directory.CreateDirectory(ImportRoot);
            string[] files = Directory.GetFiles(ImportRoot);
            int created = 0;
            foreach (string sourcePath in files)
            {
                cancellationToken.ThrowIfCancellationRequested();
                if (!IsAudioFile(sourcePath))
                    continue;

                string title = Path.GetFileNameWithoutExtension(sourcePath);
                string folderName = MakeSafeFolderName(title);
                string songDirectory = Path.Combine(ChartRepository.ChartsRoot, folderName);
                if (HasChart(songDirectory))
                    continue;

                AudioClip clip = null;
                try
                {
                    clip = await AudioLoader.LoadAsync(sourcePath, cancellationToken);
                    cancellationToken.ThrowIfCancellationRequested();
                    if (clip == null || clip.length < 0.5f)
                        continue;

                    Directory.CreateDirectory(songDirectory);
                    string audioName = Path.GetFileName(sourcePath);
                    string destinationAudio = Path.Combine(songDirectory, audioName);
                    File.Copy(sourcePath, destinationAudio, overwrite: false);

                    var options = new AutoChartOptions
                    {
                        Title = title,
                        Artist = "Imported",
                        AudioFile = audioName,
                        Difficulty = "AUTO",
                        Level = 5,
                        CreateRivalNotes = true
                    };
                    Chart chart = AutoChartGenerator.Generate(clip, options);
                    string chartPath = Path.Combine(songDirectory, folderName + ".rbchart.json");
                    File.WriteAllText(chartPath, ChartWriter.ToJson(chart));
                    created++;
                }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is RbChartException)
                {
                    Debug.LogWarning($"ImportedSongIndexer: could not index '{sourcePath}': {ex.Message}");
                }
                finally
                {
                    if (clip != null)
                        UnityEngine.Object.Destroy(clip);
                }
            }
            return created;
        }

        private static bool IsAudioFile(string path)
        {
            string extension = Path.GetExtension(path);
            foreach (string supported in AudioExtensions)
            {
                if (string.Equals(extension, supported, StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            return false;
        }

        private static bool HasChart(string directory)
        {
            return Directory.Exists(directory) && Directory.GetFiles(directory, "*.rbchart.json").Length > 0;
        }

        private static string MakeSafeFolderName(string value)
        {
            string name = string.IsNullOrWhiteSpace(value) ? "Imported Song" : value.Trim();
            foreach (char invalid in Path.GetInvalidFileNameChars())
                name = name.Replace(invalid, '_');
            return name.Length > 64 ? name.Substring(0, 64) : name;
        }
    }
}
