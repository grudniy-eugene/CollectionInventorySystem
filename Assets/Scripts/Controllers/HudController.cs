using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Azulon.Collection
{
    public sealed class HudController : IGameController
    {
        private static readonly Color TabActiveColor = new Color(0.38f, 0.58f, 0.95f, 1f);
        private static readonly Color TabInactiveColor = new Color(0.14f, 0.2f, 0.3f, 1f);
        private static readonly Color TabActiveLabel = Color.white;
        private static readonly Color TabInactiveLabel = new Color(0.62f, 0.68f, 0.78f, 1f);

        private readonly ItemCatalog _itemCatalog;
        private readonly InventoryService _inventoryService;
        private readonly SetProgressService _setProgressService;
        private readonly CombineService _combineService;
        private readonly GameEvents _gameEventBus;

        private GameHudView _hudView;
        private GameObject _itemSlotPrefab;
        private GameObject _setProgressRowPrefab;
        private readonly List<ItemSlotView> _collectionSlotViews = new List<ItemSlotView>();
        private readonly List<ItemSlotView> _inventorySlotViews = new List<ItemSlotView>();
        private readonly List<SetProgressRowView> _setProgressRowViews = new List<SetProgressRowView>();
        private readonly ItemSlotView[] _combineSlotViews = new ItemSlotView[CombineService.SlotCount];
        private ItemDefinition _selectedCollectionItem;
        private ItemDefinition _selectedInventoryItem;
        private bool _isUiOpen;

        public HudController(
            ItemCatalog itemCatalog,
            InventoryService inventoryService,
            SetProgressService setProgressService,
            CombineService combineService,
            GameEvents gameEventBus)
        {
            _itemCatalog = itemCatalog;
            _inventoryService = inventoryService;
            _setProgressService = setProgressService;
            _combineService = combineService;
            _gameEventBus = gameEventBus;
        }

        public void Initialize()
        {
            GameObject hudPrefab = Resources.Load<GameObject>(ResourcePaths.GameHudPrefab);
            _itemSlotPrefab = Resources.Load<GameObject>(ResourcePaths.ItemSlotPrefab);
            _setProgressRowPrefab = Resources.Load<GameObject>(ResourcePaths.SetProgressRowPrefab);

            if (hudPrefab == null || _itemSlotPrefab == null || _setProgressRowPrefab == null)
            {
                Debug.LogError("[HudController] Missing Resources prefabs.");
                return;
            }

            GameObject hudInstance = Object.Instantiate(hudPrefab);
            hudInstance.name = "GameHud";
            _hudView = new GameHudView(hudInstance);

            CreateCombineSlotViews();
            WireButtons();
            Subscribe();
            ShowCollection();
            CloseUi();
            RefreshAll();
            RefreshCombineUi();
            _hudView.HintLabel.text =
                "Collect relics  |  I Inventory (drag to Combine)  |  C Collection  |  Esc Close";
        }

        public void Tick(float deltaTime)
        {
            if (_hudView == null)
            {
                return;
            }

            _combineService.Tick(deltaTime);
            if (_combineService.IsCombining)
            {
                _hudView.CombinePanelView.SetProgress(_combineService.Progress01, true);
            }

            _hudView.Tick(deltaTime);
            HandleKeyboardInput();
        }

        public void Dispose()
        {
            Unsubscribe();
            DisposeSlotViews(_collectionSlotViews);
            DisposeSlotViews(_inventorySlotViews);
            for (int i = 0; i < _combineSlotViews.Length; i++)
            {
                _combineSlotViews[i]?.Dispose();
                _combineSlotViews[i] = null;
            }

            _setProgressRowViews.Clear();
            if (_hudView != null)
            {
                _hudView.DestroyRoot();
                _hudView = null;
            }
        }

        private void CreateCombineSlotViews()
        {
            CombinePanelView combinePanel = _hudView.CombinePanelView;
            for (int i = 0; i < CombineService.SlotCount; i++)
            {
                int slotIndex = i;
                Transform slotRoot = combinePanel.SlotRoots[i];
                GameObject slotObject = Object.Instantiate(_itemSlotPrefab, slotRoot);
                slotObject.name = $"CombineSlot_{i}";
                RectTransform slotRect = slotObject.GetComponent<RectTransform>();
                slotRect.anchorMin = Vector2.zero;
                slotRect.anchorMax = Vector2.one;
                slotRect.offsetMin = new Vector2(4f, 4f);
                slotRect.offsetMax = new Vector2(-4f, -4f);
                slotRect.localScale = Vector3.one;

                ItemSlotView slotView = new ItemSlotView(slotObject);
                slotView.Bind(null, true, _ => ClearCombineSlot(slotIndex));
                WireCombineSlotDragDrop(slotView, slotIndex);
                _combineSlotViews[i] = slotView;
            }
        }

        private void WireInventorySlotDragDrop(ItemSlotView slotView)
        {
            slotView.ConfigureDragDrop(
                true,
                () => !_combineService.IsCombining && slotView.BoundItem != null,
                ReturnItemFromCombine);
        }

        private void ReturnItemFromCombine(ItemDefinition item)
        {
            int sourceIndex = _combineService.IndexOf(item);
            if (sourceIndex < 0)
            {
                return;
            }

            if (_combineService.TryClearSlot(sourceIndex))
            {
                RefreshCombineUi();
                RefreshInventory();
                RefreshCombineStatusHint();
            }
        }

        private void WireCombineSlotDragDrop(ItemSlotView slotView, int slotIndex)
        {
            slotView.ConfigureDragDrop(
                true,
                () => !_combineService.IsCombining && slotView.BoundItem != null,
                droppedItem => DropItemIntoCombineSlot(slotIndex, droppedItem));
        }

        private void DropItemIntoCombineSlot(int slotIndex, ItemDefinition item)
        {
            if (item == null || _combineService.IsCombining)
            {
                return;
            }

            int sourceIndex = _combineService.IndexOf(item);
            if (sourceIndex >= 0 && sourceIndex != slotIndex)
            {
                ItemDefinition occupied = _combineService.GetSlotItem(slotIndex);
                _combineService.TryClearSlot(sourceIndex);
                if (occupied != null)
                {
                    _combineService.TryPlaceItemAt(sourceIndex, occupied);
                }

                if (_combineService.TryPlaceItemAt(slotIndex, item))
                {
                    SelectInventoryItem(item);
                    RefreshCombineUi();
                    RefreshInventory();
                    RefreshCombineStatusHint();
                }

                return;
            }

            if (_combineService.TryPlaceItemAt(slotIndex, item))
            {
                SelectInventoryItem(item);
                RefreshCombineUi();
                RefreshInventory();
                RefreshCombineStatusHint();
            }
            else if (_combineService.GetSlotItem(slotIndex) != null)
            {
                _hudView.CombinePanelView.SetStatus("Socket is occupied. Clear it or drop on an empty one.");
            }
        }

        private void HandleKeyboardInput()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null)
            {
                return;
            }

            if (keyboard.escapeKey.wasPressedThisFrame)
            {
                CloseUi();
            }

            if (keyboard.cKey.wasPressedThisFrame)
            {
                OpenUi();
                ShowCollection();
            }

            if (keyboard.iKey.wasPressedThisFrame)
            {
                OpenUi();
                ShowInventory();
            }
        }

        private void Subscribe()
        {
            _gameEventBus.ItemAcquired += OnItemAcquired;
            _gameEventBus.SetCompleted += OnSetCompleted;
            _gameEventBus.ProgressChanged += OnProgressChanged;
            _gameEventBus.SetProgressChanged += OnSetProgressChanged;
            _combineService.CombineFinished += OnCombineFinished;
        }

        private void Unsubscribe()
        {
            _gameEventBus.ItemAcquired -= OnItemAcquired;
            _gameEventBus.SetCompleted -= OnSetCompleted;
            _gameEventBus.ProgressChanged -= OnProgressChanged;
            _gameEventBus.SetProgressChanged -= OnSetProgressChanged;
            _combineService.CombineFinished -= OnCombineFinished;
        }

        private void WireButtons()
        {
            _hudView.CollectionTabButton.onClick.AddListener(ShowCollection);
            _hudView.InventoryTabButton.onClick.AddListener(ShowInventory);
            _hudView.CloseButton.onClick.AddListener(CloseUi);
            _hudView.CombinePanelView.CombineButton.onClick.AddListener(StartCombine);
            _hudView.InventoryDestroyButton.onClick.AddListener(DestroySelectedInventoryItem);
        }

        private void OnItemAcquired(ItemDefinition item)
        {
            if (_hudView == null)
            {
                return;
            }

            _hudView.ToasterView.Show($"Acquired: {item.DisplayName}", item.RarityColor);
            RefreshAll();
        }

        private void DestroySelectedInventoryItem()
        {
            if (_selectedInventoryItem == null || _combineService.IsCombining)
            {
                return;
            }

            ItemDefinition itemToDestroy = _selectedInventoryItem;
            int combineIndex = _combineService.IndexOf(itemToDestroy);
            if (combineIndex >= 0)
            {
                _combineService.TryClearSlot(combineIndex);
            }

            if (!_inventoryService.TryDestroy(itemToDestroy))
            {
                return;
            }

            _selectedInventoryItem = null;
            _hudView.ToasterView.Show($"Destroyed: {itemToDestroy.DisplayName}", new Color(0.9f, 0.35f, 0.35f));
            RefreshCombineUi();
            RefreshCombineStatusHint();
            RefreshAll();
        }

        private void OnSetCompleted(ItemSetDefinition _)
        {
            RefreshAll();
        }

        private void OnProgressChanged()
        {
            if (_hudView == null)
            {
                return;
            }

            RefreshPower();
            RefreshCollection();
            RefreshInventory();
        }

        private void OnSetProgressChanged(ItemSetDefinition _, int __, int ___)
        {
            if (_hudView == null)
            {
                return;
            }

            RefreshSets();
        }

        private void OnCombineFinished(CombineOutcome outcome)
        {
            RefreshCombineUi();
            RefreshAll();
            _hudView.CombinePanelView.SetProgress(0f, false);
            _hudView.CombinePanelView.SetStatus(outcome.Message, outcome.AccentColor);
        }

        private void StartCombine()
        {
            if (!_combineService.TryStartCombine())
            {
                return;
            }

            _hudView.CombinePanelView.SetStatus("Combining relics...");
            _hudView.CombinePanelView.SetProgress(0f, true);
            RefreshCombineUi();
        }

        private void ClearCombineSlot(int slotIndex)
        {
            if (_combineService.TryClearSlot(slotIndex))
            {
                RefreshCombineUi();
                RefreshInventory();
                RefreshCombineStatusHint();
            }
        }

        private void RefreshCombineStatusHint()
        {
            if (_combineService.IsCombining)
            {
                return;
            }

            int filledCount = 0;
            for (int i = 0; i < CombineService.SlotCount; i++)
            {
                if (_combineService.GetSlotItem(i) != null)
                {
                    filledCount++;
                }
            }

            if (filledCount == 0)
            {
                _hudView.CombinePanelView.SetStatus("Drag 3 matching relics here, then Combine.");
                return;
            }

            if (_combineService.CanStartCombine())
            {
                _hudView.CombinePanelView.SetStatus("Ready. Press Combine.");
                return;
            }

            _hudView.CombinePanelView.SetStatus("Relic placed. Fill all 3 sockets to Combine.");
        }

        private void RefreshAll()
        {
            RefreshPower();
            RefreshCollection();
            RefreshInventory();
            RefreshSets();
            RefreshCombineUi();
        }

        private void RefreshPower()
        {
            _hudView.PowerLabel.text =
                $"Power {MainApp.Instance.PlayerProgress.TotalPower(_inventoryService)} (Relics {_inventoryService.OwnedPower} + Bonus {MainApp.Instance.PlayerProgress.BonusPower})   |   Health {MainApp.Instance.PlayerProgress.BonusHealth}";
        }

        private void RefreshCollection()
        {
            IReadOnlyList<ItemDefinition> items = _itemCatalog.Items;
            EnsureSlotCount(_collectionSlotViews, _hudView.CollectionSlotRoot, items.Count);

            for (int i = 0; i < _collectionSlotViews.Count; i++)
            {
                ItemSlotView slotView = _collectionSlotViews[i];
                if (i >= items.Count || items[i] == null)
                {
                    slotView.SetActive(false);
                    continue;
                }

                ItemDefinition item = items[i];
                bool owned = _inventoryService.Owns(item);
                slotView.SetActive(true);
                slotView.Bind(item, owned, SelectCollectionItem);
                slotView.SetSelected(_selectedCollectionItem == item);
            }

            if (_selectedCollectionItem == null && items.Count > 0)
            {
                SelectCollectionItem(items[0]);
            }
            else if (_selectedCollectionItem != null)
            {
                ShowCollectionDetails(_selectedCollectionItem);
            }
        }

        private void RefreshInventory()
        {
            List<ItemDefinition> availableItems = new List<ItemDefinition>();
            foreach (ItemDefinition item in _inventoryService.GetOwnedItems())
            {
                if (!_combineService.IsStaged(item))
                {
                    availableItems.Add(item);
                }
            }

            EnsureSlotCount(_inventorySlotViews, _hudView.InventorySlotRoot, availableItems.Count);

            for (int i = 0; i < _inventorySlotViews.Count; i++)
            {
                ItemSlotView slotView = _inventorySlotViews[i];
                if (i >= availableItems.Count)
                {
                    slotView.SetActive(false);
                    continue;
                }

                ItemDefinition item = availableItems[i];
                slotView.SetActive(true);
                slotView.Bind(item, true, SelectInventoryItem);
                WireInventorySlotDragDrop(slotView);
                slotView.SetSelected(_selectedInventoryItem == item);
            }

            if (availableItems.Count == 0)
            {
                if (_inventoryService.OwnedCount == 0)
                {
                    ClearInventoryDetails();
                }

                return;
            }

            if (_selectedInventoryItem == null ||
                !_inventoryService.Owns(_selectedInventoryItem) ||
                _combineService.IsStaged(_selectedInventoryItem))
            {
                SelectInventoryItem(availableItems[0]);
            }
            else
            {
                ShowInventoryDetails(_selectedInventoryItem);
            }
        }

        private void RefreshCombineUi()
        {
            CombinePanelView combinePanel = _hudView.CombinePanelView;
            bool combining = _combineService.IsCombining;

            for (int i = 0; i < CombineService.SlotCount; i++)
            {
                ItemDefinition item = _combineService.GetSlotItem(i);
                ItemSlotView slotView = _combineSlotViews[i];
                int slotIndex = i;
                slotView.Bind(item, true, _ => ClearCombineSlot(slotIndex));
                WireCombineSlotDragDrop(slotView, slotIndex);
                slotView.SetSelected(false);
            }

            combinePanel.SetCombineInteractable(_combineService.CanStartCombine());
            if (combining)
            {
                combinePanel.SetProgress(_combineService.Progress01, true);
            }
            else
            {
                combinePanel.SetProgress(0f, false);
            }
        }

        private void RefreshSets()
        {
            IReadOnlyList<ItemSetDefinition> sets = _itemCatalog.Sets;
            EnsureSetRowCount(sets.Count);

            int index = 0;
            foreach (SetProgressSnapshot snapshot in _setProgressService.GetAllProgress())
            {
                _setProgressRowViews[index].Bind(snapshot);
                _setProgressRowViews[index].SetActive(true);
                index++;
            }

            for (; index < _setProgressRowViews.Count; index++)
            {
                _setProgressRowViews[index].SetActive(false);
            }
        }

        private void SelectCollectionItem(ItemDefinition item)
        {
            _selectedCollectionItem = item;
            for (int i = 0; i < _collectionSlotViews.Count; i++)
            {
                ItemSlotView slotView = _collectionSlotViews[i];
                slotView.SetSelected(slotView.BoundItem == item);
            }

            ShowCollectionDetails(item);
        }

        private void SelectInventoryItem(ItemDefinition item)
        {
            _selectedInventoryItem = item;
            for (int i = 0; i < _inventorySlotViews.Count; i++)
            {
                ItemSlotView slotView = _inventorySlotViews[i];
                slotView.SetSelected(slotView.BoundItem == item);
            }

            ShowInventoryDetails(item);
        }

        private void ShowCollectionDetails(ItemDefinition item)
        {
            _hudView.CollectionDetailName.text = item.DisplayName;
            _hudView.CollectionDetailName.color = item.RarityColor;
            _hudView.CollectionDetailDescription.text = item.Description;
            _hudView.CollectionDetailIcon.sprite = item.Icon;
            _hudView.CollectionDetailIcon.enabled = item.Icon != null;

            string setName = item.ItemSet != null ? item.ItemSet.DisplayName : "None";
            bool owned = _inventoryService.Owns(item);
            _hudView.CollectionDetailAttributes.text =
                $"Rarity: {item.Rarity}\nPower: {item.Power}\nSet: {setName}\nStatus: {(owned ? "Owned" : "Not collected")}";
        }

        private void ShowInventoryDetails(ItemDefinition item)
        {
            if (item == null)
            {
                ClearInventoryDetails();
                return;
            }

            _hudView.InventoryDetailName.text = item.DisplayName;
            _hudView.InventoryDetailName.color = item.RarityColor;
            _hudView.InventoryDetailDescription.text = item.Description;

            string setName = item.ItemSet != null ? item.ItemSet.DisplayName : "None";
            _hudView.InventoryDetailAttributes.text =
                $"Rarity: {item.Rarity}\nPower: {item.Power}\nSet: {setName}\nDrag into Combine sockets";

            SetInventoryDestroyVisible(true);
        }

        private void ClearInventoryDetails()
        {
            _hudView.InventoryDetailName.text = "Inventory empty";
            _hudView.InventoryDetailDescription.text = "Click glowing relics in the world to collect them.";
            _hudView.InventoryDetailAttributes.text = string.Empty;
            SetInventoryDestroyVisible(false);
        }

        private void SetInventoryDestroyVisible(bool visible)
        {
            _hudView.InventoryDestroyButton.gameObject.SetActive(visible && !_combineService.IsCombining);
        }

        private void EnsureSlotCount(List<ItemSlotView> slotViews, Transform root, int count)
        {
            while (slotViews.Count < count)
            {
                GameObject slotObject = Object.Instantiate(_itemSlotPrefab, root);
                slotObject.SetActive(true);
                slotViews.Add(new ItemSlotView(slotObject));
            }
        }

        private void EnsureSetRowCount(int count)
        {
            while (_setProgressRowViews.Count < count)
            {
                GameObject rowObject = Object.Instantiate(_setProgressRowPrefab, _hudView.SetRowRoot);
                rowObject.SetActive(true);
                _setProgressRowViews.Add(new SetProgressRowView(rowObject));
            }
        }

        private void ShowCollection()
        {
            _hudView.CollectionPanelObject.SetActive(true);
            _hudView.InventoryPanelObject.SetActive(false);
            ApplyTabVisuals(true);
        }

        private void ShowInventory()
        {
            _hudView.CollectionPanelObject.SetActive(false);
            _hudView.InventoryPanelObject.SetActive(true);
            ApplyTabVisuals(false);
        }

        private void ApplyTabVisuals(bool collectionActive)
        {
            SetTabVisual(_hudView.CollectionTabButton, collectionActive);
            SetTabVisual(_hudView.InventoryTabButton, !collectionActive);
        }

        private static void SetTabVisual(Button tab, bool active)
        {
            Image background = tab.targetGraphic as Image;
            background.color = active ? TabActiveColor : TabInactiveColor;

            TextMeshProUGUI label = tab.GetComponentInChildren<TextMeshProUGUI>();
            label.color = active ? TabActiveLabel : TabInactiveLabel;
            label.fontStyle = active ? FontStyles.Bold : FontStyles.Normal;
        }

        private void OpenUi()
        {
            _isUiOpen = true;
            ApplyUiVisibility();
        }

        private void CloseUi()
        {
            _isUiOpen = false;
            ApplyUiVisibility();
        }

        private void ApplyUiVisibility()
        {
            _hudView.PanelsRootObject.SetActive(_isUiOpen);
        }

        private static void DisposeSlotViews(List<ItemSlotView> slotViews)
        {
            for (int i = 0; i < slotViews.Count; i++)
            {
                slotViews[i].Dispose();
            }

            slotViews.Clear();
        }
    }
}
