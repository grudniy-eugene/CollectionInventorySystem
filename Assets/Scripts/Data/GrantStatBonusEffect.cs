using UnityEngine;

namespace Azulon.Collection
{
    [CreateAssetMenu(fileName = "Effect_GrantStatBonus", menuName = "Azulon/Effects/Grant Stat Bonus", order = 10)]
    public sealed class GrantStatBonusEffect : SetRewardEffect
    {
        [SerializeField] private RewardStatType _statType = RewardStatType.Power;
        [SerializeField] private float _amountMultiplier = 1f;
        [Tooltip("0 = permanent bonus. >0 = temporary bonus in seconds.")]
        [SerializeField] private float _durationSeconds = 0f;
        [SerializeField] private bool _allowStack = false;
        [SerializeField] private int _maxStacks = 1;

        public override void Apply(SetCompletionContext context)
        {
            int amount = ComputeAmount(context.Set.RewardAmount);
            MainApp.Instance.PlayerProgress.TryApplyStatBonus(
                context.Set.Id,
                _statType,
                amount,
                _durationSeconds,
                _allowStack,
                _maxStacks);
        }

        public override string GetUnlockedLabel(int baseAmount)
        {
            int amount = ComputeAmount(baseAmount);
            string label = $"+{amount} {_statType}";
            if (_durationSeconds > 0f)
            {
                label += $" for {_durationSeconds:0.#}s";
            }

            if (_allowStack && _maxStacks > 1)
            {
                label += $" (stack {_maxStacks})";
            }

            return label + " unlocked";
        }

        private int ComputeAmount(int baseAmount)
        {
            float scaled = baseAmount * Mathf.Max(0f, _amountMultiplier);
            return Mathf.Max(0, Mathf.RoundToInt(scaled));
        }
    }
}
