using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Verity.Core;
using Verity.Data;

namespace Verity.UI
{
    public sealed class GameView : MonoBehaviour
    {
        [SerializeField] private UnitSlotView[] enemySlots;
        [SerializeField] private UnitSlotView[] playerSlots;
        [SerializeField] private UnitSlotView[] rosterSlots;
        [SerializeField] private Text rosterHeaderText;
        [SerializeField] private TMP_Text currencyText;
        [SerializeField] private TMP_Text rouletteCostText;
        [SerializeField] private TMP_Text upgradeCostText;
        [SerializeField] private Button startButton;
        [SerializeField] private AcquisitionDialogView acquisitionDialog;
        [SerializeField] private ResultDialogView resultDialog;
        [SerializeField] private Color enemyHpColor = new Color(239f / 255f, 91f / 255f, 107f / 255f);
        [SerializeField] private VerityTooltipView tooltipView;
        [SerializeField] private RectTransform rosterPanelRoot;
        [SerializeField] private RectTransform prepScreenRoot;
        [SerializeField] private RectTransform battleScreenRoot;
        [SerializeField] private RectTransform rouletteShopScreenRoot;
        [SerializeField] private UnitSlotView[] enemyPreviewSlots;
        [SerializeField] private UnitSlotView[] lineupSlots;
        [SerializeField] private UnitSlotView upgradeSlot;
        [SerializeField] private Button upgradeButton;
        [SerializeField] private RectTransform dragGhost;
        [SerializeField] private Image dragGhostImage;
        [SerializeField] private UIPoolManager attackArrowPool;
        [SerializeField] private UIPoolManager floatingTextPool;
        [SerializeField] private Color playerAttackArrowColor = new Color(90f / 255f, 216f / 255f, 122f / 255f);
        [SerializeField] private Color enemyAttackArrowColor = new Color(239f / 255f, 91f / 255f, 107f / 255f);
        [SerializeField] private float attackArrowSideOffset = 20f;
        [SerializeField] private float attackArrowEdgeMargin = 6f;
        [SerializeField] private Color floatingPlayerDamageColor = new Color(239f / 255f, 91f / 255f, 107f / 255f);
        [SerializeField] private Color floatingEnemyDamageColor = new Color(1f, 217f / 255f, 61f / 255f);
        [SerializeField] private Color floatingHealColor = new Color(90f / 255f, 216f / 255f, 122f / 255f);
        [SerializeField] private float floatingLifetime = 1f;
        [SerializeField] private float floatingRiseDistance = 70f;
        [SerializeField] private float floatingStartOffsetY = 70f;
        [SerializeField] private float floatingJitterStep = 28f;
        [SerializeField] private GameObject startButtonReadyObject;
        [SerializeField] private GameObject startButtonBattleObject;
        [SerializeField] private LeverAnimationNotifier leverAnimationNotifier;

        private bool shopOpen;
        private bool shopWasVisible;
        private bool pendingRouletteRoll;
        private bool lastModalOpen;
        private int lastCurrency;
        private int lastRouletteCost;

        public bool CanAffordRoulette => lastCurrency >= lastRouletteCost;
        private GamePhase lastPhase = GamePhase.Preparation;
        private int draggingRosterSlot = -1;
        private int hoveredLineupSlot = -1;
        private int hoveredRosterSlot = -1;
        private int floatingSpawnCounter;
        private Color hoveredRosterPrevColor;
        private readonly AttackArrowView[] playerBoundArrows = new AttackArrowView[Lineup.SlotCount];
        private readonly AttackArrowView[] enemyBoundArrows = new AttackArrowView[Lineup.SlotCount];
        private readonly BattleUnit[] playerUnitBySlot = new BattleUnit[Lineup.SlotCount];
        private readonly BattleUnit[] enemyUnitBySlot = new BattleUnit[Lineup.SlotCount];
        private readonly BattleUnit[] playerArrowTargets = new BattleUnit[Lineup.SlotCount];
        private readonly BattleUnit[] enemyArrowTargets = new BattleUnit[Lineup.SlotCount];

