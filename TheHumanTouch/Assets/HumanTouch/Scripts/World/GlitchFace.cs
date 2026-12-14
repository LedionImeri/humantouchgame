using UnityEngine;

namespace HumanTouch
{
    /// <summary>The impostor's true face: animated digital noise with two red eyes.</summary>
    public class GlitchFace : MonoBehaviour
    {
        public Renderer face;
        public Renderer eyeL, eyeR;
        public Light eyeGlow;

        private Texture2D tex;
        private Material mat;
        private bool revealed;
        private float t;

        private void Awake()
        {
            if (face != null)
            {
                mat = face.material;
                tex = new Texture2D(24, 32, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };
                mat.SetTexture("_BaseMap", tex);
                mat.SetTexture("_EmissionMap", tex);
                mat.EnableKeyword("_EMISSION");
                mat.SetColor("_EmissionColor", Color.white * 0.8f);
            }
            SetRevealed(false);
        }

        public void SetRevealed(bool v)
        {
            revealed = v;
            if (face != null) face.enabled = v;
            if (eyeL != null) eyeL.enabled = v;
            if (eyeR != null) eyeR.enabled = v;
            if (eyeGlow != null) eyeGlow.enabled = v;
        }

        private void Update()
        {
            if (!revealed || tex == null) return;
            t += Time.deltaTime;
            if (Time.frameCount % 2 != 0) return;
            int w = tex.width, h = tex.height;
            var px = new Color32[w * h];
            int tear = Random.Range(0, h);
            for (int y = 0; y < h; y++)
            {
                int shift = Mathf.Abs(y - tear) < 3 ? Random.Range(-6, 6) : 0;
                for (int x = 0; x < w; x++)
                {
                    int xx = (x + shift + w) % w;
                    float n = Random.value;
                    byte g = (byte)(n * (n > 0.7f ? 230 : 60));
                    bool red = n > 0.96f;
                    px[y * w + xx] = red ? new Color32(220, 10, 20, 255) : new Color32(g, g, (byte)Mathf.Min(255, g + 20), 255);
                }
            }
            tex.SetPixels32(px);
            tex.Apply(false);
            float pulse = 2.5f + Mathf.Sin(t * 9f) * 1.2f + Random.Range(-0.5f, 0.5f);
            if (eyeL != null) eyeL.material.SetColor("_EmissionColor", new Color(1f, 0.05f, 0.03f) * pulse * 2f);
            if (eyeR != null) eyeR.material.SetColor("_EmissionColor", new Color(1f, 0.05f, 0.03f) * pulse * 2f);
            if (eyeGlow != null) eyeGlow.intensity = pulse * 0.4f;
        }
    }
}
