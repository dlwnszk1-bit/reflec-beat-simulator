using System.Collections;
using ReflecBeatSimulator.Core;
using ReflecBeatSimulator.UI;
using UnityEngine;
using UnityEngine.UI;

namespace ReflecBeatSimulator.Gameplay
{
    /// <summary>Results panel shown at the end of a chart. The scene builder makes its layout.</summary>
    public sealed class ResultsUI : MonoBehaviour
    {
        [SerializeField] private GameObject _panel;
        [SerializeField] private PanelFadeSlide _panelFade;
        [SerializeField] private GameObject _dimmer;
        [SerializeField] private Text _headlineText;
        [SerializeField] private Text _gradeText;
        [SerializeField] private Text _rateText;
        [SerializeField] private Text _comboText;
        [SerializeField] private Text _justText;
        [SerializeField] private Text _greatText;
        [SerializeField] private Text _goodText;
        [SerializeField] private Text _missText;
        [SerializeField] private Text _syncText;
        [SerializeField] private Button _retryButton;
        [SerializeField] private Button _backButton;

        private const float GradePopDuration = 0.20f;
        private const float GradePopScale = 1.14f;

        private Coroutine _gradePop;

        private void Awake()
        {
            _panelFade?.Configure(DefaultVisualTheme.PanelShowDuration, DefaultVisualTheme.PanelHiddenOffset);

            if (_retryButton != null)
                _retryButton.onClick.AddListener(() => TransitionManager.LoadScene("GameplayScene"));

            if (_backButton != null)
                _backButton.onClick.AddListener(() => TransitionManager.LoadScene("ChartSelectScene"));
        }

        /// <summary>Shows the result of a chart, with the duel outcome and the sync report if there are any.</summary>
        /// <param name="score">Final score.</param>
        /// <param name="outcome">Duel outcome, or null for a chart without a rival.</param>
        /// <param name="syncReport">Sync Check report, or null when Sync Check is off.</param>
        public void Show(Score score, DuelOutcome? outcome = null, SyncReport syncReport = null)
        {
            if (_dimmer != null)
                _dimmer.SetActive(true);

            if (_panel != null)
                _panel.SetActive(true);

            _panelFade?.Show();

            SetText(_headlineText, Headline(score, outcome));
            if (_headlineText != null)
                _headlineText.color = outcome.HasValue
                    ? DefaultVisualTheme.ColorForOutcome(outcome.Value)
                    : DefaultVisualTheme.TextPrimary;

            SetText(_gradeText, score.Grade.ToString());
            SetText(_rateText, $"{score.AchievementRate:F1}%");
            SetText(_comboText, score.MaxCombo.ToString());
            SetText(_justText, score.JustCount.ToString());
            SetText(_greatText, score.GreatCount.ToString());
            SetText(_goodText, score.GoodCount.ToString());
            SetText(_missText, score.MissCount.ToString());
            SetText(_syncText, syncReport != null
                ? $"싱크 확인: 최대 Δ {syncReport.MaxTimingDeltaMs:F1} ms, " +
                  $"drift {syncReport.MaxClockDriftMs:F1} ms, misses {syncReport.MissedNotes}, " +
                  $"{(syncReport.IsWithinTarget() ? "정상 범위" : "범위 초과")}"
                : string.Empty);

            PopGrade();
        }

        /// <summary>Returns the first line of the results panel.</summary>
        public static string Headline(Score score, DuelOutcome? outcome)
        {
            switch (outcome)
            {
                case DuelOutcome.Win: return "승리";
                case DuelOutcome.Lose: return "패배";
                case DuelOutcome.Draw: return "무승부";
                default: return score.MissCount == 0 ? "풀 콤보" : "플레이 완료";
            }
        }

        private static void SetText(Text text, string value)
        {
            if (text != null)
                text.text = value;
        }

        private void PopGrade()
        {
            if (_gradeText == null)
                return;

            if (_gradePop != null)
                StopCoroutine(_gradePop);

            _gradePop = StartCoroutine(GradePopRoutine(_gradeText.rectTransform));
        }

        private static IEnumerator GradePopRoutine(RectTransform rect)
        {
            float elapsed = 0f;
            while (elapsed < GradePopDuration * 2f)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / (GradePopDuration * 2f));
                rect.localScale = Vector3.one * Mathf.Lerp(1f, GradePopScale, Mathf.Sin(t * Mathf.PI));
                yield return null;
            }

            rect.localScale = Vector3.one;
        }
    }
}
