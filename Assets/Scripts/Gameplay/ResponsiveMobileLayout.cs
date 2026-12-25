using UnityEngine;
using UnityEngine.UI;

namespace ReflecBeatSimulator.Gameplay
{
    /// <summary>
    /// Keeps the game usable on both landscape tablets and portrait phones.
    /// The rhythm playfield preserves its full width; menu panels stack vertically in portrait.
    /// </summary>
    public sealed class ResponsiveMobileLayout : MonoBehaviour
    {
        private Camera _camera;
        private Canvas _canvas;
        private bool _portrait;

        private void Awake()
        {
            _camera = GetComponent<Camera>();
            _canvas = GetComponent<Canvas>();
            if (_canvas == null)
                _canvas = GetComponentInChildren<Canvas>();
            Apply(true);
        }

        private void Update()
        {
            bool portrait = Screen.height > Screen.width;
            if (portrait != _portrait)
                Apply(true);
        }

        private void Apply(bool force)
        {
            bool portrait = Screen.height > Screen.width;
            if (!force && portrait == _portrait)
                return;

            _portrait = portrait;
            if (_camera != null)
            {
                // The playfield is ten world units wide. Widen the camera in portrait
                // so notes and the judgment line never get clipped by the narrow screen.
                float aspect = Mathf.Max(0.1f, (float)Screen.width / Mathf.Max(1, Screen.height));
                // Y700 Gen 4 portrait is 1904x3040 (16:10). Use a small safety
                // margin so the ten-unit playfield remains fully visible on that panel
                // and on phones with slightly narrower safe areas.
                _camera.orthographicSize = portrait ? Mathf.Max(5f, 5f / aspect * 1.04f) : 5f;
            }

            if (_canvas == null)
                return;

            var scaler = _canvas.GetComponent<CanvasScaler>();
            if (scaler != null)
            {
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                scaler.referenceResolution = portrait
                    ? new Vector2(1080f, 1920f)
                    : new Vector2(1920f, 1080f);
                scaler.matchWidthOrHeight = 0.5f;
            }

            if (_canvas.name == "Canvas")
                ApplyMenuLayout(_canvas.transform as RectTransform, portrait);
        }

        private static void ApplyMenuLayout(RectTransform canvas, bool portrait)
        {
            if (canvas == null)
                return;

            RectTransform chartRoot = canvas.Find("ChartSelectUI") as RectTransform;
            if (chartRoot == null)
                return;

            RectTransform songList = chartRoot.Find("SongList") as RectTransform;
            RectTransform settings = chartRoot.Find("PlaySettings") as RectTransform;
            RectTransform play = chartRoot.Find("PlayButton") as RectTransform;
            RectTransform title = chartRoot.Find("TitleText") as RectTransform;

            if (!portrait)
            {
                Restore(songList, new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(96f, 72f), new Vector2(-714f, -200f));
                Restore(settings, Vector2.one, Vector2.one, new Vector2(-642f, -840f), new Vector2(-96f, -200f));
                Restore(play, Vector2.one, Vector2.zero, new Vector2(-642f, 72f), new Vector2(-96f, 72f));
                return;
            }

            // Portrait menu: songs first, options below, and a thumb-friendly play button at the bottom.
            Restore(songList, new Vector2(0f, 0.48f), Vector2.one, new Vector2(44f, 24f), new Vector2(-44f, -18f));
            Restore(settings, new Vector2(0f, 0.19f), new Vector2(1f, 0.46f), new Vector2(44f, 18f), new Vector2(-44f, -18f));
            Restore(play, new Vector2(0.08f, 0.055f), new Vector2(0.92f, 0.17f), Vector2.zero, Vector2.zero);
            if (title != null)
            {
                title.anchorMin = new Vector2(0f, 0.92f);
                title.anchorMax = new Vector2(1f, 1f);
                title.offsetMin = new Vector2(44f, 0f);
                title.offsetMax = new Vector2(-44f, -18f);
                title.pivot = new Vector2(0.5f, 1f);
                title.GetComponent<Text>().alignment = TextAnchor.UpperCenter;
            }
        }

        private static void Restore(RectTransform rect, Vector2 min, Vector2 max, Vector2 offsetMin, Vector2 offsetMax)
        {
            if (rect == null)
                return;
            rect.anchorMin = min;
            rect.anchorMax = max;
            rect.offsetMin = offsetMin;
            rect.offsetMax = offsetMax;
        }
    }
}
