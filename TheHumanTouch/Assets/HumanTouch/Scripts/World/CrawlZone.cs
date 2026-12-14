using System.Collections.Generic;
using UnityEngine;

namespace HumanTouch
{
    /// <summary>Axis-aligned volume (e.g. a vent) where the player is forced to crawl.</summary>
    public class CrawlZone : MonoBehaviour
    {
        public Vector3 size = Vector3.one;
        private static readonly List<CrawlZone> zones = new List<CrawlZone>();

        private void OnEnable() { if (!zones.Contains(this)) zones.Add(this); }
        private void OnDisable() => zones.Remove(this);

        public Bounds WorldBounds => new Bounds(transform.position, size);

        public static bool Contains(Vector3 p)
        {
            for (int i = 0; i < zones.Count; i++)
                if (zones[i] != null && zones[i].WorldBounds.Contains(p)) return true;
            return false;
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = new Color(0.2f, 0.6f, 1f, 0.3f);
            Gizmos.DrawWireCube(transform.position, size);
        }
    }
}
