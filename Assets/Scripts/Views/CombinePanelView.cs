using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Azulon.Collection
{
    public sealed class CombinePanelView
    {
        private static readonly Color DefaultStatusColor = new Color(0.45f, 0.75f, 1f, 1f);
        private static readonly Color DefaultBannerColor = new Color(0.08f, 0.1f, 0.14f, 0.96f);

        private readonly Transform[] _slotRoots = new Transform[CombineService.SlotCount];
        private readonly Button _combineButton;
        private readonly Image _progressFillImage;
        private readonly Image _statusBannerImage;
        private readonly Image _statusAccentImage;
        private readonly TextMeshProUGUI _statusLabel;
        private readonly GameObject _progressRootObject;

        public Transform[] SlotRoots => _slotRoots;
        public Button CombineButton => _combineButton;

        public CombinePanelView(Transform inventoryPanelTransform)
        {
            Transform panelTransform = ViewBinding.FindTransform(inventoryPanelTransform, "CombinePanel");
            for (int i = 0; i < CombineService.SlotCount; i++)
            {
                _slotRoots[i] = ViewBinding.FindTransform(panelTransform, $"Slots/Slot{i}");
            }

            _combineButton = ViewBinding.FindComponent<Button>(panelTransform, "CombineButton");
            _progressRootObject = ViewBinding.FindTransform(panelTransform, "ProgressTrack").gameObject;
            _progressFillImage = ViewBinding.FindComponent<Image>(panelTransform, "ProgressTrack/Fill");
            _statusBannerImage = ViewBinding.FindComponent<Image>(panelTransform, "StatusBanner");
            _statusAccentImage = ViewBinding.FindComponent<Image>(panelTransform, "StatusBanner/Accent");
            _statusLabel = ViewBinding.FindComponent<TextMeshProUGUI>(panelTransform, "StatusBanner/StatusLabel");
            SetProgress(0f, false);
            SetStatus("Drag 3 matching relics here, then Combine.");
        }

        public void SetProgress(float progress01, bool visible)
        {
            _progressRootObject.SetActive(visible);

            RectTransform fillRect = _progressFillImage.rectTransform;
            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = new Vector2(Mathf.Clamp01(progress01), 1f);
            fillRect.offsetMin = Vector2.zero;
            fillRect.offsetMax = Vector2.zero;
            _progressFillImage.enabled = progress01 > 0.001f;
        }

        public void SetStatus(string message)
        {
            SetStatus(message, DefaultStatusColor);
        }

        public void SetStatus(string message, Color accentColor)
        {
            _statusLabel.text = message ?? string.Empty;
            _statusAccentImage.color = accentColor;
            _statusBannerImage.color = DefaultBannerColor;
        }

        public void SetCombineInteractable(bool interactable)
        {
            _combineButton.interactable = interactable;
        }
    }
}
