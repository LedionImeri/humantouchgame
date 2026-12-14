using UnityEngine;

namespace HumanTouch
{
    /// <summary>Wall camera that tracks the player, until told to stop (then it stares at the wall).</summary>
    public class SecurityCamera : RegisteredBehaviour<SecurityCamera>
    {
        public Transform head;
        public Renderer led;
        public bool follow = true;
        public float range = 14f;
        public float turnSpeed = 60f;

        private Quaternion restRotation;
        private Quaternion stoppedRotation;
        private bool stopped;
        private Material ledMat;

        private void Start()
        {
            if (head == null) head = transform;
            restRotation = head.rotation;
            if (led != null) ledMat = led.material;
        }

        public void StopFollowing()
        {
            if (stopped) return;
            stopped = true;
            follow = false;
            stoppedRotation = Quaternion.LookRotation(Vector3.down * 0.6f + -transform.forward * 0.4f + transform.right * 0.3f);
            AudioManager.Instance?.PlayAt(ProceduralAudio.Clunk, head.position, 0.5f, 1.6f, 12f);
        }

        private void Update()
        {
            if (head == null) return;
            Quaternion target = stopped ? stoppedRotation : restRotation;
            var p = PlayerController.Instance;
            if (follow && p != null)
            {
                Vector3 eye = p.transform.position + Vector3.up * 1.5f;
                Vector3 d = eye - head.position;
                if (d.magnitude < range) target = Quaternion.LookRotation(d.normalized);
            }
            head.rotation = Quaternion.RotateTowards(head.rotation, target, turnSpeed * Time.deltaTime);
            if (ledMat != null)
            {
                bool lit = !stopped && Mathf.Repeat(Time.time, 1.2f) < 0.15f;
                ledMat.SetColor("_EmissionColor", lit ? new Color(3f, 0.2f, 0.15f) : new Color(0.15f, 0.01f, 0.01f));
            }
        }
    }
}
