using System.Collections.Generic;
using UnityEngine;

namespace Azulon.Collection
{
    public sealed class PlayerProgress
    {
        private sealed class ActiveStatBonus
        {
            public string SourceId;
            public RewardStatType StatType;
            public int Amount;
            public float RemainingSeconds;
            public bool IsPermanent;
        }

        private readonly List<ActiveStatBonus> _activeBonuses = new List<ActiveStatBonus>();

        public int BonusPower => SumBonus(RewardStatType.Power);
        public int BonusHealth => SumBonus(RewardStatType.Health);

        public int TotalPower(InventoryService inventoryService)
        {
            return inventoryService.OwnedPower + BonusPower;
        }

        public bool TryApplyStatBonus(
            string sourceId,
            RewardStatType statType,
            int amount,
            float durationSeconds,
            bool allowStack,
            int maxStacks)
        {
            if (amount <= 0 || string.IsNullOrEmpty(sourceId))
            {
                return false;
            }

            int stackCount = CountStacks(sourceId, statType);
            int stackLimit = Mathf.Max(1, maxStacks);

            if (!allowStack)
            {
                if (stackCount > 0)
                {
                    return false;
                }
            }
            else if (stackCount >= stackLimit)
            {
                return false;
            }

            bool permanent = durationSeconds <= 0f;
            _activeBonuses.Add(new ActiveStatBonus
            {
                SourceId = sourceId,
                StatType = statType,
                Amount = amount,
                RemainingSeconds = permanent ? 0f : durationSeconds,
                IsPermanent = permanent
            });
            return true;
        }

        public bool Tick(float deltaTime)
        {
            if (deltaTime <= 0f || _activeBonuses.Count == 0)
            {
                return false;
            }

            bool changed = false;
            for (int i = _activeBonuses.Count - 1; i >= 0; i--)
            {
                ActiveStatBonus bonus = _activeBonuses[i];
                if (bonus.IsPermanent)
                {
                    continue;
                }

                bonus.RemainingSeconds -= deltaTime;
                if (bonus.RemainingSeconds > 0f)
                {
                    continue;
                }

                _activeBonuses.RemoveAt(i);
                changed = true;
            }

            return changed;
        }

        private int CountStacks(string sourceId, RewardStatType statType)
        {
            int count = 0;
            for (int i = 0; i < _activeBonuses.Count; i++)
            {
                ActiveStatBonus bonus = _activeBonuses[i];
                if (bonus.SourceId == sourceId && bonus.StatType == statType)
                {
                    count++;
                }
            }

            return count;
        }

        private int SumBonus(RewardStatType statType)
        {
            int total = 0;
            for (int i = 0; i < _activeBonuses.Count; i++)
            {
                ActiveStatBonus bonus = _activeBonuses[i];
                if (bonus.StatType == statType)
                {
                    total += bonus.Amount;
                }
            }

            return total;
        }
    }
}
