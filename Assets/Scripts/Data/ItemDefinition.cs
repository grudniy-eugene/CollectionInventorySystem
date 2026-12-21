using UnityEngine;
using UnityEngine.Serialization;

namespace Azulon.Collection
{
    [CreateAssetMenu(fileName = "Item_", menuName = "Azulon/Item Definition", order = 0)]
    public class ItemDefinition : ScriptableObject
    {
        [FormerlySerializedAs("id")]
        [SerializeField] private string _id;
        [FormerlySerializedAs("displayName")]
        [SerializeField] private string _displayName;
        [FormerlySerializedAs("description")]
        [TextArea(2, 5)]
        [SerializeField] private string _description;
        [FormerlySerializedAs("icon")]
        [SerializeField] private Sprite _icon;
        [FormerlySerializedAs("rarity")]
        [SerializeField] private ItemRarity _rarity = ItemRarity.Common;
        [FormerlySerializedAs("power")]
        [SerializeField] private int _power = 1;
        [FormerlySerializedAs("itemSet")]
        [SerializeField] private ItemSetDefinition _itemSet;

        public string Id => string.IsNullOrWhiteSpace(_id) ? name : _id;
        public string DisplayName => _displayName;
        public string Description => _description;
        public Sprite Icon => _icon;
        public ItemRarity Rarity => _rarity;
        public int Power => _power;
        public ItemSetDefinition ItemSet => _itemSet;

        public Color RarityColor
        {
            get
            {
                switch (_rarity)
                {
                    case ItemRarity.Uncommon:
                        return new Color(0.35f, 0.85f, 0.45f);
                    case ItemRarity.Rare:
                        return new Color(0.35f, 0.55f, 1f);
                    case ItemRarity.Epic:
                        return new Color(0.75f, 0.4f, 1f);
                    default:
                        return new Color(0.85f, 0.85f, 0.85f);
                }
            }
        }
    }
}
