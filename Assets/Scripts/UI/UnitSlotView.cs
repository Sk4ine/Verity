using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Verity.Core;
using Verity.Data;

namespace Verity.UI
{
    public sealed class UnitSlotView : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        [SerializeField] private Image background;
        [SerializeField] private VerityTooltipView tooltipView;
        [SerializeField] private Outline outline;
        [SerializeField] private Image portrait;
        [SerializeField] private TMP_Text attackText;
        [SerializeField] private GameObject attackInfo;
        [SerializeField] private RectTransform hpBarRoot;
        [SerializeField] private Image hpFill;
        [SerializeField] private TMP_Text hpText;
        [SerializeField] private GameObject hpIcon;
        [SerializeField] private Image emptyIcon;
        [SerializeField] private GameObject affixIndicator;
        [SerializeField] private Image statusIcon;
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private Button button;
        [SerializeField] private Color hpFillColor = Color.green;
        [SerializeField] private Color filledColor = new Color(39f / 255f, 31f / 255f, 56f / 255f);
        [SerializeField] private Color emptyColor = new Color(31f / 255f, 25f / 255f, 44f / 255f);
        [SerializeField] private Color defaultBorderColor = new Color(65f / 255f, 53f / 255f, 89f / 255f);
        [SerializeField] private Color selectedBorderColor = new Color(1f, 217f / 255f, 61f / 255f);
        [SerializeField] private Color assignedBorderColor = new Color(90f / 255f, 216f / 255f, 122f / 255f);
        [SerializeField] private Color dragHighlightColor = new Color(1f, 217f / 255f, 61f / 255f);
        [SerializeField] private int slotIndex;

        private VerityDefinition hoverDefinition;
        private VerityAffix hoverAffix;
        private StatusEffect hoverStatus;
        private int hoverHp;
        private int hoverMaxHp;
        private int hoverAttack;
        private int hoverLevel = 1;
        private float hoverAttackInterval;

        public RectTransform Root => (RectTransform)transform;
        public int SlotIndex => slotIndex;
        public VerityDefinition HoverDefinition => hoverDefinition;
        public VerityAffix HoverAffix => hoverAffix;
        public StatusEffect HoverStatus => hoverStatus;
        public int HoverLevel => hoverLevel;
        public int HoverHp => hoverHp;
        public int HoverMaxHp => hoverMaxHp;
        public int HoverAttack => hoverAttack;
        public float HoverAttackInterval => hoverAttackInterval;

        public event Action<int> Clicked;
        public event Action<UnitSlotView, Vector2> DragStarted;
        public event Action<UnitSlotView, Vector2> DragMoved;
        public event Action<UnitSlotView, Vector2> DragEnded;

        private bool suppressNextClick;
        private int lastShownHp = -1;
        private int lastShownMaxHp = -1;
        private bool lastDimmed;

        private void Awake()
        {
            if (canvasGroup == null)
            {
                canvasGroup = GetComponent<CanvasGroup>();
            }
        }

        public void SetSlotIndex(int index)
        {
            slotIndex = index;
        }

        public void SetTooltip(VerityTooltipView tooltip)
        {
            tooltipView = tooltip;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            suppressNextClick = false;
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (hoverDefinition == null || tooltipView == null)
            {
                return;
            }

            tooltipView.Show(this);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (tooltipView != null)
            {
                tooltipView.HideIfOwner(this);
            }
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            if (hoverDefinition == null)
            {
                return;
            }

            DragStarted?.Invoke(this, eventData.position);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (hoverDefinition == null)
            {
                return;
            }

            DragMoved?.Invoke(this, eventData.position);
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            if (hoverDefinition == null || DragEnded == null)
            {
                return;
            }

            suppressNextClick = true;
            DragEnded.Invoke(this, eventData.position);
        }

        public void ShowEmpty()
        {
            background.color = emptyColor;
            SetOutline(defaultBorderColor);
            portrait.enabled = false;
            portrait.sprite = null;
            HideAttackDisplay();
            hpBarRoot.gameObject.SetActive(false);
            if (hpText != null)
            {
                hpText.gameObject.SetActive(false);
            }

            if (hpIcon != null)
            {
                hpIcon.gameObject.SetActive(false);
            }

            lastShownHp = -1;
            lastShownMaxHp = -1;
            if (emptyIcon != null)
            {
                emptyIcon.gameObject.SetActive(true);
            }
            SetDimmed(false);

            hoverDefinition = null;
            hoverAffix = null;
            SetHoverStatus(null);
            hoverLevel = 1;
            SetAffixIndicator(false);
            SetStatusIcon(null, Color.white);
            hoverAttack = 0;
            hoverAttackInterval = 0f;
            if (tooltipView != null)
            {
                tooltipView.HideIfOwner(this);
            }
        }

        public void ShowInstance(VerityInstance instance)
        {
            if (instance == null || instance.Definition == null)
            {
                ShowEmpty();
                return;
            }

            ShowFilled(instance.Definition, instance.Affix, instance.Level, instance.MaxHp, instance.MaxHp,
                instance.Attack, instance.AttackInterval, false);
        }

