using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace HumanTouch
{
    /// <summary>Main menu, pause menu, settings, credits and ending screens - all built in code.</summary>
    public class MenuUI : MonoBehaviour
    {
        public static MenuUI Instance { get; private set; }

        private RectTransform root;
        private RectTransform mainPanel, pausePanel, settingsPanel, creditsPanel, endingPanel;
        private Button continueButton;
        private Image warningDot;
        private CanvasGroup mainGroup;
        private TextMeshProUGUI endingTitle, endingSub, endingSmall;
        private CanvasGroup endingGroup;
        private Button endingButton;
        private bool settingsFromPause;

        public bool InSubPanel => (settingsPanel != null && settingsPanel.gameObject.activeSelf) || (creditsPanel != null && creditsPanel.gameObject.activeSelf);

        public static MenuUI Ensure(Transform parent)
        {
            if (Instance != null) return Instance;
            var go = new GameObject("HT_Menus");
            go.transform.SetParent(parent, false);
            return go.AddComponent<MenuUI>();
        }

        private void Awake()
        {
            Instance = this;
            var canvas = UIFactory.CreateCanvas("MenuCanvas", 30, transform);
            root = (RectTransform)canvas.transform;
            BuildMain();
            BuildPause();
            BuildSettings();
            BuildCredits();
            BuildEnding();
            HideAll();
        }

        private void OnDestroy() { if (Instance == this) Instance = null; }

        // ---------------- Main ----------------

        private Button MenuButton(Transform parent, string label, float y, Action a, bool dark = false)
        {
            var b = UIFactory.Button(parent, "Btn_" + label, label, new Vector2(520, 62), () => a(),
                new Color(1, 1, 1, 0), dark ? new Color(0.92f, 0.92f, 0.92f) : Palette.Ink,
                dark ? new Color(0.55f, 0.75f, 0.85f, 0.35f) : new Color(0.55f, 0.75f, 0.85f, 0.45f), 30);
            var img = b.GetComponent<Image>();
            img.color = dark ? new Color(1, 1, 1, 0.04f) : new Color(0, 0, 0, 0.035f);
            var rt = (RectTransform)b.transform;
            rt.anchorMin = rt.anchorMax = new Vector2(0, 1);
            rt.pivot = new Vector2(0, 1);
            rt.anchoredPosition = new Vector2(dark ? 0 : 90, y);
            UIFactory.Label(b).characterSpacing = 8f;
            return b;
        }

        private void BuildMain()
        {
            mainPanel = UIFactory.Stretch(root, "Main");
            mainGroup = mainPanel.gameObject.AddComponent<CanvasGroup>();

            var shade = UIFactory.Stretch(mainPanel, "Shade");
            UIFactory.Image(shade, new Color(0, 0, 0, 0.25f));

            var left = UIFactory.Rect(mainPanel, "Left", new Vector2(0, 0), new Vector2(0, 1), Vector2.zero, new Vector2(760, 0));
            UIFactory.Image(left, new Color(0.88f, 0.875f, 0.85f, 0.97f));
            var edge = UIFactory.Rect(left, "Edge", new Vector2(1, 0), new Vector2(1, 1), new Vector2(-4, 0), Vector2.zero);
            UIFactory.Image(edge, new Color(0.7f, 0.12f, 0.1f, 0.85f));

            // logo block
            var logoMark = UIFactory.Box(left, "LogoMark", new Vector2(0, 1), new Vector2(0, 1), new Vector2(90, -110), new Vector2(38, 38));
            UIFactory.Image(logoMark, Palette.Ink);
            var logoInner = UIFactory.Box(logoMark, "Inner", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(16, 16));
            UIFactory.Image(logoInner, new Color(0.88f, 0.875f, 0.85f));
            var company = UIFactory.Rect(left, "Company", new Vector2(0, 1), new Vector2(1, 1), new Vector2(146, -150), new Vector2(-40, -104));
            UIFactory.Text(company, "BLACKWALL LABORATORIES", 22, Palette.Ink, TextAlignmentOptions.MidlineLeft, FontStyles.Bold).characterSpacing = 14f;

            var title = UIFactory.Rect(left, "Title", new Vector2(0, 1), new Vector2(1, 1), new Vector2(86, -390), new Vector2(-40, -200));
            var tt = UIFactory.Text(title, "THE\nHUMAN TOUCH", 92, Palette.Ink, TextAlignmentOptions.TopLeft, FontStyles.Bold);
            tt.lineSpacing = -18f;
            tt.characterSpacing = 6f;
            var slogan = UIFactory.Rect(left, "Slogan", new Vector2(0, 1), new Vector2(1, 1), new Vector2(92, -450), new Vector2(-40, -400));
            UIFactory.Text(slogan, "Advancing Intelligence. Preserving Humanity.", 22, new Color(0.35f, 0.36f, 0.37f), TextAlignmentOptions.TopLeft, FontStyles.Italic);

            float y = -520;
            MenuButton(left, "NEW GAME", y, () => GameManager.Instance?.RequestNewGame());
            continueButton = MenuButton(left, "CONTINUE", y - 70, () => GameManager.Instance?.RequestContinue());
            MenuButton(left, "SETTINGS", y - 140, () => ShowSettings(false));
            MenuButton(left, "CREDITS", y - 210, ShowCredits);
            MenuButton(left, "QUIT", y - 280, () => GameManager.Instance?.Quit());

            var dot = UIFactory.Box(left, "WarningDot", new Vector2(0, 0), new Vector2(0, 0), new Vector2(98, 66), new Vector2(14, 14));
            warningDot = UIFactory.Image(dot, Palette.Red, UIFactory.Circle);
            var status = UIFactory.Rect(left, "Status", new Vector2(0, 0), new Vector2(1, 0), new Vector2(124, 50), new Vector2(-40, 82));
            UIFactory.Text(status, "FACILITY STATUS: LOCKDOWN  //  SUBLEVEL 4", 16, new Color(0.55f, 0.15f, 0.12f), TextAlignmentOptions.MidlineLeft).characterSpacing = 6f;
            var ver = UIFactory.Rect(left, "Version", new Vector2(0, 0), new Vector2(1, 0), new Vector2(92, 18), new Vector2(-40, 44));
            UIFactory.Text(ver, "BWL-OS 4.1.2  //  FROSTGAMEJAM BUILD", 13, new Color(0.45f, 0.46f, 0.47f), TextAlignmentOptions.MidlineLeft).characterSpacing = 6f;

            var hint = UIFactory.Rect(mainPanel, "Hint", new Vector2(1, 0), new Vector2(1, 0), new Vector2(-900, 30), new Vector2(-50, 70));
            UIFactory.Text(hint, "HEADPHONES RECOMMENDED", 15, new Color(0.8f, 0.8f, 0.8f, 0.5f), TextAlignmentOptions.MidlineRight).characterSpacing = 10f;
        }

        // ---------------- Pause ----------------

        private void BuildPause()
        {
            pausePanel = UIFactory.Stretch(root, "Pause");
            UIFactory.Image(pausePanel, new Color(0.02f, 0.025f, 0.03f, 0.82f), null, true);
            var col = UIFactory.Box(pausePanel, "Column", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 40), new Vector2(520, 560));
            var t = UIFactory.Rect(col, "Title", new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, -80), Vector2.zero);
            UIFactory.Text(t, "PAUSED", 44, new Color(0.92f, 0.92f, 0.92f), TextAlignmentOptions.TopLeft, FontStyles.Bold).characterSpacing = 20f;
            float y = -120;
            MenuButton(col, "RESUME", y, () => GameManager.Instance?.Resume(), true);
            MenuButton(col, "SETTINGS", y - 70, () => ShowSettings(true), true);
            MenuButton(col, "RESTART FROM CHECKPOINT", y - 140, () => GameManager.Instance?.RequestRestart(), true);
            MenuButton(col, "MAIN MENU", y - 210, () => GameManager.Instance?.RequestMainMenu(), true);
            MenuButton(col, "QUIT", y - 280, () => GameManager.Instance?.Quit(), true);
        }

        // ---------------- Settings ----------------

        private void BuildSettings()
        {
            settingsPanel = UIFactory.Stretch(root, "Settings");
            UIFactory.Image(settingsPanel, new Color(0.02f, 0.025f, 0.03f, 0.9f), null, true);
            var col = UIFactory.Box(settingsPanel, "Column", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(980, 820));
            var t = UIFactory.Rect(col, "Title", new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, -70), Vector2.zero);
            UIFactory.Text(t, "SETTINGS", 40, new Color(0.92f, 0.92f, 0.92f), TextAlignmentOptions.TopLeft, FontStyles.Bold).characterSpacing = 20f;

            Color lc = new Color(0.8f, 0.82f, 0.85f);
            Color track = new Color(0.2f, 0.21f, 0.22f);
            float y = -110, step = -70;

            SliderRow(col, "MOUSE SENSITIVITY", y, 0.2f, 3f, GameSettings.Sensitivity, v => { GameSettings.Sensitivity = v; }, lc, track); y += step;
            SliderRow(col, "MASTER VOLUME", y, 0f, 1f, GameSettings.Master, v => { GameSettings.Master = v; GameSettings.ApplyRuntime(); }, lc, track); y += step;
            SliderRow(col, "MUSIC VOLUME", y, 0f, 1f, GameSettings.Music, v => { GameSettings.Music = v; GameSettings.ApplyRuntime(); }, lc, track); y += step;
            SliderRow(col, "SFX VOLUME", y, 0f, 1f, GameSettings.Sfx, v => { GameSettings.Sfx = v; GameSettings.ApplyRuntime(); }, lc, track); y += step;
            SliderRow(col, "BRIGHTNESS", y, -1f, 1f, GameSettings.Brightness, v => { GameSettings.Brightness = v; GameSettings.ApplyRuntime(); }, lc, track); y += step;

            CyclerRow(col, "RESOLUTION", y, GameSettings.ResolutionLabel, d =>
            {
                int n = GameSettings.Resolutions().Count;
                GameSettings.ResolutionIndex = Mathf.Clamp(GameSettings.ResolutionIndex + d, -1, n - 1);
                GameSettings.ApplyDisplay();
            }, lc); y += step;
            CyclerRow(col, "DISPLAY MODE", y, () => GameSettings.Fullscreen ? "Fullscreen" : "Windowed", d =>
            {
                GameSettings.Fullscreen = !GameSettings.Fullscreen;
                GameSettings.ApplyDisplay();
            }, lc); y += step;
            CyclerRow(col, "QUALITY", y, () =>
            {
                var names = QualitySettings.names;
                int q = QualitySettings.GetQualityLevel();
                return q >= 0 && q < names.Length ? names[q] : "Default";
            }, d =>
            {
                int n = QualitySettings.names.Length;
                if (n == 0) return;
                GameSettings.Quality = (QualitySettings.GetQualityLevel() + d + n) % n;
                GameSettings.ApplyDisplay();
                if (PlayerController.Instance != null) PostFX.SetupCamera(PlayerController.Instance.Cam);
            }, lc); y += step;

            var back = MenuButton(col, "BACK", y - 30, () =>
            {
                GameSettings.Save();
                if (settingsFromPause) ShowPause(); else ShowMain();
            }, true);
        }

        private void SliderRow(Transform parent, string label, float y, float min, float max, float value, Action<float> set, Color lc, Color track)
        {
            UIFactory.Row(parent, label, y, 980, 24, lc, out var right);
            var s = UIFactory.Slider(right, "Slider", new Vector2(420, 40), min, max, value, v => set(v), track, Palette.PaleBlue);
            var rt = (RectTransform)s.transform;
            rt.anchorMin = rt.anchorMax = new Vector2(0, 0.5f);
            rt.pivot = new Vector2(0, 0.5f);
            rt.anchoredPosition = Vector2.zero;
        }

        private void CyclerRow(Transform parent, string label, float y, Func<string> value, Action<int> change, Color lc)
        {
            UIFactory.Row(parent, label, y, 980, 24, lc, out var right);
            var valRt = UIFactory.Box(right, "Value", new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(70, 0), new Vector2(300, 50));
            var txt = UIFactory.Text(valRt, value(), 24, Color.white, TextAlignmentOptions.Center);
            var prev = UIFactory.Button(right, "Prev", "<", new Vector2(56, 50), () => { change(-1); txt.text = value(); },
                new Color(0.15f, 0.16f, 0.17f), Color.white, Palette.PaleBlue, 26);
            var prt = (RectTransform)prev.transform;
            prt.anchorMin = prt.anchorMax = new Vector2(0, 0.5f); prt.pivot = new Vector2(0, 0.5f); prt.anchoredPosition = Vector2.zero;
            var next = UIFactory.Button(right, "Next", ">", new Vector2(56, 50), () => { change(1); txt.text = value(); },
                new Color(0.15f, 0.16f, 0.17f), Color.white, Palette.PaleBlue, 26);
            var nrt = (RectTransform)next.transform;
            nrt.anchorMin = nrt.anchorMax = new Vector2(0, 0.5f); nrt.pivot = new Vector2(0, 0.5f); nrt.anchoredPosition = new Vector2(380, 0);
        }

        // ---------------- Credits ----------------

        private void BuildCredits()
        {
            creditsPanel = UIFactory.Stretch(root, "Credits");
            UIFactory.Image(creditsPanel, new Color(0.02f, 0.025f, 0.03f, 0.94f), null, true);
            var col = UIFactory.Box(creditsPanel, "Column", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1000, 760));
            var t = UIFactory.Rect(col, "Text", Vector2.zero, Vector2.one, new Vector2(0, 120), Vector2.zero);
            UIFactory.Text(t,
                "<size=44><b>THE HUMAN TOUCH</b></size>\n<size=20><color=#9AA0A6>BLACKWALL LABORATORIES</color></size>\n\n" +
                "A psychological horror game made in 48 hours for FrostGameJam.\nTheme: <i>The Human Touch</i>\n\n" +
                "Design, code, world, sound and story built entirely with procedural\nUnity primitives, code-generated audio and TextMeshPro.\n\n" +
                "<color=#9AA0A6>\"Artificial intelligence can understand what humans say,\npredict what humans do, and imitate how humans feel.\nBut can it understand why we choose to care?\"</color>",
                24, new Color(0.9f, 0.9f, 0.9f), TextAlignmentOptions.Top);
            var back = UIFactory.Button(col, "Back", "BACK", new Vector2(240, 60), ShowMain,
                new Color(1, 1, 1, 0.05f), Color.white, Palette.PaleBlue, 28);
            ((RectTransform)back.transform).anchoredPosition = new Vector2(0, -330);
        }

        // ---------------- Ending ----------------

        private void BuildEnding()
        {
            endingPanel = UIFactory.Stretch(root, "Ending");
            endingGroup = endingPanel.gameObject.AddComponent<CanvasGroup>();
            UIFactory.Image(endingPanel, Color.black, null, true);
            var big = UIFactory.Box(endingPanel, "Title", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 90), new Vector2(1700, 140));
            endingTitle = UIFactory.Text(big, "", 64, Color.white, TextAlignmentOptions.Center, FontStyles.Bold);
            endingTitle.characterSpacing = 18f;
            var sub = UIFactory.Box(endingPanel, "Sub", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 0), new Vector2(1500, 60));
            endingSub = UIFactory.Text(sub, "", 28, new Color(0.8f, 0.8f, 0.8f), TextAlignmentOptions.Center);
            endingSub.characterSpacing = 10f;
            var small = UIFactory.Box(endingPanel, "Small", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -90), new Vector2(1400, 120));
            endingSmall = UIFactory.Text(small, "", 22, new Color(0.6f, 0.62f, 0.65f), TextAlignmentOptions.Center, FontStyles.Italic);
            endingButton = UIFactory.Button(endingPanel, "MainMenu", "RETURN TO MAIN MENU", new Vector2(460, 62),
                () => GameManager.Instance?.RequestMainMenu(), new Color(1, 1, 1, 0.06f), Color.white, Palette.PaleBlue, 26);
            ((RectTransform)endingButton.transform).anchoredPosition = new Vector2(0, -260);
        }

        public void ShowEnding(string title, string sub, string small, Color titleColor)
        {
            HideAll();
            endingPanel.gameObject.SetActive(true);
            endingTitle.text = title;
            endingTitle.color = titleColor;
            endingSub.text = sub;
            endingSmall.text = small;
            InputGate.OpenModal();
            StartCoroutine(EndingFade());
        }

        private IEnumerator EndingFade()
        {
            endingButton.gameObject.SetActive(false);
            endingGroup.alpha = 0f;
            for (float t = 0; t < 2f; t += Time.unscaledDeltaTime) { endingGroup.alpha = t / 2f; yield return null; }
            endingGroup.alpha = 1f;
            yield return new WaitForSecondsRealtime(2f);
            endingButton.gameObject.SetActive(true);
        }

        // ---------------- Panel switching ----------------

        public void HideAll()
        {
            mainPanel.gameObject.SetActive(false);
            pausePanel.gameObject.SetActive(false);
            settingsPanel.gameObject.SetActive(false);
            creditsPanel.gameObject.SetActive(false);
            endingPanel.gameObject.SetActive(false);
        }

        public void ShowMain()
        {
            HideAll();
            mainPanel.gameObject.SetActive(true);
            continueButton.interactable = SaveSystem.HasSave;
            UIFactory.Label(continueButton).alpha = SaveSystem.HasSave ? 1f : 0.3f;
        }

        public void ShowPause()
        {
            HideAll();
            pausePanel.gameObject.SetActive(true);
        }

        public void ShowSettings(bool fromPause)
        {
            settingsFromPause = fromPause;
            HideAll();
            settingsPanel.gameObject.SetActive(true);
        }

        public void ShowCredits()
        {
            HideAll();
            creditsPanel.gameObject.SetActive(true);
        }

        private void Update()
        {
            if (mainPanel.gameObject.activeSelf)
            {
                warningDot.color = new Color(Palette.Red.r, Palette.Red.g, Palette.Red.b, Mathf.PingPong(Time.unscaledTime * 1.6f, 1f) > 0.5f ? 1f : 0.15f);
                // occasional fluorescent flicker on the corporate panel
                mainGroup.alpha = UnityEngine.Random.value < 0.012f ? UnityEngine.Random.Range(0.86f, 0.95f) : Mathf.MoveTowards(mainGroup.alpha, 1f, Time.unscaledDeltaTime * 3f);
            }
        }
    }
}
