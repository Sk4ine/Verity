using UnityEngine;

namespace Verity.Data
{
    [CreateAssetMenu(menuName = "Verity/Verity Definition", fileName = "VerityDefinition")]
    public sealed class VerityDefinition : ScriptableObject, IRouletteWeighted
    {
        [SerializeField] private string id;
        [SerializeField] private string displayName;
        [TextArea] [SerializeField] private string description;
        [SerializeField] private Color color = Color.yellow;
        [SerializeField] private Sprite icon;
        [Min(1)] [SerializeField] private int maxHp = 10;
        [Min(0)] [SerializeField] private int attack = 1;
        [Min(0.05f)] [SerializeField] private float attackInterval = 1f;
        [Min(0)] [SerializeField] private int rouletteWeight = 1;
        [SerializeField] private VerityAbility ability;
        [SerializeField] private float hpGrowthPerLevel = 0.15f;
        [SerializeField] private float attackGrowthPerLevel = 0.1f;

        public string Id => string.IsNullOrWhiteSpace(id) ? name : id;
        public string DisplayName => string.IsNullOrWhiteSpace(displayName) ? name : displayName;
        public string Description => description ?? string.Empty;
        public Color Color => color;
        public Sprite Icon => icon;
        public int MaxHp => Mathf.Max(1, maxHp);
        public int Attack => Mathf.Max(0, attack);
        public float AttackInterval => Mathf.Max(0.05f, attackInterval);
        public int RouletteWeight => Mathf.Max(0, rouletteWeight);
        public VerityAbility Ability => ability;
        public float HpGrowthPerLevel => Mathf.Max(0f, hpGrowthPerLevel);
        public float AttackGrowthPerLevel => Mathf.Max(0f, attackGrowthPerLevel);

        private void OnValidate()
        {
            if (maxHp < 1) maxHp = 1;
            if (attack < 0) attack = 0;
            if (attackInterval < 0.05f) attackInterval = 0.05f;
            if (rouletteWeight < 0) rouletteWeight = 0;
            if (hpGrowthPerLevel < 0f) hpGrowthPerLevel = 0f;
            if (attackGrowthPerLevel < 0f) attackGrowthPerLevel = 0f;
            if (string.IsNullOrWhiteSpace(id)) id = name;
            if (string.IsNullOrWhiteSpace(displayName)) displayName = name;
        }
    }
}