        public void ShowBattleUnit(BattleUnit unit)
        {
            if (unit == null)
            {
                ShowEmpty();
                return;
            }

            ShowFilled(unit.Definition, unit.Affix, unit.Level, unit.Hp, unit.MaxHp,
                unit.Attack, unit.AttackInterval, !unit.IsAlive);
        }

        public void UpdateBattleHp(BattleUnit unit)
        {
            if (unit == null)
            {
                return;
            }

            SetHp(unit.Hp, unit.MaxHp);
            SetDimmed(!unit.IsAlive);
            SetHoverInfo(unit.Definition, unit.Affix, unit.Level, unit.Hp, unit.MaxHp, unit.Attack, unit.AttackInterval);
        }

        private void ShowFilled(
            VerityDefinition definition,
            VerityAffix affix,
            int level,
            int hp,
            int maxHp,
            int attack,
            float attackInterval,
            bool dimmed)
        {
            background.color = filledColor;
            portrait.enabled = true;
            portrait.sprite = definition.Icon;
            SetAttackDisplay(attack);
            hpBarRoot.gameObject.SetActive(true);
            SetHp(hp, maxHp);
            if (emptyIcon != null)
            {
                emptyIcon.gameObject.SetActive(false);
            }
            SetDimmed(dimmed);
            SetHoverInfo(definition, affix, level, hp, maxHp, attack, attackInterval);
        }

        private void SetHoverInfo(
            VerityDefinition definition,
            VerityAffix affix,
            int level,
            int hp,
            int maxHp,
            int attack,
            float attackInterval)
        {
            hoverDefinition = definition;
            hoverAffix = affix;
            SetHoverStatus(null);
            hoverLevel = level;
            SetAffixIndicator(affix != null);
            SetStatusIcon(null, Color.white);
            hoverHp = hp;
            hoverMaxHp = maxHp;
            hoverAttack = attack;
            hoverAttackInterval = attackInterval;
            RefreshTooltip();
        }

        private void SetAttackDisplay(int attack)
        {
            if (attackText != null)
            {
                attackText.gameObject.SetActive(true);
                attackText.text = attack.ToString();
            }

            if (attackInfo != null)
            {
                attackInfo.SetActive(true);
            }
        }

        private void HideAttackDisplay()
        {
            if (attackText != null)
            {
                attackText.gameObject.SetActive(false);
            }

            if (attackInfo != null)
            {
                attackInfo.SetActive(false);
            }
        }

        public void SetHp(int hp, int maxHp)
        {
            if (hp < 0)
            {
                hp = 0;
            }

            if (hp == lastShownHp && maxHp == lastShownMaxHp)
            {
                return;
            }

            lastShownHp = hp;
            lastShownMaxHp = maxHp;
            float fraction = maxHp > 0 ? Mathf.Clamp01((float)hp / maxHp) : 0f;
            hpFill.rectTransform.anchorMax = new Vector2(fraction, 1f);
            hpFill.color = hpFillColor;
            if (hpText != null)
            {
                hpText.gameObject.SetActive(true);
                hpText.text = hp.ToString();
            }

            if (hpIcon != null)
            {
                hpIcon.gameObject.SetActive(true);
            }
        }

        public void SetHpColor(Color color)
        {
            hpFillColor = color;
            hpFill.color = color;
            lastShownHp = -1;
        }

        public void SetAffixIndicator(bool hasAffix)
        {
            if (affixIndicator != null && affixIndicator.activeSelf != hasAffix)
            {
                affixIndicator.SetActive(hasAffix);
            }
        }

        public void SetHoverStatus(StatusEffect definition)
        {
            hoverStatus = definition;
        }

        public void SetStatusIcon(Sprite sprite, Color color)
        {
            if (statusIcon == null)
            {
                return;
            }

            bool show = sprite != null;
            if (statusIcon.sprite == sprite && statusIcon.color == color && statusIcon.gameObject.activeSelf == show)
            {
                return;
            }

            statusIcon.sprite = sprite;
            statusIcon.color = color;
            statusIcon.gameObject.SetActive(show);
        }

        public Color OutlineColor => outline != null ? outline.effectColor : Color.white;

        public void SetBorderDefault()
        {
            SetOutline(defaultBorderColor);
        }

        public void SetBorderSelected()
        {
            SetOutline(selectedBorderColor);
        }

        public void SetBorderAssigned()
        {
            SetOutline(assignedBorderColor);
        }

        public void SetBorderDragHighlight()
        {
            SetOutline(dragHighlightColor);
        }

        public void SetOutline(Color color)
        {
            if (outline != null)
            {
                outline.effectColor = color;
            }
        }

        public void SetInteractable(bool interactable)
        {
            if (button != null)
            {
                button.interactable = interactable;
            }
        }

        public void SetDimmed(bool dimmed)
        {
            if (dimmed == lastDimmed)
            {
                return;
            }

            lastDimmed = dimmed;
            if (canvasGroup != null)
            {
                canvasGroup.alpha = dimmed ? 0.35f : 1f;
            }
        }

        public void RaiseClicked()
        {
            if (suppressNextClick)
            {
                suppressNextClick = false;
                return;
            }

            Clicked?.Invoke(slotIndex);
        }

        private void RefreshTooltip()
        {
            if (tooltipView != null)
            {
                tooltipView.RefreshIfOwner(this);
            }
        }
    }
}
