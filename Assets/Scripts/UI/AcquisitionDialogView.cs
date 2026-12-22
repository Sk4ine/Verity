using System;
using System.Globalization;
using UnityEngine;
using UnityEngine.UI;
using Verity.Core;
using Verity.Data;

namespace Verity.UI
{
    public sealed class AcquisitionDialogView : MonoBehaviour
    {
        [SerializeField] private RectTransform root;
        [SerializeField] private GameObject titleOfferingObject;
        [SerializeField] private GameObject titleReplacementObject;
        [SerializeField] private Image portrait;
        [SerializeField] private Text nameText;
        [SerializeField] private Text statsText;
        [SerializeField] private Text descriptionText;
        [SerializeField] private Text noteText;
        [SerializeField] private RectTransform replacementContainer;
        private UnitSlotView[] replacementSlots;
        [SerializeField] private RectTransform offeringButtonsRoot;
        [SerializeField] private RectTransform replacementButtonsRoot;
        [SerializeField] private VerityTooltipView tooltipView;
        [SerializeField] private Color accentColor = new Color(1f, 217f / 255f, 61f / 255f);
        [SerializeField] private Color mutedColor = new Color(169f / 255f, 155f / 255f, 196f / 255f);

        public event Action TakeClicked;
        public event Action LeaveClicked;
        public event Action CancelClicked;
        public event Action<int> ReplaceSlotClicked;

        private bool visibilityPending;
        private bool desiredVisible;
        private bool desiredReplaceMode;

        private void Awake()
        {
            UnitSlotView[] slots = EnsureReplacementSlots();
            for (int i = 0; i < slots.Length; i++)
            {
                if (slots[i] != null)
                {
                    slots[i].SetSlotIndex(i);
                    slots[i].SetTooltip(tooltipView);
                    slots[i].Clicked += slot => ReplaceSlotClicked?.Invoke(slot);
                }
            }
        }

        private UnitSlotView[] EnsureReplacementSlots()
        {
            if (replacementSlots == null)
            {
                replacementSlots = replacementContainer != null
                    ? replacementContainer.GetComponentsInChildren<UnitSlotView>(true)
                    : Array.Empty<UnitSlotView>();
                if (replacementSlots.Length != Roster.SlotCount)
                {
                    Debug.LogWarning("Verity: AcquisitionDialog replacement slots count " + replacementSlots.Length
                                     + " does not match roster slot count " + Roster.SlotCount + ".", this);
                }
            }

            return replacementSlots;
        }

        public void RaiseTakeClicked()
        {
            TakeClicked?.Invoke();
        }

        public void RaiseLeaveClicked()
        {
            LeaveClicked?.Invoke();
        }

        public void RaiseCancelClicked()
        {
            CancelClicked?.Invoke();
        }

        public void SetTooltipView(VerityTooltipView tooltip)
        {
            tooltipView = tooltip;
            UnitSlotView[] slots = EnsureReplacementSlots();
            for (int i = 0; i < slots.Length; i++)
            {
                if (slots[i] != null)
                {
                    slots[i].SetTooltip(tooltip);
                }
            }
        }

        public void Show(AcquisitionPhase phase, VerityInstance offer, Roster roster)
        {
            if (phase != AcquisitionPhase.Offering && phase != AcquisitionPhase.ChoosingReplacement)
            {
                Hide();
                return;
            }

            desiredVisible = true;
            visibilityPending = true;
            if (root != null && !root.gameObject.activeSelf)
            {
                root.gameObject.SetActive(true);
            }

            if (offer != null)
            {
                portrait.enabled = true;
                portrait.sprite = offer.Definition.Icon;
                nameText.text = offer.Level > 1
                    ? offer.Definition.DisplayName + " ур. " + offer.Level
                    : offer.Definition.DisplayName;
                statsText.text = FormatStats(offer);
                string offerDescription = offer.Definition.Description;
                if (offer.Affix != null)
                {
                    string affixLine = "Аффикс: " + offer.Affix.DisplayName;
                    if (!string.IsNullOrWhiteSpace(offer.Affix.Description))
                    {
                        affixLine += " — " + offer.Affix.Description;
                    }

                    offerDescription = string.IsNullOrEmpty(offerDescription) ? affixLine : offerDescription + "\n" + affixLine;
                }

                descriptionText.text = offerDescription;
            }

            bool replaceMode = phase == AcquisitionPhase.ChoosingReplacement;
            desiredReplaceMode = replaceMode;
            visibilityPending = true;

            if (titleOfferingObject != null)
            {
                titleOfferingObject.SetActive(!replaceMode);
            }

            if (titleReplacementObject != null)
            {
                titleReplacementObject.SetActive(replaceMode);
            }

            if (replaceMode)
            {
                noteText.text = offer != null
                    ? "Выберите в коллекции Верити, которого заменит " + offer.DisplayName + "."
                    : "Выберите Верити для замены.";
                noteText.color = accentColor;

                UnitSlotView[] slots = EnsureReplacementSlots();
                int count = Mathf.Min(slots.Length, Roster.SlotCount);
                for (int i = 0; i < count; i++)
                {
                    VerityInstance existing = roster.Get(i);
                    slots[i].ShowInstance(existing, "");
                    slots[i].SetBorderDefault();
                    slots[i].SetInteractable(true);
                }
            }
            else
            {
                noteText.text = roster.HasEmptySlot
                    ? "В коллекции есть свободный слот — Верити займёт его."
                    : "Все 7 слотов заняты. При взятии выберите, кого заменить.";
                noteText.color = roster.HasEmptySlot ? mutedColor : accentColor;
            }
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

            if (desiredVisible)
            {
                if (replacementContainer != null)
                {
                    replacementContainer.gameObject.SetActive(desiredReplaceMode);
                }

                if (offeringButtonsRoot != null)
                {
                    offeringButtonsRoot.gameObject.SetActive(!desiredReplaceMode);
                }

                if (replacementButtonsRoot != null)
                {
                    replacementButtonsRoot.gameObject.SetActive(desiredReplaceMode);
                }
            }
        }

        private static string FormatStats(VerityInstance instance)
        {
            return "HP " + instance.MaxHp + " | ATK " + instance.Attack + " | " + instance.AttackInterval.ToString("0.0", CultureInfo.InvariantCulture) + "s";
        }
    }
}
