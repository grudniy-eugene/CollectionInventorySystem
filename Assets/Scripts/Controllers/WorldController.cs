using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace Azulon.Collection
{
    public sealed class WorldController : IGameController
    {
        private const float PickupHeight = 0.6f;
        private const float SpawnMinX = -4f;
        private const float SpawnMaxX = 4f;
        private const float SpawnMinZ = -2f;
        private const float SpawnMaxZ = 4f;
        private const float MinPickupDistance = 1.2f;
        private const int SpawnAttempts = 16;

        private readonly ItemCatalog _itemCatalog;
        private readonly InventoryService _inventoryService;
        private readonly List<WorldPickupView> _pickupViews = new List<WorldPickupView>();
        private readonly List<Vector3> _spawnedPositions = new List<Vector3>();

        private Camera _worldCamera;
        private WorldPickupView _hoveredPickupView;
        private float _maxRayDistance = 100f;
        private LayerMask _pickupLayerMask = ~0;
        private float _elapsedTime;
        private GameObject _pickupsRootObject;

        public WorldController(
            ItemCatalog itemCatalog,
            InventoryService inventoryService)
        {
            _itemCatalog = itemCatalog;
            _inventoryService = inventoryService;
        }

        public void Initialize()
        {
            _worldCamera = Camera.main;
            SpawnPickups();
        }

        public void Tick(float deltaTime)
        {
            _elapsedTime += deltaTime;

            for (int i = 0; i < _pickupViews.Count; i++)
            {
                _pickupViews[i].Tick(_elapsedTime);
            }

            HandlePointerInteraction();
        }

        public void Dispose()
        {
            _pickupViews.Clear();
            _hoveredPickupView = null;

            if (_pickupsRootObject != null)
            {
                Object.Destroy(_pickupsRootObject);
                _pickupsRootObject = null;
            }
        }

        private void HandlePointerInteraction()
        {
            if (EventSystem.current.IsPointerOverGameObject())
            {
                ClearHover();
                return;
            }

            Mouse mouse = Mouse.current;
            if (mouse == null)
            {
                return;
            }

            Ray ray = _worldCamera.ScreenPointToRay(mouse.position.ReadValue());
            if (Physics.Raycast(ray, out RaycastHit hit, _maxRayDistance, _pickupLayerMask))
            {
                WorldPickupView pickupView = FindPickupByCollider(hit.collider);
                SetHover(pickupView);

                if (mouse.leftButton.wasPressedThisFrame && pickupView != null)
                {
                    pickupView.TryCollect();
                    ClearHover();
                }
            }
            else
            {
                ClearHover();
            }
        }

        private void SpawnPickups()
        {
            GameObject pickupPrefab = Resources.Load<GameObject>(ResourcePaths.ItemPickupPrefab);
            if (pickupPrefab == null)
            {
                Debug.LogError("[WorldController] Missing pickup prefab.");
                return;
            }

            _pickupsRootObject = new GameObject("WorldPickups");
            Transform rootTransform = _pickupsRootObject.transform;
            _spawnedPositions.Clear();

            for (int i = 0; i < _itemCatalog.Items.Count; i++)
            {
                ItemDefinition item = _itemCatalog.Items[i];
                if (item == null)
                {
                    continue;
                }

                Vector3 spawnPosition = CreateRandomPickupPosition();
                _spawnedPositions.Add(spawnPosition);

                GameObject instance = Object.Instantiate(
                    pickupPrefab,
                    spawnPosition,
                    Quaternion.identity,
                    rootTransform);
                instance.name = $"Pickup_{item.Id}";

                WorldPickupView pickupView = new WorldPickupView(instance);
                pickupView.Setup(item, _inventoryService);
                _pickupViews.Add(pickupView);
            }
        }

        private Vector3 CreateRandomPickupPosition()
        {
            Vector3 position = Vector3.zero;
            for (int attempt = 0; attempt < SpawnAttempts; attempt++)
            {
                position = new Vector3(
                    Random.Range(SpawnMinX, SpawnMaxX),
                    PickupHeight,
                    Random.Range(SpawnMinZ, SpawnMaxZ));

                if (IsFarEnoughFromSpawned(position))
                {
                    return position;
                }
            }

            return position;
        }

        private bool IsFarEnoughFromSpawned(Vector3 position)
        {
            for (int i = 0; i < _spawnedPositions.Count; i++)
            {
                if (Vector3.Distance(position, _spawnedPositions[i]) < MinPickupDistance)
                {
                    return false;
                }
            }

            return true;
        }

        private WorldPickupView FindPickupByCollider(Collider collider)
        {
            for (int i = 0; i < _pickupViews.Count; i++)
            {
                WorldPickupView pickupView = _pickupViews[i];
                if (!pickupView.IsCollected && pickupView.OwnsCollider(collider))
                {
                    return pickupView;
                }
            }

            return null;
        }

        private void SetHover(WorldPickupView pickupView)
        {
            if (_hoveredPickupView == pickupView)
            {
                return;
            }

            if (_hoveredPickupView != null)
            {
                _hoveredPickupView.SetHighlighted(false);
            }

            _hoveredPickupView = pickupView;
            if (_hoveredPickupView != null)
            {
                _hoveredPickupView.SetHighlighted(true);
            }
        }

        private void ClearHover()
        {
            SetHover(null);
        }
    }
}
