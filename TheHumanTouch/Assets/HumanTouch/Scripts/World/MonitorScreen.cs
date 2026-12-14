using System.Collections;
using TMPro;
using UnityEngine;

namespace HumanTouch
{
    /// <summary>A world-space screen: emissive surface + TextMeshPro text with glitch and power states.</summary>
    public class MonitorScreen : RegisteredBehaviour<MonitorScreen>
    {
        public Renderer screen;
        public TextMeshPro text;
        public Color color = new Color(0.55f, 0.8f, 0.9f);
        public float emission = 1.2f;
        public bool startOn = true;
        public Light glow;

        private Material mat;
        private bool on;
        private string current = "";
        private float glitchUntil;
        private float glowBase;

        protected override void Awake()
        {
            base.Awake();
            if (screen != null) mat = screen.material;
            if (text != null) current = text.text;
            if (glow != null) glowBase = glow.intensity;
            SetPower(startOn);
        }

        public bool IsOn => on;

        public void SetPower(bool value)
        {
            on = value;
            ApplyColor();
            if (text != null) text.enabled = on;
            if (glow != null) glow.enabled = on;
        }

        public void SetColor(Color c)
        {
            color = c;
            ApplyColor();
        }

        private void ApplyColor()
        {
            if (mat != null)
            {
                mat.SetColor("_BaseColor", on ? color * 0.25f : new Color(0.02f, 0.02f, 0.025f));
                mat.SetColor("_EmissionColor", on ? color * emission : Color.black);
            }
            if (text != null) text.color = Color.Lerp(color, Color.white, 0.35f);
            if (glow != null) glow.color = color;
        }

        public void SetText(string s)
        {
            current = s ?? "";
            if (text != null) text.text = current;
        }

        public void Glitch(float seconds) => glitchUntil = Time.time + seconds;

        private void Update()
        {
            if (!on || text == null) return;
            if (Time.time < glitchUntil)
            {
                text.text = HUD.Scramble(current, 0.3f);
                if (mat != null) mat.SetColor("_EmissionColor", color * emission * Random.Range(0.2f, 1.8f));
                if (glow != null) glow.intensity = glowBase * Random.Range(0.2f, 1.6f);
            }
            else if (text.text != current)
            {
                text.text = current;
                ApplyColor();
                if (glow != null) glow.intensity = glowBase;
            }
        }

        /// <summary>Types text onto the screen over time.</summary>
        public IEnumerator TypeText(string s, float cps = 40f)
        {
            current = s ?? "";
            if (text == null) yield break;
            text.text = current;
            text.maxVisibleCharacters = 0;
            for (int i = 0; i <= current.Length; i++)
            {
                text.maxVisibleCharacters = i;
                yield return new WaitForSeconds(1f / cps);
            }
            text.maxVisibleCharacters = 99999;
        }
    }
}
