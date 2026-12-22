using System;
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
        [SerializeField] private Text attackText;
        [SerializeField] private GameObject attackInfo;
        [SerializeField] private RectTransform hpBarRoot;
        [SerializeField] private Image hpFill;
        [SerializeField] private Text emptyText;
        [SerializeField] private Text badgeText;
        [SerializeField] private GameObject affixIndicator;
        [SerializeField] private Image statusIcon;
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private Button button;
        [SerializeField] private Color hpFillColor = Color.green;
        [SerializeField] private Color filledColor = new Color(39f / 255f, 31f / 255f, 56f / 255f);
        [SerializeField] private Color emptyColor = new Color(31f / 255f, 25f / 255f, 44f / 255f);
        [SerializeField] private Color defaultBorderColor = new Color(65f / 255f, 53f / 255f, 89f / 255f);
        [SerializeField] private int slotIndex;

        private VerityDefinition hoverDefinition;
        private VerityAffix hoverAffix;
        private int hoverHp;
        private int hoverMaxHp;
        private int hoverAttack;
        private int hoverLevel = 1;
        private float hoverAttackInterval;

        public RectTransform Root => (RectTransform)transform;
        public Button Button => button;
        public int SlotIndex => slotIndex;
        public VerityDefinition HoverDefinition => hoverDefinition;
        public VerityAffix HoverAffix => hoverAffix;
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

        public void ShowEmpty(string label)
        {
            background.color = emptyColor;
            SetOutline(defaultBorderColor);
            portrait.enabled = false;
            portrait.sprite = null;
            HideAttackDisplay();
            hpBarRoot.gameObject.SetActive(false);
            emptyText.gameObject.SetActive(true);
            emptyText.text = string.IsNullOrEmpty(label) ? "ПУСТО" : label;
            badgeText.text = string.Empty;
            SetDimmed(false);

            hoverDefinition = null;
            hoverAffix = null;
            hoverLevel = 1;
            SetAffixIndicator(false);
            SetStatusIcon(null);
            hoverAttack = 0;
            hoverAttackInterval = 0f;
            if (tooltipView != null)
            {
                tooltipView.HideIfOwner(this);
            }
        }

        public void ShowInstance(VerityInstance instance, string badge = "")
        {
            if (instance == null || instance.Definition == null)
            {
                ShowEmpty("ПУСТО");
                return;
            }

            background.color = filledColor;
            portrait.enabled = true;
            portrait.sprite = instance.Definition.Icon;
            SetAttackDisplay(instance.Attack);
            hpBarRoot.gameObject.SetActive(true);
            SetHp(instance.MaxHp, instance.MaxHp);
            emptyText.gameObject.SetActive(false);
            badgeText.text = badge ?? string.Empty;
            SetDimmed(false);

            hoverDefinition = instance.Definition;
            hoverAffix = instance.Affix;
            hoverLevel = instance.Level;
            SetAffixIndicator(hoverAffix != null);
            SetStatusIcon(null);
            hoverHp = instance.MaxHp;
            hoverMaxHp = instance.MaxHp;
            hoverAttack = instance.Attack;
            hoverAttackInterval = instance.AttackInterval;
            RefreshTooltip();
        }

        public void ShowBattleUnit(BattleUnit unit, string badge = "")
        {
            if (unit == null)
            {
                ShowEmpty("ПУСТО");
                return;
            }

            background.color = filledColor;
            portrait.enabled = true;
            portrait.sprite = unit.Definition.Icon;
            SetAttackDisplay(unit.Attack);
            hpBarRoot.gameObject.SetActive(true);
            SetHp(unit.Hp, unit.MaxHp);
            emptyText.gameObject.SetActive(false);
            badgeText.text = badge ?? string.Empty;
            SetDimmed(!unit.IsAlive);

            hoverDefinition = unit.Definition;
            hoverAffix = unit.Affix;
            hoverLevel = unit.Level;
            SetAffixIndicator(hoverAffix != null);
            SetStatusIcon(null);
            hoverHp = unit.Hp;
            hoverMaxHp = unit.MaxHp;
            hoverAttack = unit.Attack;
            hoverAttackInterval = unit.AttackInterval;
            RefreshTooltip();
        }

        public void UpdateBattleHp(BattleUnit unit)
        {
            if (unit == null)
            {
                return;
            }

            SetHp(unit.Hp, unit.MaxHp);
            SetDimmed(!unit.IsAlive);

            hoverDefinition = unit.Definition;
            hoverAffix = unit.Affix;
            hoverLevel = unit.Level;
            SetAffixIndicator(hoverAffix != null);
            SetStatusIcon(null);
            hoverHp = unit.Hp;
            hoverMaxHp = unit.MaxHp;
            hoverAttack = unit.Attack;
            hoverAttackInterval = unit.AttackInterval;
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

        public void SetStatusIcon(Sprite sprite)
        {
            if (statusIcon == null)
            {
                return;
            }

            if (statusIcon.sprite == sprite && statusIcon.enabled == (sprite != null))
            {
                return;
            }

            statusIcon.sprite = sprite;
            statusIcon.enabled = sprite != null;
        }

        public void SetBadge(string badge)
        {
            string value = badge ?? string.Empty;
            if (badgeText != null && badgeText.text == value)
            {
                return;
            }

            badgeText.text = value;
        }

        public Color OutlineColor => outline != null ? outline.effectColor : Color.white;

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
