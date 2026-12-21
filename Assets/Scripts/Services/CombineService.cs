using System;

namespace Azulon.Collection
{
    public readonly struct CombineOutcome
    {
        public bool Success { get; }
        public string Message { get; }
        public ItemSetDefinition CompletedSet { get; }
        public UnityEngine.Color AccentColor { get; }

        public CombineOutcome(bool success, string message, ItemSetDefinition completedSet, UnityEngine.Color accentColor)
        {
            Success = success;
            Message = message;
            CompletedSet = completedSet;
            AccentColor = accentColor;
        }
    }

    public sealed class CombineService
    {
        public const int SlotCount = 3;
        private const float CombineDurationSeconds = 2.2f;

        private readonly SetProgressService _setProgressService;
        private readonly InventoryService _inventoryService;
        private readonly ItemDefinition[] _slotItems = new ItemDefinition[SlotCount];

        private bool _isCombining;
        private float _combineElapsed;

        public event Action<CombineOutcome> CombineFinished;

        public bool IsCombining => _isCombining;
        public float Progress01 =>
            !_isCombining ? 0f : UnityEngine.Mathf.Clamp01(_combineElapsed / CombineDurationSeconds);

        public CombineService(SetProgressService setProgressService, InventoryService inventoryService)
        {
            _setProgressService = setProgressService;
            _inventoryService = inventoryService;
        }

        public ItemDefinition GetSlotItem(int slotIndex)
        {
            return _slotItems[slotIndex];
        }

        public bool IsStaged(ItemDefinition item)
        {
            return IndexOf(item) >= 0;
        }

        public bool TryPlaceItemAt(int slotIndex, ItemDefinition item)
        {
            if (_isCombining || item == null || slotIndex < 0 || slotIndex >= SlotCount)
            {
                return false;
            }

            if (_slotItems[slotIndex] != null)
            {
                return false;
            }

            int currentIndex = IndexOf(item);
            if (currentIndex >= 0)
            {
                _slotItems[currentIndex] = null;
            }

            _slotItems[slotIndex] = item;
            return true;
        }

        public bool TryClearSlot(int slotIndex)
        {
            if (_isCombining || slotIndex < 0 || slotIndex >= SlotCount)
            {
                return false;
            }

            if (_slotItems[slotIndex] == null)
            {
                return false;
            }

            _slotItems[slotIndex] = null;
            return true;
        }

        public int IndexOf(ItemDefinition item)
        {
            if (item == null)
            {
                return -1;
            }

            for (int i = 0; i < SlotCount; i++)
            {
                if (_slotItems[i] == item)
                {
                    return i;
                }
            }

            return -1;
        }

        public bool CanStartCombine()
        {
            if (_isCombining)
            {
                return false;
            }

            for (int i = 0; i < SlotCount; i++)
            {
                if (_slotItems[i] == null)
                {
                    return false;
                }
            }

            return true;
        }

        public bool TryStartCombine()
        {
            if (!CanStartCombine())
            {
                return false;
            }

            _isCombining = true;
            _combineElapsed = 0f;
            return true;
        }

        public void Tick(float deltaTime)
        {
            if (!_isCombining)
            {
                return;
            }

            _combineElapsed += deltaTime;
            if (_combineElapsed < CombineDurationSeconds)
            {
                return;
            }

            _isCombining = false;
            _combineElapsed = CombineDurationSeconds;
            ResolveCombine();
        }

        private void ResolveCombine()
        {
            CombineOutcome outcome = EvaluateSlots();
            if (outcome.Success)
            {
                if (_setProgressService.TryCompleteSet(outcome.CompletedSet))
                {
                    ConsumeStagedItems();
                }
            }

            ClearSlots();
            CombineFinished?.Invoke(outcome);
        }

        private void ConsumeStagedItems()
        {
            for (int i = 0; i < SlotCount; i++)
            {
                _inventoryService.TryDestroy(_slotItems[i]);
            }
        }

        private void ClearSlots()
        {
            for (int i = 0; i < SlotCount; i++)
            {
                _slotItems[i] = null;
            }
        }

        private CombineOutcome EvaluateSlots()
        {
            ItemDefinition first = _slotItems[0];
            if (first.ItemSet == null)
            {
                return Fail("Combine failed: relics do not form a set.");
            }

            ItemSetDefinition targetSet = first.ItemSet;
            for (int i = 1; i < SlotCount; i++)
            {
                if (_slotItems[i].ItemSet != targetSet)
                {
                    return Fail("Combine failed: relics must be from the same set.");
                }
            }

            if (_setProgressService.IsSetComplete(targetSet))
            {
                return Fail($"Combine failed: {targetSet.DisplayName} is already complete.");
            }

            if (!ContainsExactRequiredItems(targetSet))
            {
                return Fail("Combine failed: these relics do not match a complete set.");
            }

            return new CombineOutcome(
                true,
                $"Set Complete: {targetSet.DisplayName}!\n{targetSet.RewardDescription}",
                targetSet,
                targetSet.AccentColor);
        }

        private bool ContainsExactRequiredItems(ItemSetDefinition set)
        {
            if (set.RequiredCount != SlotCount)
            {
                return false;
            }

            for (int requiredIndex = 0; requiredIndex < set.RequiredItems.Count; requiredIndex++)
            {
                ItemDefinition required = set.RequiredItems[requiredIndex];
                if (required == null)
                {
                    return false;
                }

                bool found = false;
                for (int slotIndex = 0; slotIndex < SlotCount; slotIndex++)
                {
                    if (_slotItems[slotIndex] == required)
                    {
                        found = true;
                        break;
                    }
                }

                if (!found)
                {
                    return false;
                }
            }

            return true;
        }

        private static CombineOutcome Fail(string message)
        {
            return new CombineOutcome(false, message, null, new UnityEngine.Color(0.9f, 0.35f, 0.35f));
        }
    }
}
