using UnityEngine;

namespace HumanTouch
{
    public enum LightState { Normal, Off, Emergency, Warm }

    /// <summary>
    /// A ceiling fixture: realtime light + emissive tube + hum. Supports zone-wide state changes
    /// (normal / off / emergency / warm), random flicker and a global "aggression" level that
    /// makes the facility's lights harsher after violent choices.
    /// </summary>
    public class FacilityLight : RegisteredBehaviour<FacilityLight>
    {
        public string zone = "";
        public Light lightSource;
        public Renderer emissive;
        public Color normalColor = new Color(0.92f, 0.95f, 1f);
        public float normalIntensity = 2f;
        public Color emergencyColor = new Color(0.9f, 0.12f, 0.08f);
        [Range(0, 1)] public float flickerChance = 0.0f;
        public bool hum = true;
        public LightState state = LightState.Normal;

        /// <summary>0..1, raised after the guard is killed: more flicker, redder light.</summary>
        public static float Aggression;

        private Material mat;
        private Color emissiveBase;
        private float level = 1f;
        private float flickerTimer;
        private float flickerValue = 1f;
        private AudioSource humSource;

        protected override void Awake()
        {
            base.Awake();
            if (emissive != null) mat = emissive.material;
            if (mat != null && mat.HasProperty("_EmissionColor")) emissiveBase = mat.GetColor("_EmissionColor");
            else emissiveBase = normalColor * 2f;
        }

        private void Start()
        {
            if (hum && AudioManager.Instance != null)
                humSource = AudioManager.CreateLoop(transform, ProceduralAudio.Hum, 0.05f, 6f, SoundCategory.Ambience);
            Apply(true);
        }

        public static void SetZone(string zone, LightState s)
        {
            foreach (var l in All) if (l != null && l.zone == zone) l.state = s;
        }

        public static void SetAll(LightState s)
        {
            foreach (var l in All) if (l != null) l.state = s;
        }

        public void SetState(LightState s) => state = s;

        private void Update() => Apply(false);

        private void Apply(bool instant)
        {
            float target;
            Color col;
            switch (state)
            {
                case LightState.Off: target = 0f; col = normalColor; break;
                case LightState.Emergency: target = 0.38f; col = emergencyColor; break;
                case LightState.Warm: target = 1.1f; col = new Color(1f, 0.78f, 0.55f); break;
                default: target = 1f; col = normalColor; break;
            }
            if (Aggression > 0f && state != LightState.Warm)
                col = Color.Lerp(col, new Color(1f, 0.35f, 0.3f), Aggression * 0.45f);

            level = instant ? target : Mathf.MoveTowards(level, target, Time.deltaTime * 2.5f);

            // flicker
            float chance = flickerChance + Aggression * 0.25f;
            if (state != LightState.Off && chance > 0f)
            {
                flickerTimer -= Time.deltaTime;
                if (flickerTimer <= 0f)
                {
                    bool burst = Random.value < chance;
                    flickerValue = burst ? Random.Range(0f, 0.35f) : 1f;
                    flickerTimer = burst ? Random.Range(0.03f, 0.12f) : Random.Range(0.2f, 1.6f);
                }
            }
            else flickerValue = 1f;

            float v = level * flickerValue;
            if (lightSource != null)
            {
                lightSource.intensity = normalIntensity * v;
                lightSource.color = col;
                lightSource.enabled = v > 0.01f;
            }
            if (mat != null)
            {
                float m = state == LightState.Emergency ? 0.5f : 1f;
                Color e = (state == LightState.Normal ? emissiveBase : col * 2.2f) * v * m;
                mat.SetColor("_EmissionColor", e);
            }
            if (humSource != null)
                AudioManager.SetLoopVolume(humSource, 0.05f * (state == LightState.Off ? 0f : v));
        }

        /// <summary>Hard cut with a clunk (used for the "light turns off behind you" moment).</summary>
        public void Kill()
        {
            state = LightState.Off;
            level = 0f;
            Apply(true);
            AudioManager.Instance?.PlayAt(ProceduralAudio.Clunk, transform.position, 0.8f, 0.8f, 25f);
        }
    }
}
