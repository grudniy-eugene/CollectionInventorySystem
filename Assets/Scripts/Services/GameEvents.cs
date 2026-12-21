using System;

namespace Azulon.Collection
{
    public sealed class GameEvents
    {
        public event Action<ItemDefinition> ItemAcquired;
        public event Action<ItemDefinition> ItemDestroyed;
        public event Action<ItemSetDefinition, int, int> SetProgressChanged;
        public event Action<ItemSetDefinition> SetCompleted;
        public event Action ProgressChanged;

        public void RaiseItemAcquired(ItemDefinition item)
        {
            ItemAcquired?.Invoke(item);
        }

        public void RaiseItemDestroyed(ItemDefinition item)
        {
            ItemDestroyed?.Invoke(item);
        }

        public void RaiseSetProgressChanged(ItemSetDefinition set, int owned, int required)
        {
            SetProgressChanged?.Invoke(set, owned, required);
        }

        public void RaiseSetCompleted(ItemSetDefinition set)
        {
            SetCompleted?.Invoke(set);
        }

        public void RaiseProgressChanged()
        {
            ProgressChanged?.Invoke();
        }
    }
}
