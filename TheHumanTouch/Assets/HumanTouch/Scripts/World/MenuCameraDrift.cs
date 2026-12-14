using UnityEngine;

namespace HumanTouch
{
    /// <summary>Slow handheld-style drift for the main menu camera.</summary>
    public class MenuCameraDrift : MonoBehaviour
    {
        private Vector3 basePos;
        private Quaternion baseRot;

        private void Start()
        {
            basePos = transform.position;
            baseRot = transform.rotation;
        }

        private void Update()
        {
            float t = Time.unscaledTime;
            transform.position = basePos + new Vector3(Mathf.Sin(t * 0.13f) * 0.12f, Mathf.Sin(t * 0.21f) * 0.04f, Mathf.Sin(t * 0.09f) * 0.1f);
            transform.rotation = baseRot * Quaternion.Euler(Mathf.Sin(t * 0.17f) * 0.8f, Mathf.Sin(t * 0.11f) * 1.5f, 0);
        }
    }
}
