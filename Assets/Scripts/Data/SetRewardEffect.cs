using UnityEngine;

namespace Azulon.Collection
{
    /// <summary>
    /// Extensible set-completion reward. Subclass for new reward behaviors.
    /// </summary>
    public abstract class SetRewardEffect : ScriptableObject
    {
        public abstract void Apply(SetCompletionContext context);
        public abstract string GetUnlockedLabel(int amount);
    }

    public readonly struct SetCompletionContext
    {
        public ItemSetDefinition Set { get; }

        public SetCompletionContext(ItemSetDefinition set)
        {
            Set = set;
        }
    }
}