        public AcquisitionDialogView AcquisitionDialog => acquisitionDialog;

        public event Action RouletteClicked;
        public event Action UpgradeSlotClicked;
        public event Action UpgradeButtonClicked;

        public bool ShopOpen => shopOpen;
        public event Action StartBattleClicked;
        public event Action<int> LineupSlotClicked;
        public event Action<int> RosterSlotClicked;
        public event Action ResultActionClicked;
        public event Action<int, int> RosterDroppedOnLineup;
        public event Action<int> RosterDroppedOnUpgrade;
        public event Action<int, int> RosterSlotDragMoved;

        private void Awake()
        {
            if (leverAnimationNotifier != null)
            {
                leverAnimationNotifier.PullFinished += HandleLeverPullFinished;
            }

            if (resultDialog != null)
            {
                resultDialog.ButtonClicked += () => ResultActionClicked?.Invoke();
            }

            if (acquisitionDialog != null)
            {
                acquisitionDialog.SetTooltipView(tooltipView);
            }

            for (int i = 0; i < enemySlots.Length; i++)
            {
                if (enemySlots[i] != null)
                {
                    enemySlots[i].SetSlotIndex(i);
                    enemySlots[i].SetTooltip(tooltipView);
                    enemySlots[i].SetHpColor(enemyHpColor);
                }
            }

            for (int i = 0; i < playerSlots.Length; i++)
            {
                if (playerSlots[i] != null)
                {
                    playerSlots[i].SetSlotIndex(i);
                    playerSlots[i].SetTooltip(tooltipView);
                }
            }

            if (enemyPreviewSlots != null)
            {
                for (int i = 0; i < enemyPreviewSlots.Length; i++)
                {
                    if (enemyPreviewSlots[i] != null)
                    {
                        enemyPreviewSlots[i].SetSlotIndex(i);
                        enemyPreviewSlots[i].SetTooltip(tooltipView);
                        enemyPreviewSlots[i].SetHpColor(enemyHpColor);
                    }
                }
            }

            if (lineupSlots != null)
            {
                for (int i = 0; i < lineupSlots.Length; i++)
                {
                    if (lineupSlots[i] != null)
                    {
                        lineupSlots[i].SetSlotIndex(i);
                        lineupSlots[i].SetTooltip(tooltipView);
                        lineupSlots[i].Clicked += slot => LineupSlotClicked?.Invoke(slot);
                    }
                }
            }

            for (int i = 0; i < rosterSlots.Length; i++)
            {
                if (rosterSlots[i] != null)
                {
                    rosterSlots[i].SetSlotIndex(i);
                    rosterSlots[i].SetTooltip(tooltipView);
                    rosterSlots[i].Clicked += slot => RosterSlotClicked?.Invoke(slot);
                    rosterSlots[i].DragStarted += HandleRosterDragStarted;
                    rosterSlots[i].DragMoved += HandleRosterDragMoved;
                    rosterSlots[i].DragEnded += HandleRosterDragEnded;
                }
            }

            if (upgradeSlot != null)
            {
                upgradeSlot.SetSlotIndex(0);
                upgradeSlot.SetTooltip(tooltipView);
                upgradeSlot.Clicked += _ => UpgradeSlotClicked?.Invoke();
            }

            HideAllAttackArrows();
            HideAllFloatingTexts();
            ApplyScreensNow();
        }

        public void OnRouletteButtonClicked()
        {
            if (lastPhase != GamePhase.Preparation || lastModalOpen || !CanAffordRoulette)
            {
                return;
            }

            if (leverAnimationNotifier == null)
            {
                RouletteClicked?.Invoke();
                return;
            }

            if (pendingRouletteRoll)
            {
                return;
            }

            pendingRouletteRoll = true;
            leverAnimationNotifier.BeginPull();
        }

