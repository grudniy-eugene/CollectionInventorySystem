using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Azulon.Collection
{
    public sealed class SetProgressRowView
    {
        private readonly GameObject _rootObject;
        private readonly TextMeshProUGUI _titleLabel;
        private readonly TextMeshProUGUI _progressLabel;
        private readonly TextMeshProUGUI _rewardLabel;
        private readonly Image _fillImage;
        private readonly Image _accentImage;

        public SetProgressRowView(GameObject rootObject)
        {
            _rootObject = rootObject;
            Transform rootTransform = rootObject.transform;
            _titleLabel = ViewBinding.FindComponent<TextMeshProUGUI>(rootTransform, "Title");
            _progressLabel = ViewBinding.FindComponent<TextMeshProUGUI>(rootTransform, "Progress");
            _rewardLabel = ViewBinding.FindComponent<TextMeshProUGUI>(rootTransform, "Reward");
            _fillImage = ViewBinding.FindComponent<Image>(rootTransform, "Track/Fill");
            _accentImage = ViewBinding.FindComponent<Image>(rootTransform, "Accent");
        }

        public void SetActive(bool active)
        {
            _rootObject.SetActive(active);
        }

        public void Bind(SetProgressSnapshot snapshot)
        {
            ItemSetDefinition setDefinition = snapshot.Set;
            _titleLabel.text = setDefinition.DisplayName;

            if (snapshot.IsComplete)
            {
                _progressLabel.text = "COMPLETE";
                _rewardLabel.text = setDefinition.GetRewardUnlockedLabel();
            }
            else if (snapshot.IsReadyToCombine)
            {
                _progressLabel.text = "READY";
                _rewardLabel.text = "Combine in Inventory to claim reward";
            }
            else
            {
                _progressLabel.text = $"{snapshot.OwnedCount}/{snapshot.RequiredCount}";
                _rewardLabel.text = setDefinition.RewardDescription;
            }

            float fillRatio = snapshot.RequiredCount <= 0
                ? 0f
                : Mathf.Clamp01((float)snapshot.OwnedCount / snapshot.RequiredCount);

            RectTransform fillRect = _fillImage.rectTransform;
            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = new Vector2(fillRatio, 1f);
            fillRect.offsetMin = Vector2.zero;
            fillRect.offsetMax = Vector2.zero;
            _fillImage.enabled = fillRatio > 0.001f;
            _fillImage.color = snapshot.IsComplete
                ? Color.Lerp(setDefinition.AccentColor, Color.white, 0.35f)
                : setDefinition.AccentColor;
            _accentImage.color = setDefinition.AccentColor;
        }
    }
}
