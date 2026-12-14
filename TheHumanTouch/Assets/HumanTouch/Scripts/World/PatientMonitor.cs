using TMPro;
using UnityEngine;

namespace HumanTouch
{
    /// <summary>Bedside monitor: periodic heart beeps, vitals text, flatline and "impossible" readings.</summary>
    public class PatientMonitor : RegisteredBehaviour<PatientMonitor>
    {
        public TextMeshPro text;
        public Renderer screen;
        public Transform blip;
        public int bpm = 64;

        public enum Mode { Normal, Flatline, Strange, Off }
        public Mode mode = Mode.Normal;

        private float nextBeat;
        private float blipX;
        private AudioSource flatline;
        private Material mat;
        private float strangeUntil;
        private int spo2;

        protected override void Awake()
        {
            base.Awake();
            if (screen != null) mat = screen.material;
            bpm += Random.Range(-6, 7);
            spo2 = Random.Range(95, 99);
            nextBeat = Time.time + Random.value;
        }

        public void SetMode(Mode m)
        {
            mode = m;
            if (m == Mode.Flatline)
            {
                if (flatline == null) flatline = AudioManager.CreateLoop(transform, ProceduralAudio.Flatline, 0.18f, 9f, SoundCategory.Sfx);
                else flatline.Play();
            }
            else if (flatline != null) flatline.Stop();
            Refresh();
        }

        /// <summary>Shows an impossible reading for a moment.</summary>
        public void ShowStrange(float seconds)
        {
            strangeUntil = Time.time + seconds;
            mode = Mode.Strange;
            Refresh();
        }

        private void Refresh()
        {
            if (text == null) return;
            switch (mode)
            {
                case Mode.Flatline:
                    text.text = "HR  ---\n<size=60%>ASYSTOLE</size>";
                    text.color = new Color(1f, 0.3f, 0.25f);
                    break;
                case Mode.Strange:
                    text.text = "HR  000\n<size=60%>STATUS: AWAKE</size>";
                    text.color = new Color(1f, 0.9f, 0.9f);
                    break;
                case Mode.Off:
                    text.text = "";
                    break;
                default:
                    text.text = "HR  " + bpm.ToString("000") + "\n<size=60%>SpO2 " + spo2 + "%</size>";
                    text.color = new Color(0.5f, 0.95f, 0.6f);
                    break;
            }
            if (mat != null)
            {
                Color c = mode == Mode.Flatline ? new Color(0.6f, 0.08f, 0.06f) : (mode == Mode.Off ? Color.black : new Color(0.1f, 0.35f, 0.2f));
                mat.SetColor("_EmissionColor", c);
            }
        }

        private void Start() => Refresh();

        private void Update()
        {
            if (mode == Mode.Strange && Time.time > strangeUntil) { mode = Mode.Normal; Refresh(); }
            if (mode == Mode.Normal && Time.time >= nextBeat)
            {
                nextBeat = Time.time + 60f / Mathf.Max(20, bpm);
                AudioManager.Instance?.PlayAt(ProceduralAudio.HeartBeep, transform.position, 0.12f, 1f, 7f);
                blipX = 0f;
            }
            if (blip != null)
            {
                if (mode == Mode.Normal) blipX = Mathf.Min(1f, blipX + Time.deltaTime * 1.5f);
                var p = blip.localPosition;
                p.x = Mathf.Lerp(-0.12f, 0.12f, blipX);
                p.y = (mode == Mode.Normal && blipX < 0.12f) ? -0.03f + Mathf.Sin(blipX / 0.12f * Mathf.PI) * 0.06f : -0.03f;
                blip.localPosition = p;
                blip.gameObject.SetActive(mode == Mode.Normal || mode == Mode.Flatline);
            }
        }
    }
}