        private void HandleLeverPullFinished()
        {
            if (!pendingRouletteRoll)
            {
                return;
            }

            pendingRouletteRoll = false;
            RouletteClicked?.Invoke();
        }

        public void OnStartBattleButtonClicked()
        {
            StartBattleClicked?.Invoke();
        }

        public void OnShopButtonClicked()
        {
            shopOpen = true;
            ApplyScreens();
        }

        public void OnBackToPrepButtonClicked()
        {
            shopOpen = false;
            ApplyScreens();
        }

        public void OnUpgradeButtonClicked()
        {
            UpgradeButtonClicked?.Invoke();
        }

        private void HandleRosterDragStarted(UnitSlotView slot, Vector2 screenPosition)
        {
            if (lastPhase != GamePhase.Preparation || slot.HoverDefinition == null)
            {
                return;
            }

            draggingRosterSlot = slot.SlotIndex;
            hoveredLineupSlot = -1;

            if (tooltipView != null)
            {
                tooltipView.Hide();
            }

            if (dragGhost != null)
            {
                if (dragGhostImage != null)
                {
                    dragGhostImage.sprite = slot.HoverDefinition.Icon;
                    dragGhostImage.enabled = slot.HoverDefinition.Icon != null;
                }

                MoveDragGhost(screenPosition);
                dragGhost.gameObject.SetActive(true);
            }
        }

        private void HandleRosterDragMoved(UnitSlotView slot, Vector2 screenPosition)
        {
            if (draggingRosterSlot < 0)
            {
                return;
            }

            MoveDragGhost(screenPosition);
            UpdateDragHighlight(screenPosition);
        }

        private void HandleRosterDragEnded(UnitSlotView slot, Vector2 screenPosition)
        {
            if (draggingRosterSlot < 0)
            {
                return;
            }

            UpdateDragHighlight(screenPosition);
            int lineupSlot = hoveredLineupSlot;
            int rosterSlot = draggingRosterSlot;
            int targetRosterSlot = hoveredRosterSlot;
            EndDrag();
            if (targetRosterSlot >= 0 && targetRosterSlot != rosterSlot)
            {
                RosterSlotDragMoved?.Invoke(rosterSlot, targetRosterSlot);
            }
            else if (lineupSlot >= 0)
            {
                if (shopOpen)
                {
                    RosterDroppedOnUpgrade?.Invoke(rosterSlot);
                }
                else
                {
                    RosterDroppedOnLineup?.Invoke(rosterSlot, lineupSlot);
                }
            }
        }

        private void EndDrag()
        {
            draggingRosterSlot = -1;
            if (hoveredLineupSlot >= 0)
            {
                SetLineupHighlight(hoveredLineupSlot, false);
                hoveredLineupSlot = -1;
            }

            if (hoveredRosterSlot >= 0)
            {
                SetRosterHighlight(hoveredRosterSlot, false);
                hoveredRosterSlot = -1;
            }

            if (dragGhost != null)
            {
                dragGhost.gameObject.SetActive(false);
            }
        }

        private void MoveDragGhost(Vector2 screenPosition)
        {
            if (dragGhost == null)
            {
                return;
            }

            RectTransform parentRect = dragGhost.parent as RectTransform;
            if (parentRect == null)
            {
                return;
            }

            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(parentRect, screenPosition, null, out Vector2 localPoint))
            {
                dragGhost.anchoredPosition = localPoint;
            }
        }

        private void UpdateDragHighlight(Vector2 screenPosition)
        {
            int newHovered = FindLineupSlotAt(screenPosition);
            if (newHovered != hoveredLineupSlot)
            {
                if (hoveredLineupSlot >= 0)
                {
                    SetLineupHighlight(hoveredLineupSlot, false);
                }

                hoveredLineupSlot = newHovered;
                if (hoveredLineupSlot >= 0)
                {
                    SetLineupHighlight(hoveredLineupSlot, true);
                }
            }

            int newHoveredRoster = FindRosterSlotAt(screenPosition);
            if (newHoveredRoster != hoveredRosterSlot)
            {
                if (hoveredRosterSlot >= 0)
                {
                    SetRosterHighlight(hoveredRosterSlot, false);
                }

                hoveredRosterSlot = newHoveredRoster;
                if (hoveredRosterSlot >= 0)
                {
                    SetRosterHighlight(hoveredRosterSlot, true);
                }
            }
        }

