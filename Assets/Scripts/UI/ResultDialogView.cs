using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Verity.UI
{
    public sealed class ResultDialogView : MonoBehaviour
    {
        [SerializeField] private RectTransform root;
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text subtitleText;
        [SerializeField] private TMP_Text buttonText;
        [SerializeField] private string winTitleText = "ПОБЕДА";
        [SerializeField] private string finalTitleText = "ЗАБЕГ ПРОЙДЕН";
        [SerializeField] private string lostTitleText = "ПОРАЖЕНИЕ";
        [SerializeField] private string winSubtitleFormat = "Стена противника разрушена. Раунд {0} пройден.";
        [SerializeField] private string lostSubtitleFormat = "Твоя стена пала в раунде {0}.";
        [SerializeField] private string finalSubtitleTextValue = "Ты разрушил все вражеские стены.";
        [SerializeField] private string winButtonText = "ДАЛЕЕ";
        [SerializeField] private string finalButtonText = "НОВЫЙ ЗАБЕГ";
        [SerializeField] private string lostButtonText = "НОВЫЙ ЗАБЕГ";

        private bool visibilityPending;
        private bool desiredVisible;

        public event Action ButtonClicked;

        public void RaiseButtonClicked()
        {
            ButtonClicked?.Invoke();
        }

        public void ShowWin(int round)
        {
            SetTexts(winTitleText, FormatSubtitle(winSubtitleFormat, round), winButtonText);
            ShowDeferred();
        }

        public void ShowFinal()
        {
            SetTexts(finalTitleText, finalSubtitleTextValue, finalButtonText);
            ShowDeferred();
        }

        public void ShowLost(int round)
        {
            SetTexts(lostTitleText, FormatSubtitle(lostSubtitleFormat, round), lostButtonText);
            ShowDeferred();
        }

        public void Hide()
        {
            desiredVisible = false;
            visibilityPending = true;
        }

        private void LateUpdate()
        {
            if (!visibilityPending)
            {
                return;
            }

            visibilityPending = false;
            if (root != null && root.gameObject.activeSelf != desiredVisible)
            {
                root.gameObject.SetActive(desiredVisible);
            }
        }

        private void ShowDeferred()
        {
            desiredVisible = true;
            visibilityPending = true;
            if (root != null && !root.gameObject.activeSelf)
            {
                root.gameObject.SetActive(true);
            }
        }

        private void SetTexts(string title, string subtitle, string buttonLabel)
        {
            if (titleText != null && !string.IsNullOrEmpty(title))
            {
                titleText.text = title;
            }

            if (subtitleText != null && !string.IsNullOrEmpty(subtitle))
            {
                subtitleText.text = subtitle;
            }

            if (buttonText != null && !string.IsNullOrEmpty(buttonLabel))
            {
                buttonText.text = buttonLabel;
            }
        }

        private static string FormatSubtitle(string format, int round)
        {
            return string.IsNullOrEmpty(format) ? null : string.Format(format, round);
        }
    }
}
