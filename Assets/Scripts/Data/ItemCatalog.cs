using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace Azulon.Collection
{
    [CreateAssetMenu(fileName = "ItemCatalog", menuName = "Azulon/Item Catalog", order = 2)]
    public class ItemCatalog : ScriptableObject
    {
        [FormerlySerializedAs("items")]
        [SerializeField] private List<ItemDefinition> _items = new List<ItemDefinition>();
        [FormerlySerializedAs("sets")]
        [SerializeField] private List<ItemSetDefinition> _sets = new List<ItemSetDefinition>();

        public IReadOnlyList<ItemDefinition> Items => _items;
        public IReadOnlyList<ItemSetDefinition> Sets => _sets;

        public bool TryGetItem(string itemId, out ItemDefinition item)
        {
            for (int i = 0; i < _items.Count; i++)
            {
                ItemDefinition candidate = _items[i];
                if (candidate != null && candidate.Id == itemId)
                {
                    item = candidate;
                    return true;
                }
            }

            item = null;
            return false;
        }
    }
}
