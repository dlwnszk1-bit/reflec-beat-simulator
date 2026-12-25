using System;
using UnityEngine;

namespace ReflecBeatSimulator.Gameplay
{
    /// <summary>Opens Android's native audio picker and refreshes imported charts after copying.</summary>
    public sealed class AndroidSongPicker : MonoBehaviour
    {
        [SerializeField] private ChartSelectController _chartSelectController;
        public event Action<string> OnImportFinished;

        public void OpenPicker()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            using (var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
            using (var activity = player.GetStatic<AndroidJavaObject>("currentActivity"))
            using (var picker = new AndroidJavaClass("com.neoncircuit.reflecm.ReflecMFilePicker"))
            {
                picker.CallStatic("open", activity, gameObject.name, nameof(OnNativeImportFinished));
            }
#else
            Debug.Log("AndroidSongPicker: native picker is available on Android builds.");
#endif
        }

        public void OnNativeImportFinished(string copiedPath)
        {
            if (string.IsNullOrEmpty(copiedPath))
            {
                OnImportFinished?.Invoke(string.Empty);
                return;
            }

            OnImportFinished?.Invoke(copiedPath);
            _chartSelectController?.RefreshImportedSongs();
        }
    }
}
