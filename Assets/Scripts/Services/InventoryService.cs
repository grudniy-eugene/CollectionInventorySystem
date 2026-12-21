using System.Collections.Generic;

namespace Azulon.Collection
{
    public sealed class InventoryService
    {
        private readonly HashSet<string> _ownedItemIds = new HashSet<string>();
        private readonly ItemCatalog _itemCatalog;
        private readonly GameEvents _gameEventBus;

        public InventoryService(ItemCatalog itemCatalog, GameEvents gameEventBus)
        {
            _itemCatalog = itemCatalog;
            _gameEventBus = gameEventBus;
        }

        public int OwnedCount => _ownedItemIds.Count;

        public int OwnedPower
        {
            get
            {
                int total = 0;
                foreach (string id in _ownedItemIds)
                {
                    if (_itemCatalog.TryGetItem(id, out ItemDefinition item))
                    {
                        total += item.Power;
                    }
                }

                return total;
            }
        }

        public bool Owns(ItemDefinition item)
        {
            return item != null && Owns(item.Id);
        }

        public bool Owns(string itemId)
        {
            return !string.IsNullOrEmpty(itemId) && _ownedItemIds.Contains(itemId);
        }

        public bool CanAcquire(ItemDefinition item)
        {
            return item != null && !Owns(item);
        }

        public bool TryAcquire(ItemDefinition item)
        {
            if (!CanAcquire(item))
            {
                return false;
            }

            _ownedItemIds.Add(item.Id);
            _gameEventBus.RaiseItemAcquired(item);
            _gameEventBus.RaiseProgressChanged();
            return true;
        }

        public bool TryDestroy(ItemDefinition item)
        {
            if (item == null || !_ownedItemIds.Remove(item.Id))
            {
                return false;
            }

            _gameEventBus.RaiseItemDestroyed(item);
            _gameEventBus.RaiseProgressChanged();
            return true;
        }

        public IEnumerable<ItemDefinition> GetOwnedItems()
        {
            IReadOnlyList<ItemDefinition> items = _itemCatalog.Items;
            for (int i = 0; i < items.Count; i++)
            {
                ItemDefinition item = items[i];
                if (item != null && Owns(item))
                {
                    yield return item;
                }
            }
        }
    }
}
