using System;
using UnityEngine;
using Verity.Core;

namespace Verity.UI
{
    public sealed class ScreenManager : MonoBehaviour
    {
        [SerializeField] private RectTransform prepScreenRoot;
        [SerializeField] private RectTransform battleScreenRoot;
        [SerializeField] private RectTransform rouletteShopScreenRoot;
        [SerializeField] private RectTransform rosterPanelRoot;

        private GameView owner;
        private bool shopOpen;
        private bool shopWasVisible;
        private bool screensApplyPending;

        public bool ShopOpen => shopOpen;

        public event Action ShopHidden;

        public void Init(GameView gameView)
        {
            owner = gameView;
            ApplyScreensNow();
        }

        public void SetShopOpen(bool open)
        {
            shopOpen = open;
            ApplyScreens();
        }

        public void ApplyScreens()
        {
            screensApplyPending = true;
        }

        public void ApplyScreensNow()
        {
            screensApplyPending = false;
            bool preparation = owner != null && owner.LastPhase == GamePhase.Preparation;
            if (!preparation)
            {
                shopOpen = false;
            }

            bool shopVisible = preparation && shopOpen;
            if (shopWasVisible && !shopVisible)
            {
                ShopHidden?.Invoke();
            }

            shopWasVisible = shopVisible;
            SetScreenActive(prepScreenRoot, preparation && !shopOpen);
            SetScreenActive(rouletteShopScreenRoot, preparation && shopOpen);
            SetScreenActive(battleScreenRoot, !preparation);
            SetScreenActive(rosterPanelRoot, preparation);
        }

        private void LateUpdate()
        {
            if (!screensApplyPending)
            {
                return;
            }

            screensApplyPending = false;
            ApplyScreensNow();
        }

        private static void SetScreenActive(RectTransform root, bool active)
        {
            if (root != null)
            {
                root.gameObject.SetActive(active);
            }
        }
    }
}
