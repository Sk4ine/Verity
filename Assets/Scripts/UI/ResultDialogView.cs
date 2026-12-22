using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Verity.UI
{
    public sealed class ResultDialogView : MonoBehaviour
    {
        [SerializeField] private RectTransform root;
        [SerializeField] private GameObject winGroup;
        [SerializeField] private GameObject finalGroup;
        [SerializeField] private GameObject lostGroup;
        [SerializeField] private TMP_Text subtitleText;
        [SerializeField] private string winSubtitleFormat = "Стена противника разрушена. Раунд {0} пройден.";
        [SerializeField] private string lostSubtitleFormat = "Твоя стена пала в раунде {0}.";
        [SerializeField] private string finalSubtitleTextValue = "Ты разрушил все вражеские стены.";

        private bool visibilityPending;
        private bool desiredVisible;

        public event Action ButtonClicked;

        public void RaiseButtonClicked()
        {
            ButtonClicked?.Invoke();
        }

        public void ShowWin(int round)
        {
            if (subtitleText != null && !string.IsNullOrEmpty(winSubtitleFormat))
            {
                subtitleText.text = string.Format(winSubtitleFormat, round);
            }

            ShowGroup(winGroup);
        }

        public void ShowFinal()
        {
            if (subtitleText != null && !string.IsNullOrEmpty(finalSubtitleTextValue))
            {
                subtitleText.text = finalSubtitleTextValue;
            }

            ShowGroup(finalGroup);
        }

        public void ShowLost(int round)
        {
            if (subtitleText != null && !string.IsNullOrEmpty(lostSubtitleFormat))
            {
                subtitleText.text = string.Format(lostSubtitleFormat, round);
            }

            ShowGroup(lostGroup);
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

        private void ShowGroup(GameObject activeGroup)
        {
            desiredVisible = true;
            visibilityPending = true;
            if (root != null && !root.gameObject.activeSelf)
            {
                root.gameObject.SetActive(true);
            }
            SetGroupActive(winGroup, activeGroup == winGroup);
            SetGroupActive(finalGroup, activeGroup == finalGroup);
            SetGroupActive(lostGroup, activeGroup == lostGroup);
        }

        private static void SetGroupActive(GameObject group, bool active)
        {
            if (group != null && group.activeSelf != active)
            {
                group.SetActive(active);
            }
        }
    }
}
