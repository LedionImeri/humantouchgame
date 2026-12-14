using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace HumanTouch
{
    /// <summary>
    /// Runtime global post-processing volume: bloom, vignette, grain, colour grading,
    /// plus scripted glitch/stab/warmth effects and the brightness setting.
    /// </summary>
    public class PostFX : MonoBehaviour
    {
        public static PostFX Instance { get; private set; }

        private Volume volume;
        private VolumeProfile profile;
        private Bloom bloom;
        private Vignette vignette;
        private FilmGrain grain;
        private ColorAdjustments color;
        private ChromaticAberration chroma;
        private LensDistortion lens;

        private float baseChroma = 0.08f;
        private float glitchAmount;
        private float brightness;
        private Color baseFilter = Color.white;
        private Coroutine filterRoutine;

        public static PostFX Ensure()
        {
            if (Instance != null) return Instance;
            return new GameObject("HT_PostFX").AddComponent<PostFX>();
        }

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            volume = gameObject.AddComponent<Volume>();
            volume.isGlobal = true;
            volume.priority = 50;
            profile = ScriptableObject.CreateInstance<VolumeProfile>();
            profile.name = "HT_RuntimeProfile";
            volume.sharedProfile = profile;

            bloom = profile.Add<Bloom>(false);
            bloom.intensity.Override(0.55f);
            bloom.threshold.Override(0.95f);
            bloom.scatter.Override(0.72f);

            vignette = profile.Add<Vignette>(false);
            vignette.intensity.Override(0.34f);
            vignette.smoothness.Override(0.45f);
            vignette.color.Override(Color.black);

            grain = profile.Add<FilmGrain>(false);
            grain.type.Override(FilmGrainLookup.Medium3);
            grain.intensity.Override(0.28f);
            grain.response.Override(0.75f);

            color = profile.Add<ColorAdjustments>(false);
            color.contrast.Override(10f);
            color.saturation.Override(-22f);
            color.postExposure.Override(0f);
            color.colorFilter.Override(Color.white);

            chroma = profile.Add<ChromaticAberration>(false);
            chroma.intensity.Override(baseChroma);

            lens = profile.Add<LensDistortion>(false);
            lens.intensity.Override(0f);

            var tm = profile.Add<Tonemapping>(false);
            tm.mode.Override(TonemappingMode.Neutral);
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
            if (profile != null) Destroy(profile);
        }

        /// <summary>Enables post-processing on a camera.</summary>
        public static void SetupCamera(Camera cam)
        {
            if (cam == null) return;
            var data = cam.GetUniversalAdditionalCameraData();
            if (data != null)
            {
                data.renderPostProcessing = true;
                data.antialiasing = AntialiasingMode.FastApproximateAntialiasing;
            }
        }

        public void SetBrightness(float b)
        {
            brightness = Mathf.Clamp(b, -1f, 1f);
            if (color != null) color.postExposure.Override(brightness * 1.2f);
        }

        private void Update()
        {
            if (glitchAmount > 0f)
            {
                glitchAmount = Mathf.MoveTowards(glitchAmount, 0f, Time.unscaledDeltaTime * 1.5f);
                chroma.intensity.Override(Mathf.Clamp01(baseChroma + glitchAmount * Random.Range(0.5f, 1f)));
                lens.intensity.Override(Random.Range(-0.35f, 0.35f) * glitchAmount);
                HUD.Instance?.SetGlitchOverlay(glitchAmount);
            }
            else
            {
                chroma.intensity.Override(baseChroma);
                lens.intensity.Override(0f);
            }
        }

        /// <summary>Short burst of digital distortion (0..1).</summary>
        public void Glitch(float amount)
        {
            glitchAmount = Mathf.Max(glitchAmount, Mathf.Clamp01(amount));
        }

        public void SetBaseChroma(float v) => baseChroma = v;

        public void SetVignette(float intensity, Color c)
        {
            vignette.intensity.Override(intensity);
            vignette.color.Override(c);
        }

        public void SetSaturation(float s) => color.saturation.Override(s);

        /// <summary>Smoothly tints the whole image (e.g. red for violence, warm for the ending).</summary>
        public void FadeFilter(Color target, float seconds)
        {
            if (filterRoutine != null) StopCoroutine(filterRoutine);
            filterRoutine = StartCoroutine(FilterRoutine(target, seconds));
        }

        private IEnumerator FilterRoutine(Color target, float seconds)
        {
            Color start = color.colorFilter.value;
            for (float t = 0; t < seconds; t += Time.unscaledDeltaTime)
            {
                color.colorFilter.Override(Color.Lerp(start, target, t / seconds));
                yield return null;
            }
            color.colorFilter.Override(target);
        }

        /// <summary>Red flash used for the stab.</summary>
        public IEnumerator StabFlash()
        {
            color.colorFilter.Override(new Color(1f, 0.25f, 0.2f));
            vignette.color.Override(new Color(0.5f, 0f, 0f));
            vignette.intensity.Override(0.6f);
            Glitch(0.8f);
            yield return new WaitForSecondsRealtime(0.15f);
            FadeFilter(new Color(0.9f, 0.6f, 0.6f), 1.5f);
        }

        public void ResetLook()
        {
            if (filterRoutine != null) StopCoroutine(filterRoutine);
            color.colorFilter.Override(Color.white);
            color.saturation.Override(-22f);
            vignette.color.Override(Color.black);
            vignette.intensity.Override(0.34f);
            baseChroma = 0.08f;
            glitchAmount = 0f;
            HUD.Instance?.SetGlitchOverlay(0f);
        }
    }
}
