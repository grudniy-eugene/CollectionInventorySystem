using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Azulon.Collection
{
    public sealed class GameHudView
    {
        private readonly GameObject _rootObject;
        private readonly GameObject _panelsRootObject;
        private readonly GameObject _collectionPanelObject;
        private readonly GameObject _inventoryPanelObject;
        private readonly Button _collectionTabButton;
        private readonly Button _inventoryTabButton;
        private readonly Button _closeButton;
        private readonly TextMeshProUGUI _powerLabel;
        private readonly TextMeshProUGUI _hintLabel;
        private readonly Transform _collectionSlotRoot;
        private readonly Transform _inventorySlotRoot;
        private readonly Transform _setRowRoot;
        private readonly TextMeshProUGUI _collectionDetailName;
        private readonly TextMeshProUGUI _collectionDetailDescription;
        private readonly TextMeshProUGUI _collectionDetailAttributes;
        private readonly Image _collectionDetailIcon;
        private readonly TextMeshProUGUI _inventoryDetailName;
        private readonly TextMeshProUGUI _inventoryDetailDescription;
        private readonly TextMeshProUGUI _inventoryDetailAttributes;
        private readonly Button _inventoryDestroyButton;
        private readonly CombinePanelView _combinePanelView;
        private readonly FeedbackToasterView _toasterView;

        public GameObject PanelsRootObject => _panelsRootObject;
        public GameObject CollectionPanelObject => _collectionPanelObject;
        public GameObject InventoryPanelObject => _inventoryPanelObject;
        public Button CollectionTabButton => _collectionTabButton;
        public Button InventoryTabButton => _inventoryTabButton;
        public Button CloseButton => _closeButton;
        public TextMeshProUGUI PowerLabel => _powerLabel;
        public TextMeshProUGUI HintLabel => _hintLabel;
        public Transform CollectionSlotRoot => _collectionSlotRoot;
        public Transform InventorySlotRoot => _inventorySlotRoot;
        public Transform SetRowRoot => _setRowRoot;
        public TextMeshProUGUI CollectionDetailName => _collectionDetailName;
        public TextMeshProUGUI CollectionDetailDescription => _collectionDetailDescription;
        public TextMeshProUGUI CollectionDetailAttributes => _collectionDetailAttributes;
        public Image CollectionDetailIcon => _collectionDetailIcon;
        public TextMeshProUGUI InventoryDetailName => _inventoryDetailName;
        public TextMeshProUGUI InventoryDetailDescription => _inventoryDetailDescription;
        public TextMeshProUGUI InventoryDetailAttributes => _inventoryDetailAttributes;
        public Button InventoryDestroyButton => _inventoryDestroyButton;
        public CombinePanelView CombinePanelView => _combinePanelView;
        public FeedbackToasterView ToasterView => _toasterView;

        public GameHudView(GameObject rootObject)
        {
            _rootObject = rootObject;
            Transform rootTransform = rootObject.transform;

            _panelsRootObject = ViewBinding.FindTransform(rootTransform, "PanelsRoot").gameObject;
            _collectionPanelObject = ViewBinding.FindTransform(rootTransform, "PanelsRoot/CollectionPanel").gameObject;
            _inventoryPanelObject = ViewBinding.FindTransform(rootTransform, "PanelsRoot/InventoryPanel").gameObject;
            _collectionTabButton = ViewBinding.FindComponent<Button>(rootTransform, "PanelsRoot/TabBar/CollectionTab");
            _inventoryTabButton = ViewBinding.FindComponent<Button>(rootTransform, "PanelsRoot/TabBar/InventoryTab");
            _closeButton = ViewBinding.FindComponent<Button>(rootTransform, "PanelsRoot/CloseButton");
            _powerLabel = ViewBinding.FindComponent<TextMeshProUGUI>(rootTransform, "TopBar/PowerLabel");
            _hintLabel = ViewBinding.FindComponent<TextMeshProUGUI>(rootTransform, "TopBar/HintLabel");
            _collectionSlotRoot = ViewBinding.FindTransform(rootTransform, "PanelsRoot/CollectionPanel/CollectionSlots/Viewport/Content");
            _inventorySlotRoot = ViewBinding.FindTransform(rootTransform, "PanelsRoot/InventoryPanel/InventorySlots/Viewport/Content");
            _setRowRoot = ViewBinding.FindTransform(rootTransform, "SetsPanel/SetRows");
            _collectionDetailName = ViewBinding.FindComponent<TextMeshProUGUI>(rootTransform, "PanelsRoot/CollectionPanel/CollectionDetail/DetailName");
            _collectionDetailDescription = ViewBinding.FindComponent<TextMeshProUGUI>(rootTransform, "PanelsRoot/CollectionPanel/CollectionDetail/DetailDesc");
            _collectionDetailAttributes = ViewBinding.FindComponent<TextMeshProUGUI>(rootTransform, "PanelsRoot/CollectionPanel/CollectionDetail/DetailAttrs");
            _collectionDetailIcon = ViewBinding.FindComponent<Image>(rootTransform, "PanelsRoot/CollectionPanel/CollectionDetail/DetailIcon");
            _inventoryDetailName = ViewBinding.FindComponent<TextMeshProUGUI>(rootTransform, "PanelsRoot/InventoryPanel/InventoryDetail/DetailName");
            _inventoryDetailDescription = ViewBinding.FindComponent<TextMeshProUGUI>(rootTransform, "PanelsRoot/InventoryPanel/InventoryDetail/DetailDesc");
            _inventoryDetailAttributes = ViewBinding.FindComponent<TextMeshProUGUI>(rootTransform, "PanelsRoot/InventoryPanel/InventoryDetail/DetailAttrs");
            _inventoryDestroyButton = ViewBinding.FindComponent<Button>(rootTransform, "PanelsRoot/InventoryPanel/InventoryDetail/DestroyButton");

            Transform inventoryPanelTransform = _inventoryPanelObject.transform;
            _combinePanelView = new CombinePanelView(inventoryPanelTransform);

            GameObject toasterObject = ViewBinding.FindTransform(rootTransform, "Toaster").gameObject;
            _toasterView = new FeedbackToasterView(toasterObject);
        }

        public void Tick(float deltaTime)
        {
            _toasterView.Tick(deltaTime);
        }

        public void DestroyRoot()
        {
            Object.Destroy(_rootObject);
        }
    }
}
