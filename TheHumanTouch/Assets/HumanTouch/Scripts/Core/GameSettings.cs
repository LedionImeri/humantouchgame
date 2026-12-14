using System.Collections.Generic;
using UnityEngine;

namespace HumanTouch
{
    /// <summary>Player settings persisted in PlayerPrefs and applied to the running game.</summary>
    public static class GameSettings
    {
        public static float Sensitivity = 1f;   // multiplier, 0.2 - 3
        public static float Master = 0.9f;
        public static float Music = 0.7f;
        public static float Sfx = 0.9f;
        public static float Brightness = 0f;    // post exposure, -1 .. 1
        public static int ResolutionIndex = -1;
        public static bool Fullscreen = true;
        public static int Quality = -1;

        private static bool loaded;

        public static void Load()
        {
            if (loaded) return;
            loaded = true;
            Sensitivity = PlayerPrefs.GetFloat("HT_Sens", 1f);
            Master = PlayerPrefs.GetFloat("HT_Master", 0.9f);
            Music = PlayerPrefs.GetFloat("HT_Music", 0.7f);
            Sfx = PlayerPrefs.GetFloat("HT_Sfx", 0.9f);
            Brightness = PlayerPrefs.GetFloat("HT_Bright", 0f);
            ResolutionIndex = PlayerPrefs.GetInt("HT_Res", -1);
            Fullscreen = PlayerPrefs.GetInt("HT_Full", Screen.fullScreen ? 1 : 0) == 1;
            Quality = PlayerPrefs.GetInt("HT_Quality", QualitySettings.GetQualityLevel());
        }

        public static void Save()
        {
            PlayerPrefs.SetFloat("HT_Sens", Sensitivity);
            PlayerPrefs.SetFloat("HT_Master", Master);
            PlayerPrefs.SetFloat("HT_Music", Music);
            PlayerPrefs.SetFloat("HT_Sfx", Sfx);
            PlayerPrefs.SetFloat("HT_Bright", Brightness);
            PlayerPrefs.SetInt("HT_Res", ResolutionIndex);
            PlayerPrefs.SetInt("HT_Full", Fullscreen ? 1 : 0);
            PlayerPrefs.SetInt("HT_Quality", Quality);
            PlayerPrefs.Save();
        }

        /// <summary>Applies audio and brightness (cheap, safe to call every change).</summary>
        public static void ApplyRuntime()
        {
            AudioListener.volume = Mathf.Clamp01(Master);
            AudioManager.Instance?.RefreshVolumes();
            PostFX.Instance?.SetBrightness(Brightness);
        }

        /// <summary>Applies display settings (resolution, window mode, quality).</summary>
        public static void ApplyDisplay()
        {
            var names = QualitySettings.names;
            if (Quality >= 0 && Quality < names.Length && QualitySettings.GetQualityLevel() != Quality)
                QualitySettings.SetQualityLevel(Quality, true);

            var res = Resolutions();
            var mode = Fullscreen ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed;
            if (ResolutionIndex >= 0 && ResolutionIndex < res.Count)
                Screen.SetResolution(res[ResolutionIndex].x, res[ResolutionIndex].y, mode);
            else
                Screen.fullScreenMode = mode;
        }

        private static List<Vector2Int> cachedRes;

        public static List<Vector2Int> Resolutions()
        {
            if (cachedRes != null) return cachedRes;
            cachedRes = new List<Vector2Int>();
            foreach (var r in Screen.resolutions)
            {
                var v = new Vector2Int(r.width, r.height);
                if (v.x >= 800 && !cachedRes.Contains(v)) cachedRes.Add(v);
            }
            if (cachedRes.Count == 0) cachedRes.Add(new Vector2Int(1920, 1080));
            return cachedRes;
        }

        public static string ResolutionLabel()
        {
            var res = Resolutions();
            if (ResolutionIndex < 0 || ResolutionIndex >= res.Count) return "Native";
            return res[ResolutionIndex].x + " x " + res[ResolutionIndex].y;
        }
    }
}
