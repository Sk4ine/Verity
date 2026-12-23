using UnityEngine;
using Verity.Core;

namespace Verity.Data
{
    public abstract class StatusEffect : ScriptableObject
    {
        [SerializeField] private string id;
        [SerializeField] private string displayName;
        [TextArea] [SerializeField] private string description;
        [SerializeField] private Sprite icon;
        [SerializeField] private Color iconColor = Color.white;

        public string Id => string.IsNullOrWhiteSpace(id) ? name : id;
        public string DisplayName => string.IsNullOrWhiteSpace(displayName) ? name : displayName;
        public string Description => description ?? string.Empty;
        public Sprite Icon => icon;
        public Color IconColor => iconColor;

        public abstract ActiveStatusEffect CreateRuntime(BattleUnit source, float startTime, float duration, int damagePerSecond);

        protected virtual void OnValidate()
        {
            if (string.IsNullOrWhiteSpace(id)) id = name;
            if (string.IsNullOrWhiteSpace(displayName)) displayName = name;
        }
    }
}
