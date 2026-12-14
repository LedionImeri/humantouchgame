using UnityEngine;

namespace HumanTouch
{
    public enum MannequinPose { Standing, SeatedPanic, SeatedCalm, SeatedDead, StandingTense, Lying }

    /// <summary>
    /// Procedurally animated primitive humanoid (guard, Dr. Ferdinand, patients).
    /// Pivots are created by the facility builder; poses blend smoothly.
    /// </summary>
    public class Mannequin : RegisteredBehaviour<Mannequin>
    {
        public Transform hips, torso, head, shoulderL, shoulderR, elbowL, elbowR, thighL, thighR, kneeL, kneeR;
        public MannequinPose pose = MannequinPose.Standing;
        public bool lookAtPlayer;
        public float lookRange = 6f;
        public GlitchFace glitchFace;

        private float seed;
        private float lookTimer;
        private Vector3 lookOffset;
        private Vector3 hipsBase;

        protected override void Awake()
        {
            base.Awake();
            seed = Random.value * 100f;
            if (hips != null) hipsBase = hips.localPosition;
        }

        public void SetPose(MannequinPose p) => pose = p;

        private static void Rot(Transform t, Vector3 euler, float k)
        {
            if (t == null) return;
            t.localRotation = Quaternion.Slerp(t.localRotation, Quaternion.Euler(euler), k);
        }

        private void LateUpdate()
        {
            float time = Time.time + seed;
            float k = 1f - Mathf.Exp(-Time.deltaTime * 8f);
            float breathe = Mathf.Sin(time * 1.6f);

            Vector3 torsoE = Vector3.zero, headE = Vector3.zero;
            Vector3 shL = new Vector3(0, 0, 6), shR = new Vector3(0, 0, -6), elL = Vector3.zero, elR = Vector3.zero;
            Vector3 thL = Vector3.zero, thR = Vector3.zero, knL = Vector3.zero, knR = Vector3.zero;
            Vector3 jitter = Vector3.zero;

            switch (pose)
            {
                case MannequinPose.Standing:
                    torsoE = new Vector3(breathe * 1.2f, 0, 0);
                    headE = new Vector3(4 + breathe, Mathf.Sin(time * 0.3f) * 12f, 0);
                    break;
                case MannequinPose.StandingTense:
                    torsoE = new Vector3(4 + breathe * 2f, 0, 0);
                    headE = new Vector3(8, Mathf.Sin(time * 0.7f) * 4f, Mathf.Sin(time * 0.5f) * 6f);
                    shL = new Vector3(-10, 0, 12); shR = new Vector3(-10, 0, -12);
                    elL = new Vector3(-30, 0, 0); elR = new Vector3(-30, 0, 0);
                    break;
                case MannequinPose.SeatedPanic:
                {
                    float rock = Mathf.Sin(time * 3.2f) * 8f;
                    torsoE = new Vector3(26 + rock, 0, 0);
                    // jerky look-arounds
                    lookTimer -= Time.deltaTime;
                    if (lookTimer <= 0f)
                    {
                        lookTimer = Random.Range(0.4f, 2.2f);
                        lookOffset = Random.value < 0.5f ? Vector3.zero : new Vector3(Random.Range(-10f, 20f), Random.Range(-55f, 55f), 0);
                    }
                    headE = new Vector3(20, 0, 0) + lookOffset;
                    shL = new Vector3(-145, 0, -22); shR = new Vector3(-145, 0, 22);
                    elL = new Vector3(-95, 0, 0); elR = new Vector3(-95, 0, 0);
                    thL = new Vector3(-90, 0, 4); thR = new Vector3(-90, 0, -4);
                    knL = new Vector3(95, 0, 0); knR = new Vector3(95, 0, 0);
                    jitter = Random.insideUnitSphere * 0.006f;
                    break;
                }
                case MannequinPose.SeatedCalm:
                    torsoE = new Vector3(10 + breathe * 1.5f, 0, 0);
                    headE = new Vector3(6, 0, 0);
                    shL = new Vector3(-35, 0, 8); shR = new Vector3(-35, 0, -8);
                    elL = new Vector3(-40, 0, 0); elR = new Vector3(-40, 0, 0);
                    thL = new Vector3(-90, 0, 4); thR = new Vector3(-90, 0, -4);
                    knL = new Vector3(90, 0, 0); knR = new Vector3(90, 0, 0);
                    jitter = Random.insideUnitSphere * 0.0015f;
                    break;
                case MannequinPose.SeatedDead:
                    torsoE = new Vector3(58, 0, 8);
                    headE = new Vector3(35, 15, 20);
                    shL = new Vector3(-50, 0, 10); shR = new Vector3(-20, 0, -15);
                    elL = new Vector3(-10, 0, 0); elR = new Vector3(-5, 0, 0);
                    thL = new Vector3(-90, 0, 8); thR = new Vector3(-90, 0, -10);
                    knL = new Vector3(85, 0, 0); knR = new Vector3(95, 0, 0);
                    k = 1f;
                    break;
                case MannequinPose.Lying:
                    headE = new Vector3(0, Mathf.Sin(time * 0.05f) * 3f, 0);
                    torsoE = new Vector3(breathe * 0.6f, 0, 0);
                    break;
            }

            if (lookAtPlayer && head != null && PlayerController.Instance != null && pose != MannequinPose.SeatedDead)
            {
                var pc = PlayerController.Instance;
                Vector3 eye = pc.CamPivot != null ? pc.CamPivot.position : pc.transform.position + Vector3.up * 1.55f;
                Vector3 d = eye - head.position;
                if (d.magnitude < lookRange)
                {
                    Vector3 local = transform.InverseTransformDirection(d.normalized);
                    float yaw = Mathf.Clamp(Mathf.Atan2(local.x, local.z) * Mathf.Rad2Deg, -70, 70);
                    float pitch = Mathf.Clamp(-Mathf.Asin(Mathf.Clamp(local.y, -1, 1)) * Mathf.Rad2Deg, -30, 30);
                    headE = new Vector3(pitch - torsoE.x * 0.8f, yaw, 0);
                }
            }

            Rot(torso, torsoE, k);
            Rot(head, headE, pose == MannequinPose.SeatedPanic ? 1f - Mathf.Exp(-Time.deltaTime * 14f) : k);
            Rot(shoulderL, shL, k); Rot(shoulderR, shR, k);
            Rot(elbowL, elL, k); Rot(elbowR, elR, k);
            Rot(thighL, thL, k); Rot(thighR, thR, k);
            Rot(kneeL, knL, k); Rot(kneeR, knR, k);
            if (hips != null) hips.localPosition = hipsBase + jitter;
        }
    }
}
