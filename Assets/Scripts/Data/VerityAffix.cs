using UnityEngine;

namespace Verity.Data
{
    [CreateAssetMenu(menuName = "Verity/Affix", fileName = "VerityAffix")]
    public sealed class VerityAffix : ScriptableObject, IRouletteWeighted
    {
        [SerializeField] private string id;
        [SerializeField] private string displayName;
        [TextArea] [SerializeField] private string description;
        [SerializeField] private int hpFlat;
        [SerializeField] private float hpMultiplier = 1f;
        [SerializeField] private int attackFlat;
        [SerializeField] private float attackMultiplier = 1f;
        [SerializeField] private float attackIntervalMultiplier = 1f;
        [Min(0)] [SerializeField] private int rouletteWeight = 1;

        public string Id => string.IsNullOrWhiteSpace(id) ? name : id;
        public string DisplayName => string.IsNullOrWhiteSpace(displayName) ? name : displayName;
        public string Description => description ?? string.Empty;
        public int HpFlat => hpFlat;
        public float HpMultiplier => Mathf.Max(0f, hpMultiplier);
        public int AttackFlat => attackFlat;
        public float AttackMultiplier => Mathf.Max(0f, attackMultiplier);
        public float AttackIntervalMultiplier => Mathf.Max(0f, attackIntervalMultiplier);
        public int RouletteWeight => Mathf.Max(0, rouletteWeight);

        private void OnValidate()
        {
            hpMultiplier = Mathf.Max(0f, hpMultiplier);
            attackMultiplier = Mathf.Max(0f, attackMultiplier);
            attackIntervalMultiplier = Mathf.Max(0f, attackIntervalMultiplier);
            rouletteWeight = Mathf.Max(0, rouletteWeight);
            if (string.IsNullOrWhiteSpace(id)) id = name;
            if (string.IsNullOrWhiteSpace(displayName)) displayName = name;
        }
    }
}