        private int FindLineupSlotAt(Vector2 screenPosition)
        {
            if (shopOpen)
            {
                return upgradeSlot != null
                       && RectTransformUtility.RectangleContainsScreenPoint(upgradeSlot.Root, screenPosition, null)
                    ? 0
                    : -1;
            }

            UnitSlotView[] prepViews = GetPrepLineupViews();
            for (int i = 0; i < prepViews.Length; i++)
            {
                if (prepViews[i] != null && RectTransformUtility.RectangleContainsScreenPoint(prepViews[i].Root, screenPosition, null))
                {
                    return i;
                }
            }

            return -1;
        }

        private void SetLineupHighlight(int lineupSlot, bool highlighted)
        {
            if (shopOpen)
            {
                if (upgradeSlot != null)
                {
                    if (highlighted)
                    {
                        upgradeSlot.SetBorderDragHighlight();
                    }
                    else
                    {
                        upgradeSlot.SetBorderDefault();
                    }
                }

                return;
            }

            UnitSlotView[] prepViews = GetPrepLineupViews();
            if (lineupSlot < 0 || lineupSlot >= prepViews.Length || prepViews[lineupSlot] == null)
            {
                return;
            }

            if (highlighted)
            {
                prepViews[lineupSlot].SetBorderDragHighlight();
            }
            else
            {
                prepViews[lineupSlot].SetBorderDefault();
            }
        }

        private int FindRosterSlotAt(Vector2 screenPosition)
        {
            if (rosterSlots == null)
            {
                return -1;
            }

            for (int i = 0; i < rosterSlots.Length; i++)
            {
                if (i == draggingRosterSlot || rosterSlots[i] == null)
                {
                    continue;
                }

                if (RectTransformUtility.RectangleContainsScreenPoint(rosterSlots[i].Root, screenPosition, null))
                {
                    return i;
                }
            }

            return -1;
        }

        private void SetRosterHighlight(int rosterSlot, bool highlighted)
        {
            if (rosterSlots == null || rosterSlot < 0 || rosterSlot >= rosterSlots.Length || rosterSlots[rosterSlot] == null)
            {
                return;
            }

            if (highlighted)
            {
                hoveredRosterPrevColor = rosterSlots[rosterSlot].OutlineColor;
                rosterSlots[rosterSlot].SetBorderDragHighlight();
            }
            else
            {
                rosterSlots[rosterSlot].SetOutline(hoveredRosterPrevColor);
            }
        }

        private UnitSlotView[] GetPrepLineupViews()
        {
            return lineupSlots != null && lineupSlots.Length > 0 ? lineupSlots : playerSlots;
        }

        private bool screensApplyPending;

