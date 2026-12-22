using UnityEngine;

namespace Azulon.Collection
{
    public sealed class WorldPickupView
    {
        private readonly GameObject _rootObject;
        private readonly Transform _rootTransform;
        private readonly Renderer _targetRenderer;
        private readonly Collider _pickupCollider;
        private readonly Vector3 _basePosition;
        private readonly float _bobAmplitude;
        private readonly float _bobSpeed;
        private readonly float _spinSpeed;

        private ItemDefinition _boundItem;
        private InventoryService _inventoryService;
        private bool _isCollected;

        public bool IsCollected => _isCollected;

        public WorldPickupView(
            GameObject rootObject,
            float bobAmplitude = 0.15f,
            float bobSpeed = 2f,
            float spinSpeed = 45f)
        {
            _rootObject = rootObject;
            _rootTransform = rootObject.transform;
            _targetRenderer = rootObject.GetComponentInChildren<Renderer>();
            _pickupCollider = rootObject.GetComponent<Collider>();
            _basePosition = _rootTransform.position;
            _bobAmplitude = bobAmplitude;
            _bobSpeed = bobSpeed;
            _spinSpeed = spinSpeed;
            _pickupCollider.isTrigger = false;
        }

        public void Setup(ItemDefinition itemDefinition, InventoryService inventoryService)
        {
            _boundItem = itemDefinition;
            _inventoryService = inventoryService;
            ApplyVisualColor(itemDefinition.RarityColor);
        }

        public void Tick(float timeSeconds)
        {
            if (_isCollected)
            {
                return;
            }

            float verticalOffset = Mathf.Sin(timeSeconds * _bobSpeed) * _bobAmplitude;
            _rootTransform.position = _basePosition + Vector3.up * verticalOffset;
            _rootTransform.Rotate(Vector3.up, _spinSpeed * Time.deltaTime, Space.World);
        }

        public bool TryCollect()
        {
            if (_isCollected || !_inventoryService.TryAcquire(_boundItem))
            {
                return false;
            }

            _isCollected = true;
            _rootObject.SetActive(false);
            return true;
        }

        public void SetHighlighted(bool highlighted)
        {
            if (_isCollected)
            {
                return;
            }

            Color color = highlighted
                ? Color.Lerp(_boundItem.RarityColor, Color.white, 0.45f)
                : _boundItem.RarityColor;
            ApplyVisualColor(color);
        }

        public bool OwnsCollider(Collider collider)
        {
            return collider == _pickupCollider || collider.transform.IsChildOf(_rootTransform);
        }

        private void ApplyVisualColor(Color color)
        {
            Material material = _targetRenderer.material;
            if (material.HasProperty("_BaseColor"))
            {
                material.SetColor("_BaseColor", color);
            }

            if (material.HasProperty("_Color"))
            {
                material.SetColor("_Color", color);
            }

            if (material.HasProperty("_EmissionColor"))
            {
                material.EnableKeyword("_EMISSION");
                material.SetColor("_EmissionColor", color * 1.8f);
            }
        }
    }
}
