using System;
using UnityEngine;

namespace Azulon.Collection
{
    public static class ViewBinding
    {
        public static Transform FindTransform(Transform root, string path)
        {
            Transform found = root.Find(path);
            if (found == null)
            {
                throw new InvalidOperationException($"[ViewBinding] Missing '{path}' under '{root.name}'.");
            }

            return found;
        }

        public static T FindComponent<T>(Transform root, string path) where T : Component
        {
            Transform found = FindTransform(root, path);
            T component = found.GetComponent<T>();
            if (component == null)
            {
                throw new InvalidOperationException($"[ViewBinding] Missing {typeof(T).Name} on '{path}' under '{root.name}'.");
            }

            return component;
        }

        public static T GetComponentRequired<T>(GameObject root) where T : Component
        {
            T component = root.GetComponent<T>();
            if (component == null)
            {
                throw new InvalidOperationException($"[ViewBinding] Missing {typeof(T).Name} on '{root.name}'.");
            }

            return component;
        }
    }
}