        private void ApplyScreens()
        {
            bool preparation = lastPhase == GamePhase.Preparation;
            if (!preparation)
            {
                shopOpen = false;
            }

            screensApplyPending = true;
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

        private void ApplyScreensNow()
        {
            bool preparation = lastPhase == GamePhase.Preparation;
            if (!preparation)
            {
                shopOpen = false;
            }

            bool shopVisible = preparation && shopOpen;
            if (shopWasVisible && !shopVisible)
            {
                pendingRouletteRoll = false;
                if (leverAnimationNotifier != null)
                {
                    leverAnimationNotifier.ResetPullAnimation();
                }
            }

            shopWasVisible = shopVisible;

            SetScreenActive(prepScreenRoot, preparation && !shopOpen);
            SetScreenActive(rouletteShopScreenRoot, preparation && shopOpen);
            SetScreenActive(battleScreenRoot, !preparation);
            SetScreenActive(rosterPanelRoot, preparation);
        }

        private static void SetScreenActive(RectTransform root, bool active)
        {
            if (root != null)
            {
                root.gameObject.SetActive(active);
            }
        }

        public void Refresh(RunController controller, int? selectedRosterSlot)
        {
            if (controller == null)
            {
                return;
            }

            lastPhase = controller.Phase;
            ApplyScreens();

            GamePhase phase = controller.Phase;
            RunState state = controller.State;

            bool modalOpen = IsAcquisitionModalOpen(controller.Acquisition.Phase);
            bool showingBattle = controller.ActiveBattle != null
                                 && (phase == GamePhase.Battle || phase == GamePhase.Result || phase == GamePhase.RunWon || phase == GamePhase.RunLost);

            if (showingBattle)
            {
                ShowBattleRows(controller.ActiveBattle);
            }
            else
            {
                ShowPreparationRows(controller, modalOpen);
            }

            for (int i = 0; i < rosterSlots.Length; i++)
            {
                VerityInstance instance = state.Roster.Get(i);
                int lineupSlot = state.Lineup.FindLineupSlotOf(i);
                string badge = string.Empty;
                if (instance != null)
                {
                    rosterSlots[i].ShowInstance(instance, badge);
                }
                else
                {
                    rosterSlots[i].ShowEmpty("");
                }

                bool selected = selectedRosterSlot.HasValue && selectedRosterSlot.Value == i;
                if (selected)
                {
                    rosterSlots[i].SetBorderSelected();
                }
                else if (lineupSlot >= 0)
                {
                    rosterSlots[i].SetBorderAssigned();
                }
                else
                {
                    rosterSlots[i].SetBorderDefault();
                }
                rosterSlots[i].SetInteractable(phase == GamePhase.Preparation && !modalOpen);
            }

            ShowUpgradeSlot(controller, modalOpen);

            rosterHeaderText.text = "КОЛЛЕКЦИЯ " + state.Roster.Count + "/" + Roster.SlotCount;
            lastCurrency = state.Currency;
            lastRouletteCost = controller.RouletteCost;
            lastModalOpen = modalOpen;
            if (currencyText != null)
            {
                currencyText.text = state.Currency.ToString();
            }

            if (rouletteCostText != null)
            {
                rouletteCostText.text = controller.RouletteCost.ToString();
            }

            if (upgradeCostText != null)
            {
                upgradeCostText.text = controller.UpgradeCost.ToString();
            }

            if (upgradeButton != null)
            {
                upgradeButton.interactable = phase == GamePhase.Preparation && !modalOpen
                                             && controller.UpgradeTargetRosterSlot.HasValue
                                             && state.Currency >= controller.UpgradeCost;
            }
            startButton.interactable = controller.CanStartBattle;
            if (startButtonReadyObject != null)
            {
                startButtonReadyObject.SetActive(phase != GamePhase.Battle);
            }

            if (startButtonBattleObject != null)
            {
                startButtonBattleObject.SetActive(phase == GamePhase.Battle);
            }

            if (phase == GamePhase.Preparation
                && (controller.Acquisition.Phase == AcquisitionPhase.Offering || controller.Acquisition.Phase == AcquisitionPhase.ChoosingReplacement))
            {
                AcquisitionDialog.Show(controller.Acquisition.Phase, controller.Acquisition.Offer, state.Roster);
            }
            else
            {
                AcquisitionDialog.Hide();
            }

            if (phase == GamePhase.Result)
            {
                resultDialog.ShowWin(state.CurrentRound);
            }
            else if (phase == GamePhase.RunWon)
            {
                resultDialog.ShowFinal();
            }
            else if (phase == GamePhase.RunLost)
            {
                resultDialog.ShowLost(state.CurrentRound);
            }
            else
            {
                resultDialog.Hide();
            }
        }

        public void UpdateBattle(BattleSimulation simulation, IReadOnlyList<BattleEvent> events)
        {
            if (simulation == null)
            {
                return;
            }

            UpdateBattleHp(playerSlots, playerUnitBySlot);
            UpdateBattleHp(enemySlots, enemyUnitBySlot);
            UpdateBattleStatuses(simulation);
            UpdateAttackArrows(simulation);
            ShowBattleEvents(events);
        }

        private void ShowUpgradeSlot(RunController controller, bool modalOpen)
        {
            if (upgradeSlot == null)
            {
                return;
            }

            VerityInstance instance = controller.UpgradeTargetRosterSlot.HasValue
                ? controller.State.Roster.Get(controller.UpgradeTargetRosterSlot.Value)
                : null;
            if (instance != null)
            {
                upgradeSlot.ShowInstance(instance, "");
            }
            else
            {
                upgradeSlot.ShowEmpty("");
            }

            upgradeSlot.SetBorderDefault();
            upgradeSlot.SetInteractable(instance != null
                                        && controller.Phase == GamePhase.Preparation
                                        && !modalOpen);
        }

        private void ShowPreparationRows(RunController controller, bool modalOpen)
        {
            HideAllAttackArrows();
            HideAllFloatingTexts();
            UnitSlotView[] enemyPrepViews = enemyPreviewSlots != null && enemyPreviewSlots.Length > 0
                ? enemyPreviewSlots
                : enemySlots;
            UnitSlotView[] playerPrepViews = lineupSlots != null && lineupSlots.Length > 0
                ? lineupSlots
                : playerSlots;

            IReadOnlyList<VerityInstance> enemies = controller.CurrentEncounter.EnemyLineup;
            for (int i = 0; i < enemyPrepViews.Length; i++)
            {
                VerityInstance enemy = i < enemies.Count ? enemies[i] : null;
                enemyPrepViews[i].ShowInstance(enemy, "");
                enemyPrepViews[i].SetBorderDefault();
                enemyPrepViews[i].SetInteractable(false);
            }

            for (int i = 0; i < playerPrepViews.Length; i++)
            {
                VerityInstance chosen = controller.State.Lineup.Resolve(i, controller.State.Roster);
                if (chosen != null)
                {
                    playerPrepViews[i].ShowInstance(chosen, "");
                }
                else
                {
                    playerPrepViews[i].ShowEmpty("");
                }

                playerPrepViews[i].SetBorderDefault();
                playerPrepViews[i].SetInteractable(controller.Phase == GamePhase.Preparation && !modalOpen);
            }
        }

        private void ShowBattleRows(BattleSimulation simulation)
        {
            HideAllAttackArrows();
            Array.Clear(playerUnitBySlot, 0, playerUnitBySlot.Length);
            Array.Clear(enemyUnitBySlot, 0, enemyUnitBySlot.Length);

            for (int i = 0; i < playerSlots.Length; i++)
            {
                BattleUnit unit = FindUnit(simulation.PlayerUnits, i);
                if (i < playerUnitBySlot.Length) playerUnitBySlot[i] = unit;
                if (unit != null)
                {
                    playerSlots[i].ShowBattleUnit(unit, "");
                }
                else
                {
                    playerSlots[i].ShowEmpty("");
                }

                playerSlots[i].SetBorderDefault();
                playerSlots[i].SetInteractable(false);
            }

            for (int i = 0; i < enemySlots.Length; i++)
            {
                BattleUnit unit = FindUnit(simulation.EnemyUnits, i);
                if (i < enemyUnitBySlot.Length) enemyUnitBySlot[i] = unit;
                if (unit != null)
                {
                    enemySlots[i].ShowBattleUnit(unit, "");
                }
                else
                {
                    enemySlots[i].ShowEmpty("");
                }

                enemySlots[i].SetBorderDefault();
                enemySlots[i].SetInteractable(false);
            }

            UpdateAttackArrows(simulation);
        }

        private void UpdateAttackArrows(BattleSimulation simulation)
        {
            UpdateAttackArrowsForSide(playerBoundArrows, playerArrowTargets, playerUnitBySlot, playerSlots, enemySlots, simulation, playerAttackArrowColor, attackArrowSideOffset);
            UpdateAttackArrowsForSide(enemyBoundArrows, enemyArrowTargets, enemyUnitBySlot, enemySlots, playerSlots, simulation, enemyAttackArrowColor, -attackArrowSideOffset);
        }

        private void UpdateAttackArrowsForSide(AttackArrowView[] boundArrows, BattleUnit[] cachedTargets, BattleUnit[] unitsBySlot, UnitSlotView[] ownSlots, UnitSlotView[] opponentSlots, BattleSimulation simulation, Color color, float sideOffset)
        {
            for (int i = 0; i < boundArrows.Length; i++)
            {
                BattleUnit unit = i < unitsBySlot.Length ? unitsBySlot[i] : null;
                BattleUnit target = null;
                if (unit != null && unit.IsAlive && !simulation.IsFinished)
                {
                    target = cachedTargets[i];
                    if (target == null || !target.IsAlive)
                    {
                        target = simulation.FindTargetFor(unit);
                        cachedTargets[i] = target;
                    }
                }
                else
                {
                    cachedTargets[i] = null;
                }

                bool hasTarget = target != null && target.Slot >= 0 && target.Slot < opponentSlots.Length && opponentSlots[target.Slot] != null;
                if (!hasTarget)
                {
                    ReleaseBoundArrow(boundArrows, i);
                    continue;
                }

                if (boundArrows[i] == null)
                {
                    if (attackArrowPool == null || !attackArrowPool.TryAcquire(out AttackArrowView acquired))
                    {
                        continue;
                    }

                    boundArrows[i] = acquired;
                }

                boundArrows[i].ShowBetween(ownSlots[i].Root, opponentSlots[target.Slot].Root, color, sideOffset, attackArrowEdgeMargin);
            }
        }

        private void ReleaseBoundArrow(AttackArrowView[] boundArrows, int slot)
        {
            AttackArrowView arrow = boundArrows[slot];
            if (arrow == null)
            {
                return;
            }

            boundArrows[slot] = null;
            if (attackArrowPool != null)
            {
                attackArrowPool.Release(arrow);
            }
            else
            {
                arrow.Hide();
            }
        }

        private void HideAllAttackArrows()
        {
            ReleaseAllBoundArrows(playerBoundArrows);
            ReleaseAllBoundArrows(enemyBoundArrows);
            Array.Clear(playerArrowTargets, 0, playerArrowTargets.Length);
            Array.Clear(enemyArrowTargets, 0, enemyArrowTargets.Length);
        }

        private void ReleaseAllBoundArrows(AttackArrowView[] boundArrows)
        {
            for (int i = 0; i < boundArrows.Length; i++)
            {
                ReleaseBoundArrow(boundArrows, i);
            }
        }

        private void ShowBattleEvents(IReadOnlyList<BattleEvent> events)
        {
            if (events == null)
            {
                return;
            }

            for (int i = 0; i < events.Count; i++)
            {
                BattleEvent battleEvent = events[i];
                if (battleEvent.Type == BattleEventType.Attack && battleEvent.Amount > 0)
                {
                    UnitSlotView[] targetSlots = battleEvent.TargetSide == BattleSide.Player ? playerSlots : enemySlots;
                    Color color = battleEvent.TargetSide == BattleSide.Player ? floatingPlayerDamageColor : floatingEnemyDamageColor;
                    ShowFloatingNumber(targetSlots, battleEvent.TargetSlot, "-" + battleEvent.Amount, color);
                }
                else if (battleEvent.Type == BattleEventType.Heal && battleEvent.Amount > 0)
                {
                    UnitSlotView[] targetSlots = battleEvent.Side == BattleSide.Player ? playerSlots : enemySlots;
                    ShowFloatingNumber(targetSlots, battleEvent.Slot, "+" + battleEvent.Amount, floatingHealColor);
                }
            }
        }

        private void ShowFloatingNumber(UnitSlotView[] slots, int slotIndex, string text, Color color)
        {
            if (slots == null || slotIndex < 0 || slotIndex >= slots.Length || slots[slotIndex] == null || floatingTextPool == null)
            {
                return;
            }

            if (!floatingTextPool.TryAcquire(out FloatingNumberView view))
            {
                return;
            }

            RectTransform parentRect = view.Root.parent as RectTransform;
            Vector2 screenPoint = parentRect != null
                ? RectTransformUtility.WorldToScreenPoint(null, slots[slotIndex].Root.position)
                : Vector2.zero;
            if (parentRect == null || !RectTransformUtility.ScreenPointToLocalPointInRectangle(parentRect, screenPoint, null, out Vector2 localPoint))
            {
                floatingTextPool.Release(view);
                return;
            }

            localPoint.y += floatingStartOffsetY;
            int lane = floatingSpawnCounter % 3 - 1;
            floatingSpawnCounter++;
            localPoint.x += lane * floatingJitterStep;
            view.Show(localPoint, text, color, floatingLifetime, floatingRiseDistance);
        }

        private void HideAllFloatingTexts()
        {
            if (floatingTextPool != null)
            {
                floatingTextPool.HideAll();
            }
        }

        private void UpdateBattleHp(UnitSlotView[] views, BattleUnit[] unitsBySlot)
        {
            for (int i = 0; i < views.Length; i++)
            {
                BattleUnit unit = i < unitsBySlot.Length ? unitsBySlot[i] : null;
                if (unit != null)
                {
                    views[i].UpdateBattleHp(unit);
                }
            }
        }

        private void UpdateBattleStatuses(BattleSimulation simulation)
        {
            UpdateStatusesForSide(playerSlots, playerUnitBySlot, simulation.Time);
            UpdateStatusesForSide(enemySlots, enemyUnitBySlot, simulation.Time);
        }

        private void UpdateStatusesForSide(UnitSlotView[] views, BattleUnit[] unitsBySlot, float time)
        {
            for (int i = 0; i < views.Length; i++)
            {
                BattleUnit unit = i < unitsBySlot.Length ? unitsBySlot[i] : null;
                if (unit == null)
                {
                    continue;
                }

                string badge = "";
                Sprite statusSprite = null;
                Color statusColor = Color.white;
                StunEffect stun = unit.GetActiveStatus<StunEffect>(time);
                PoisonEffect poison = unit.GetActiveStatus<PoisonEffect>(time);
                CloneEffect cloneEffect = unit.GetActiveStatus<CloneEffect>(time);
                if (stun != null && stun.Definition != null)
                {
                    statusSprite = stun.Definition.Icon;
                    statusColor = stun.Definition.IconColor;
                }
                else if (poison != null && poison.Definition != null)
                {
                    statusSprite = poison.Definition.Icon;
                    statusColor = poison.Definition.IconColor;
                }
                else if (cloneEffect != null && cloneEffect.Definition != null)
                {
                    statusSprite = cloneEffect.Definition.Icon;
                    statusColor = cloneEffect.Definition.IconColor;
                }

                views[i].SetBadge(badge);
                views[i].SetStatusIcon(statusSprite, statusColor);
                views[i].SetHoverStatus(stun != null && stun.Definition != null
                    ? stun.Definition
                    : poison != null && poison.Definition != null
                        ? poison.Definition
                        : cloneEffect != null ? cloneEffect.Definition : null);
            }
        }

        private static BattleUnit FindUnit(IReadOnlyList<BattleUnit> units, int slot)
        {
            for (int i = 0; i < units.Count; i++)
            {
                if (units[i].Slot == slot)
                {
                    return units[i];
                }
            }

            return null;
        }

        private static bool IsAcquisitionModalOpen(AcquisitionPhase phase)
        {
            return phase == AcquisitionPhase.Offering || phase == AcquisitionPhase.ChoosingReplacement;
        }


    }
}
