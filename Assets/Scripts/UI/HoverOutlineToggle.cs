using UnityEngine;
using UnityEngine.EventSystems;

namespace Verity.UI
{
    public sealed class HoverOutlineToggle : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField] private GameObject outlineObject;
        [SerializeField] private LeverAnimationNotifier leverNotifier;

        private GameView gameView;

        private bool hovered;
        private bool pulling;

        private void Awake()
        {
            if (leverNotifier != null)
            {
                leverNotifier.PullStarted += HandlePullStarted;
                leverNotifier.PullFinished += HandlePullFinished;
            }
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            hovered = true;
            RefreshOutline();
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            hovered = false;
            RefreshOutline();
        }

        private void OnDisable()
        {
            hovered = false;
            pulling = false;
            SetOutlineVisible(false);
        }

        private void HandlePullStarted()
        {
            pulling = true;
            RefreshOutline();
        }

        private void HandlePullFinished()
        {
            pulling = false;
            RefreshOutline();
        }

        private void RefreshOutline()
        {
            if (gameView == null)
            {
                gameView = GetComponentInParent<GameView>();
            }

            bool affordable = gameView == null || gameView.CanAffordRoulette;
            SetOutlineVisible(hovered && !pulling && affordable);
        }

        private void SetOutlineVisible(bool visible)
        {
            if (outlineObject != null && outlineObject.activeSelf != visible)
            {
                outlineObject.SetActive(visible);
            }
        }
    }
}
