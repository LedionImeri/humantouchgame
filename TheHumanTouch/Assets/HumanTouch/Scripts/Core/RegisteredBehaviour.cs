using System.Collections.Generic;
using UnityEngine;

namespace HumanTouch
{
    /// <summary>
    /// Base class that lets components find each other by string id at runtime,
    /// so the generated scene needs no hand-wired inspector references.
    /// </summary>
    public abstract class RegisteredBehaviour<T> : MonoBehaviour where T : RegisteredBehaviour<T>
    {
        public string id;

        private static readonly Dictionary<string, T> map = new Dictionary<string, T>();
        public static readonly List<T> All = new List<T>();

        protected virtual void Awake()
        {
            if (!string.IsNullOrEmpty(id)) map[id] = (T)this;
            if (!All.Contains((T)this)) All.Add((T)this);
        }

        protected virtual void OnDestroy()
        {
            if (!string.IsNullOrEmpty(id) && map.TryGetValue(id, out var v) && v == this) map.Remove(id);
            All.Remove((T)this);
        }

        public static T Get(string key)
        {
            if (string.IsNullOrEmpty(key)) return null;
            if (map.TryGetValue(key, out var v) && v != null) return v;
            return null;
        }
    }
}
