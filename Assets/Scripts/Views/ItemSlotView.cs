using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Azulon.Collection
{
    public sealed class ItemSlotView
    {
        private static readonly Color SelectedBorder = new Color(1f, 0.92f, 0.45f, 1f);
        private static readonly Color SelectedBackground = new Color(0.32f, 0.38f, 0.55f, 1f);
        private static readonly Color NormalBackground = new Color(0.12f, 0.14f, 0.18f, 1f);
        private const float SelectedScale = 1.04f;

        private readonly GameObject _rootObject;
        private readonly Transform _rootTransform;
        private readonly Image _iconImage;
        private readonly Image _rarityBorderImage;
        private readonly Image _ownedOverlayImage;
        private readonly Image _backgroundImage;
        private readonly Image _selectionHighlightImage;
        private readonly TextMeshProUGUI _nameLabel;
        private readonly Button _clickButton;
        private readonly UiDragDropHandle _dragDropHandle;

        private ItemDefinition _boundItem;
        private Action<ItemDefinition> _clickHandler;
        private bool _isSelected;
        private bool _dragEnabled;

        public ItemDefinition BoundItem => _boundItem;

        public ItemSlotView(GameObject rootObject)
        {
            _rootObject = rootObject;
            _rootTransform = rootObject.transform;
            _iconImage = ViewBinding.FindComponent<Image>(_rootTransform, "Icon");
            _rarityBorderImage = ViewBinding.FindComponent<Image>(_rootTransform, "Border");
            _ownedOverlayImage = ViewBinding.FindComponent<Image>(_rootTransform, "LockedOverlay");
            _backgroundImage = ViewBinding.FindComponent<Image>(_rootTransform, "Background");
            _selectionHighlightImage = ViewBinding.FindComponent<Image>(_rootTransform, "SelectionHighlight");
            _nameLabel = ViewBinding.FindComponent<TextMeshProUGUI>(_rootTransform, "Name");
            _clickButton = ViewBinding.GetComponentRequired<Button>(rootObject);
            _dragDropHandle = ViewBinding.GetComponentRequired<UiDragDropHandle>(rootObject);
            _clickButton.onClick.AddListener(HandleClick);
            ApplySelectionVisual();
        }

        public void SetActive(bool active)
        {
            _rootObject.SetActive(active);
        }

        public void Bind(ItemDefinition item, bool owned, Action<ItemDefinition> clickHandler)
        {
            _boundItem = item;
            _clickHandler = clickHandler;

            _nameLabel.text = item != null ? item.DisplayName : string.Empty;
            _nameLabel.enabled = item != null;

            _iconImage.sprite = item != null ? item.Icon : null;
            _iconImage.enabled = item != null && item.Icon != null;
            _iconImage.color = owned ? Color.white : new Color(1f, 1f, 1f, 0.35f);

            _ownedOverlayImage.enabled = item != null && !owned;

            if (item == null)
            {
                _rarityBorderImage.color = new Color(0.25f, 0.28f, 0.34f, 1f);
            }

            ApplySelectionVisual();
        }

        public void ConfigureDragDrop(
            bool dragEnabled,
            Func<bool> canBeginDrag,
            Action<ItemDefinition> onDropItem)
        {
            _dragEnabled = dragEnabled;
            _dragDropHandle.Configure(
                () => _dragEnabled && _boundItem != null && canBeginDrag(),
                () => _boundItem,
                payload => onDropItem((ItemDefinition)payload));
        }

        public void SetSelected(bool selected)
        {
            _isSelected = selected;
            ApplySelectionVisual();
        }

        public void Dispose()
        {
            _clickButton.onClick.RemoveListener(HandleClick);
        }

        private void ApplySelectionVisual()
        {
            _rootTransform.localScale = _isSelected ? Vector3.one * SelectedScale : Vector3.one;

            if (_isSelected)
            {
                _rarityBorderImage.color = SelectedBorder;
            }
            else if (_boundItem != null)
            {
                _rarityBorderImage.color = _boundItem.RarityColor;
            }

            _backgroundImage.color = _isSelected ? SelectedBackground : NormalBackground;
            _selectionHighlightImage.enabled = _isSelected;
            _nameLabel.color = _isSelected ? SelectedBorder : Color.white;
            _nameLabel.fontStyle = _isSelected ? FontStyles.Bold : FontStyles.Normal;
        }

        private void HandleClick()
        {
            if (_boundItem != null)
            {
                _clickHandler(_boundItem);
            }
        }
    }
}
