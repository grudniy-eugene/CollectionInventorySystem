using System.Collections.Generic;
using UnityEngine;

namespace Azulon.Collection
{
    public readonly struct SetProgressSnapshot
    {
        public ItemSetDefinition Set { get; }
        public int OwnedCount { get; }
        public int RequiredCount { get; }
        public bool IsComplete { get; }
        public bool IsReadyToCombine { get; }

        public SetProgressSnapshot(
            ItemSetDefinition set,
            int ownedCount,
            int requiredCount,
            bool isComplete,
            bool isReadyToCombine)
        {
            Set = set;
            OwnedCount = ownedCount;
            RequiredCount = requiredCount;
            IsComplete = isComplete;
            IsReadyToCombine = isReadyToCombine;
        }
    }

    public sealed class SetProgressService
    {
        private readonly ItemCatalog _itemCatalog;
        private readonly InventoryService _inventoryService;
        private readonly GameEvents _gameEventBus;
        private readonly HashSet<string> _completedSetIds = new HashSet<string>();

        public SetProgressService(
            ItemCatalog itemCatalog,
            InventoryService inventoryService,
            GameEvents gameEventBus)
        {
            _itemCatalog = itemCatalog;
            _inventoryService = inventoryService;
            _gameEventBus = gameEventBus;
            _gameEventBus.ItemAcquired += OnItemAcquired;
            _gameEventBus.ItemDestroyed += OnItemDestroyed;
        }

        public void Dispose()
        {
            _gameEventBus.ItemAcquired -= OnItemAcquired;
            _gameEventBus.ItemDestroyed -= OnItemDestroyed;
        }

        public bool IsSetComplete(ItemSetDefinition set)
        {
            return set != null && _completedSetIds.Contains(set.Id);
        }

        public bool TryCompleteSet(ItemSetDefinition set)
        {
            if (set == null || _completedSetIds.Contains(set.Id))
            {
                return false;
            }

            if (!HasAllRequiredItems(set))
            {
                return false;
            }

            _completedSetIds.Add(set.Id);
            ApplyReward(set);
            _gameEventBus.RaiseSetCompleted(set);
            _gameEventBus.RaiseProgressChanged();
            _gameEventBus.RaiseSetProgressChanged(set, set.RequiredCount, set.RequiredCount);
            return true;
        }

        public IEnumerable<SetProgressSnapshot> GetAllProgress()
        {
            IReadOnlyList<ItemSetDefinition> sets = _itemCatalog.Sets;
            for (int i = 0; i < sets.Count; i++)
            {
                ItemSetDefinition set = sets[i];
                if (set == null)
                {
                    continue;
                }

                yield return BuildSnapshot(set);
            }
        }

        private void OnItemAcquired(ItemDefinition _)
        {
            RefreshProgressOnly();
        }

        private void OnItemDestroyed(ItemDefinition _)
        {
            RefreshProgressOnly();
        }

        private void RefreshProgressOnly()
        {
            IReadOnlyList<ItemSetDefinition> sets = _itemCatalog.Sets;
            for (int i = 0; i < sets.Count; i++)
            {
                ItemSetDefinition set = sets[i];
                if (set == null)
                {
                    continue;
                }

                SetProgressSnapshot snapshot = BuildSnapshot(set);
                _gameEventBus.RaiseSetProgressChanged(set, snapshot.OwnedCount, snapshot.RequiredCount);
            }
        }

        private void ApplyReward(ItemSetDefinition set)
        {
            if (set.RewardEffect == null)
            {
                Debug.LogWarning($"[SetProgressService] Set '{set.DisplayName}' has no reward effect.");
                return;
            }

            set.RewardEffect.Apply(new SetCompletionContext(set));
        }

        private bool HasAllRequiredItems(ItemSetDefinition set)
        {
            IReadOnlyList<ItemDefinition> requiredItems = set.RequiredItems;
            for (int i = 0; i < requiredItems.Count; i++)
            {
                ItemDefinition item = requiredItems[i];
                if (item == null || !_inventoryService.Owns(item))
                {
                    return false;
                }
            }

            return set.RequiredCount > 0;
        }

        private SetProgressSnapshot BuildSnapshot(ItemSetDefinition set)
        {
            int required = set.RequiredCount;
            int owned = 0;
            IReadOnlyList<ItemDefinition> requiredItems = set.RequiredItems;

            for (int i = 0; i < requiredItems.Count; i++)
            {
                ItemDefinition item = requiredItems[i];
                if (item != null && _inventoryService.Owns(item))
                {
                    owned++;
                }
            }

            bool isComplete = _completedSetIds.Contains(set.Id);
            bool isReady = !isComplete && required > 0 && owned >= required;
            return new SetProgressSnapshot(set, owned, required, isComplete, isReady);
        }
    }
}
