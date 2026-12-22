using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace Azulon.Collection
{
    /// <summary>
    /// Single MonoBehaviour entry point. Owns services and game controllers.
    /// </summary>
    public sealed class MainApp : MonoBehaviour
    {
        public static MainApp Instance { get; private set; }

        [FormerlySerializedAs("_catalog")]
        [SerializeField] private ItemCatalog _itemCatalog;

        private readonly List<IGameController> _gameControllers = new List<IGameController>();

        private GameEvents _gameEventBus;
        private PlayerProgress _playerProgress;
        private InventoryService _inventoryService;
        private SetProgressService _setProgressService;
        private CombineService _combineService;

        public PlayerProgress PlayerProgress => _playerProgress;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;

            if (_itemCatalog == null)
            {
                _itemCatalog = Resources.Load<ItemCatalog>(ResourcePaths.ItemCatalog);
            }

            if (_itemCatalog == null)
            {
                Debug.LogError("[MainApp] ItemCatalog is missing. Assign it or place it in Resources/Content/ItemCatalog.");
                enabled = false;
                return;
            }

            _gameEventBus = new GameEvents();
            _playerProgress = new PlayerProgress();
            _inventoryService = new InventoryService(_itemCatalog, _gameEventBus);
            _setProgressService = new SetProgressService(
                _itemCatalog,
                _inventoryService,
                _gameEventBus);
            _combineService = new CombineService(_setProgressService, _inventoryService);

            _gameControllers.Add(new HudController(
                _itemCatalog,
                _inventoryService,
                _setProgressService,
                _combineService,
                _gameEventBus));
            _gameControllers.Add(new WorldController(
                _itemCatalog,
                _inventoryService));
        }

        private void Start()
        {
            for (int i = 0; i < _gameControllers.Count; i++)
            {
                _gameControllers[i].Initialize();
            }
        }

        private void Update()
        {
            float deltaTime = Time.deltaTime;
            if (_playerProgress.Tick(deltaTime))
            {
                _gameEventBus.RaiseProgressChanged();
            }

            for (int i = 0; i < _gameControllers.Count; i++)
            {
                _gameControllers[i].Tick(deltaTime);
            }
        }

        private void OnDestroy()
        {
            for (int i = 0; i < _gameControllers.Count; i++)
            {
                _gameControllers[i].Dispose();
            }

            _gameControllers.Clear();
            _setProgressService?.Dispose();

            if (Instance == this)
            {
                Instance = null;
            }
        }
    }
}
