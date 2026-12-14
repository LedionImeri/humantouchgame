using System;
using UnityEngine;

namespace HumanTouch
{
    /// <summary>
    /// Axis-aligned trigger volume polled against the player position each frame
    /// (no physics layers or rigidbodies needed). Raises <see cref="Entered"/> for StoryDirector.
    /// </summary>
    public class TriggerZone : RegisteredBehaviour<TriggerZone>
    {
        public Vector3 size = new Vector3(4, 3, 4);
        public bool once = true;

        public static event Action<string> Entered;
        public static event Action<string> Exited;

        [NonSerialized] public bool fired;
        private bool inside;

        public Bounds WorldBounds => new Bounds(transform.position, size);

        private void Update()
        {
            var p = PlayerController.Instance;
            if (p == null || GameManager.Instance == null || GameManager.Instance.Mode == GameMode.MainMenu) return;
            bool now = WorldBounds.Contains(p.transform.position + Vector3.up * 0.5f);
            if (now && !inside)
            {
                inside = true;
                if (!(once && fired))
                {
                    fired = true;
                    Entered?.Invoke(id);
                }
            }
            else if (!now && inside)
            {
                inside = false;
                Exited?.Invoke(id);
            }
        }

        public bool PlayerInside => inside;

        private void OnDrawGizmos()
        {
            Gizmos.color = new Color(1f, 0.4f, 0.1f, 0.35f);
            Gizmos.DrawWireCube(transform.position, size);
        }
    }
}
