using UnityEngine;

namespace HumanTouch
{
    /// <summary>Blinks an emissive renderer on and off (server LEDs).</summary>
    public class Blinker : MonoBehaviour
    {
        public float rate = 1f;
        private Renderer r;
        private float phase;

        private void Start()
        {
            r = GetComponent<Renderer>();
            phase = Random.value * 10f;
        }

        private void Update()
        {
            if (r == null) return;
            bool on = Mathf.Repeat(Time.time * rate + phase, 1f) < 0.6f;
            if (r.enabled != on) r.enabled = on;
        }
    }
}
