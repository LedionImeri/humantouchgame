using System.Collections;
using UnityEngine;

namespace HumanTouch
{
    /// <summary>A panel/grate that swings open around its pivot (vent covers).</summary>
    public class HingedPanel : RegisteredBehaviour<HingedPanel>
    {
        public Vector3 openEuler = new Vector3(-100, 0, 0);
        public float duration = 1.2f;
        public bool isOpen;

        private Quaternion closedRot;

        protected override void Awake()
        {
            base.Awake();
            closedRot = transform.localRotation;
        }

        public void Open(bool instant = false)
        {
            if (isOpen) return;
            isOpen = true;
            foreach (var c in GetComponentsInChildren<Collider>()) c.enabled = false;
            if (instant || !isActiveAndEnabled) transform.localRotation = closedRot * Quaternion.Euler(openEuler);
            else StartCoroutine(Swing());
        }

        private IEnumerator Swing()
        {
            Quaternion target = closedRot * Quaternion.Euler(openEuler);
            for (float t = 0; t < duration; t += Time.deltaTime)
            {
                float k = 1f - Mathf.Pow(1f - t / duration, 3f);
                transform.localRotation = Quaternion.Slerp(closedRot, target, k);
                yield return null;
            }
            transform.localRotation = target;
        }
    }
}
