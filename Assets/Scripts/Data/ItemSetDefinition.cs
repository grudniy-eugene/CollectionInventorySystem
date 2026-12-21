using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace Azulon.Collection
{
    [CreateAssetMenu(fileName = "Set_", menuName = "Azulon/Item Set Definition", order = 1)]
    public class ItemSetDefinition : ScriptableObject
    {
        [FormerlySerializedAs("id")]
        [SerializeField] private string _id;
        [FormerlySerializedAs("displayName")]
        [SerializeField] private string _displayName;
        [FormerlySerializedAs("accentColor")]
        [SerializeField] private Color _accentColor = Color.white;
        [FormerlySerializedAs("requiredItems")]
        [SerializeField] private List<ItemDefinition> _requiredItems = new List<ItemDefinition>();
        [FormerlySerializedAs("rewardDescription")]
        [TextArea(2, 4)]
        [SerializeField] private string _rewardDescription;
        [FormerlySerializedAs("rewardBonusPower")]
        [FormerlySerializedAs("_rewardBonusPower")]
        [SerializeField] private int _rewardAmount = 5;
        [FormerlySerializedAs("rewardEffect")]
        [SerializeField] private SetRewardEffect _rewardEffect;

        public string Id => string.IsNullOrWhiteSpace(_id) ? name : _id;
        public string DisplayName => _displayName;
        public Color AccentColor => _accentColor;
        public IReadOnlyList<ItemDefinition> RequiredItems => _requiredItems;
        public string RewardDescription => _rewardDescription;
        public int RewardAmount => _rewardAmount;
        public SetRewardEffect RewardEffect => _rewardEffect;

        public int RequiredCount => _requiredItems.Count;

        public string GetRewardUnlockedLabel()
        {
            return _rewardEffect != null
                ? _rewardEffect.GetUnlockedLabel(_rewardAmount)
                : "Reward unlocked";
        }
    }
}
