using System;
using System.Collections;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace HumanTouch
{
    /// <summary>
    /// Minimal gameplay HUD built in code: crosshair, prompt, objective, inventory, toasts,
    /// screen fades, glitch overlay, document reader and title cards.
    /// </summary>
    public class HUD : MonoBehaviour
    {
        public static HUD Instance { get; private set; }

        private Canvas canvas;
        private RectTransform root;
        private Image crosshair;
        private TextMeshProUGUI prompt;
        private CanvasGroup objectiveGroup;
        private TextMeshProUGUI objectiveText;
        private TextMeshProUGUI inventoryText;
        private TextMeshProUGUI toast;
        private CanvasGroup toastGroup;
        private TextMeshProUGUI saving;
        private CanvasGroup savingGroup;
        private Image fade;
        private RawImage glitch;
        private Texture2D glitchTex;
        private RectTransform gameplayGroup;
        private CanvasGroup gameplayCg;

        // document
        private RectTransform docPanel;
        private TextMeshProUGUI docTitle, docBody;
        private Action docClosed;
        private bool docOpen;
        private float docOpenedAt;

        // title card
        private CanvasGroup titleGroup;
        private TextMeshProUGUI titleBig, titleSmall;

        private Coroutine toastRoutine, objectiveRoutine, savingRoutine;
        private float glitchLevel;

        public static HUD Ensure(Transform parent)
        {
            if (Instance != null) return Instance;
            var go = new GameObject("HT_HUD");
            go.transform.SetParent(parent, false);
            return go.AddComponent<HUD>();
        }

        private void Awake()
        {
            Instance = this;
            canvas = UIFactory.CreateCanvas("HUDCanvas", 10, transform);
            root = (RectTransform)canvas.transform;

            gameplayGroup = UIFactory.Stretch(root, "Gameplay");
            gameplayCg = gameplayGroup.gameObject.AddComponent<CanvasGroup>();
            gameplayCg.interactable = false;
            gameplayCg.blocksRaycasts = false;

            var ch = UIFactory.Box(gameplayGroup, "Crosshair", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(6, 6));
            crosshair = UIFactory.Image(ch, new Color(1, 1, 1, 0.55f), UIFactory.Circle);

            var pr = UIFactory.Box(gameplayGroup, "Prompt", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 1f), new Vector2(0, -34), new Vector2(900, 60));
            prompt = UIFactory.Text(pr, "", 24, new Color(0.92f, 0.93f, 0.95f, 0.95f), TextAlignmentOptions.Top);
            prompt.characterSpacing = 4f;

            var obj = UIFactory.Box(gameplayGroup, "Objective", new Vector2(0, 1), new Vector2(0, 1), new Vector2(56, -48), new Vector2(760, 110));
            objectiveGroup = obj.gameObject.AddComponent<CanvasGroup>();
            var objLabel = UIFactory.Rect(obj, "Label", new Vector2(0, 1), new Vector2(1, 1), new Vector2(18, -30), new Vector2(0, 0));
            UIFactory.Text(objLabel, "OBJECTIVE", 15, new Color(0.75f, 0.2f, 0.18f, 0.9f)).characterSpacing = 10f;
            var bar = UIFactory.Rect(obj, "Bar", new Vector2(0, 0.15f), new Vector2(0, 1), new Vector2(0, 0), new Vector2(3, 0));
            UIFactory.Image(bar, new Color(0.78f, 0.12f, 0.1f, 0.8f));
            var objT = UIFactory.Rect(obj, "Text", new Vector2(0, 0), new Vector2(1, 1), new Vector2(18, 0), new Vector2(0, -34));
            objectiveText = UIFactory.Text(objT, "", 26, new Color(0.93f, 0.93f, 0.92f, 0.95f));
            objectiveText.characterSpacing = 2f;
            objectiveGroup.alpha = 0f;

            var inv = UIFactory.Box(gameplayGroup, "Inventory", new Vector2(1, 0), new Vector2(1, 0), new Vector2(-56, 48), new Vector2(600, 160));
            inventoryText = UIFactory.Text(inv, "", 18, new Color(0.8f, 0.85f, 0.9f, 0.75f), TextAlignmentOptions.BottomRight);
            inventoryText.characterSpacing = 6f;

            var to = UIFactory.Box(root, "Toast", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -150), new Vector2(1200, 80));
            toastGroup = to.gameObject.AddComponent<CanvasGroup>();
            toast = UIFactory.Text(to, "", 26, new Color(0.95f, 0.95f, 0.95f), TextAlignmentOptions.Center);
            toastGroup.alpha = 0f;

            var sv = UIFactory.Box(root, "Saving", new Vector2(0, 0), new Vector2(0, 0), new Vector2(56, 44), new Vector2(500, 40));
            savingGroup = sv.gameObject.AddComponent<CanvasGroup>();
            saving = UIFactory.Text(sv, "CHECKPOINT  //  PROGRESS SAVED", 16, new Color(0.55f, 0.78f, 0.88f, 0.9f));
            saving.characterSpacing = 6f;
            savingGroup.alpha = 0f;

            BuildDocument();
            BuildTitleCard();

            var gl = UIFactory.Stretch(root, "Glitch");
            glitch = gl.gameObject.AddComponent<RawImage>();
            glitch.raycastTarget = false;
            glitchTex = new Texture2D(64, 36, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Repeat };
            glitch.texture = glitchTex;
            glitch.color = new Color(1, 1, 1, 0);

            var f = UIFactory.Stretch(root, "Fade");
            fade = UIFactory.Image(f, new Color(0, 0, 0, 0));

            SetGameplayVisible(false);
        }

        private void OnDestroy() { if (Instance == this) Instance = null; }

        private void BuildDocument()
        {
            docPanel = UIFactory.Stretch(root, "Document");
            UIFactory.Image(docPanel, new Color(0, 0, 0, 0.78f), null, true);
            var paper = UIFactory.Box(docPanel, "Paper", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(920, 860));
            UIFactory.Image(paper, Palette.Paper);
            var head = UIFactory.Rect(paper, "Header", new Vector2(0, 1), new Vector2(1, 1), new Vector2(60, -70), new Vector2(-60, -30));
            UIFactory.Text(head, "BLACKWALL LABORATORIES  //  INTERNAL", 15, new Color(0.6f, 0.14f, 0.12f)).characterSpacing = 8f;
            var line = UIFactory.Rect(paper, "Rule", new Vector2(0, 1), new Vector2(1, 1), new Vector2(60, -78), new Vector2(-60, -76));
            UIFactory.Image(line, new Color(0.2f, 0.2f, 0.2f, 0.6f));
            var t = UIFactory.Rect(paper, "Title", new Vector2(0, 1), new Vector2(1, 1), new Vector2(60, -150), new Vector2(-60, -88));
            docTitle = UIFactory.Text(t, "", 30, Palette.Ink, TextAlignmentOptions.TopLeft, FontStyles.Bold);
            var b = UIFactory.Rect(paper, "Body", new Vector2(0, 0), new Vector2(1, 1), new Vector2(60, 80), new Vector2(-60, -165));
            docBody = UIFactory.Text(b, "", 23, new Color(0.15f, 0.15f, 0.16f), TextAlignmentOptions.TopLeft);
            docBody.lineSpacing = 8f;
            var hint = UIFactory.Rect(paper, "Hint", new Vector2(0, 0), new Vector2(1, 0), new Vector2(60, 24), new Vector2(-60, 64));
            UIFactory.Text(hint, "[E] / [ESC]  CLOSE", 16, new Color(0.35f, 0.35f, 0.35f), TextAlignmentOptions.BottomRight).characterSpacing = 6f;
            docPanel.gameObject.SetActive(false);
        }

        private void BuildTitleCard()
        {
            var tc = UIFactory.Stretch(root, "TitleCard");
            titleGroup = tc.gameObject.AddComponent<CanvasGroup>();
            titleGroup.blocksRaycasts = false;
            var big = UIFactory.Box(tc, "Big", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 40), new Vector2(1600, 140));
            titleBig = UIFactory.Text(big, "", 84, Color.white, TextAlignmentOptions.Center, FontStyles.Bold);
            titleBig.characterSpacing = 28f;
            var small = UIFactory.Box(tc, "Small", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -60), new Vector2(1500, 100));
            titleSmall = UIFactory.Text(small, "", 30, new Color(0.9f, 0.9f, 0.9f), TextAlignmentOptions.Center, FontStyles.Italic);
            titleGroup.alpha = 0f;
        }

        // ---------------- Gameplay elements ----------------

        public void SetGameplayVisible(bool v)
        {
            if (gameplayCg != null) gameplayCg.alpha = v ? 1f : 0f;
        }

        public void SetPrompt(string text)
        {
            if (prompt == null) return;
            bool has = !string.IsNullOrEmpty(text);
            prompt.text = has ? "<color=#8FC7E0>[E]</color>  " + text.ToUpperInvariant() : "";
            var rt = crosshair.rectTransform;
            rt.sizeDelta = Vector2.Lerp(rt.sizeDelta, has ? new Vector2(16, 16) : new Vector2(6, 6), 0.35f);
            crosshair.sprite = has ? UIFactory.Ring : UIFactory.Circle;
        }

        public void SetObjective(string text)
        {
            if (objectiveRoutine != null) StopCoroutine(objectiveRoutine);
            objectiveRoutine = StartCoroutine(ObjectiveRoutine(text));
        }

        private IEnumerator ObjectiveRoutine(string text)
        {
            for (float t = 0; t < 0.3f && objectiveGroup.alpha > 0; t += Time.unscaledDeltaTime)
            {
                objectiveGroup.alpha = 1f - t / 0.3f;
                yield return null;
            }
            objectiveText.text = text ?? "";
            if (string.IsNullOrEmpty(text)) { objectiveGroup.alpha = 0f; yield break; }
            AudioManager.Instance?.UI(ProceduralAudio.Chime, 0.25f);
            objectiveText.maxVisibleCharacters = 0;
            objectiveGroup.alpha = 1f;
            for (int i = 0; i <= text.Length; i++)
            {
                objectiveText.maxVisibleCharacters = i;
                yield return new WaitForSecondsRealtime(0.018f);
            }
        }

        public void SetInventory(string text) { if (inventoryText != null) inventoryText.text = text; }

        public void Toast(string text, float seconds = 3f)
        {
            if (toastRoutine != null) StopCoroutine(toastRoutine);
            toastRoutine = StartCoroutine(ToastRoutine(text, seconds));
        }

        private IEnumerator ToastRoutine(string text, float seconds)
        {
            toast.text = text;
            for (float t = 0; t < 0.2f; t += Time.unscaledDeltaTime) { toastGroup.alpha = t / 0.2f; yield return null; }
            toastGroup.alpha = 1f;
            yield return new WaitForSecondsRealtime(seconds);
            for (float t = 0; t < 0.6f; t += Time.unscaledDeltaTime) { toastGroup.alpha = 1f - t / 0.6f; yield return null; }
            toastGroup.alpha = 0f;
        }

        public void ShowSaving()
        {
            if (savingRoutine != null) StopCoroutine(savingRoutine);
            savingRoutine = StartCoroutine(SavingRoutine());
        }

        private IEnumerator SavingRoutine()
        {
            for (int i = 0; i < 6; i++)
            {
                savingGroup.alpha = i % 2 == 0 ? 1f : 0.3f;
                yield return new WaitForSecondsRealtime(0.25f);
            }
            savingGroup.alpha = 1f;
            yield return new WaitForSecondsRealtime(1.2f);
            for (float t = 0; t < 0.8f; t += Time.unscaledDeltaTime) { savingGroup.alpha = 1f - t / 0.8f; yield return null; }
            savingGroup.alpha = 0f;
        }

        // ---------------- Fades ----------------

        public float FadeAlpha => fade != null ? fade.color.a : 0f;

        public void SetFade(float a, Color? c = null)
        {
            var col = c ?? new Color(0, 0, 0);
            col.a = a;
            fade.color = col;
        }

        public IEnumerator Fade(float to, float seconds, Color? c = null)
        {
            Color baseCol = c ?? new Color(fade.color.r, fade.color.g, fade.color.b);
            float from = fade.color.a;
            for (float t = 0; t < seconds; t += Time.unscaledDeltaTime)
            {
                baseCol.a = Mathf.Lerp(from, to, t / seconds);
                fade.color = baseCol;
                yield return null;
            }
            baseCol.a = to;
            fade.color = baseCol;
        }

        // ---------------- Glitch overlay ----------------

        public void SetGlitchOverlay(float amount) => glitchLevel = Mathf.Clamp01(amount);

        private void Update()
        {
            if (glitch != null)
            {
                if (glitchLevel > 0.01f)
                {
                    if (Time.frameCount % 2 == 0) RegenerateGlitch(glitchLevel);
                    glitch.color = new Color(1, 1, 1, Mathf.Clamp01(glitchLevel * 0.85f));
                    glitch.uvRect = new UnityEngine.Rect(UnityEngine.Random.value, 0, 1, 1);
                }
                else if (glitch.color.a > 0) glitch.color = new Color(1, 1, 1, 0);
            }

            if (docOpen && Time.unscaledTime - docOpenedAt > 0.3f)
            {
                var kb = Keyboard.current;
                if (kb != null && (kb.eKey.wasPressedThisFrame || kb.escapeKey.wasPressedThisFrame || kb.spaceKey.wasPressedThisFrame))
                    CloseDocument();
            }
        }

        private void RegenerateGlitch(float amount)
        {
            int w = glitchTex.width, h = glitchTex.height;
            var px = new Color32[w * h];
            for (int y = 0; y < h; y++)
            {
                bool band = UnityEngine.Random.value < 0.18f * amount;
                byte r = (byte)UnityEngine.Random.Range(0, 255);
                for (int x = 0; x < w; x++)
                {
                    if (band)
                    {
                        byte v = (byte)UnityEngine.Random.Range(0, 255);
                        bool red = UnityEngine.Random.value < 0.4f;
                        px[y * w + x] = red ? new Color32(200, 10, 20, (byte)(120 + v / 3)) : new Color32(v, v, (byte)Mathf.Min(255, v + 30), (byte)(60 + v / 4));
                    }
                    else px[y * w + x] = UnityEngine.Random.value < 0.015f * amount ? new Color32(r, r, r, 90) : new Color32(0, 0, 0, 0);
                }
            }
            glitchTex.SetPixels32(px);
            glitchTex.Apply(false);
        }

        // ---------------- Documents ----------------

        public bool DocumentOpen => docOpen;

        public void ShowDocument(string title, string body, Action onClosed = null)
        {
            if (docOpen) return;
            docTitle.text = title;
            docBody.text = body;
            docClosed = onClosed;
            docPanel.gameObject.SetActive(true);
            docOpen = true;
            docOpenedAt = Time.unscaledTime;
            InputGate.OpenModal();
            AudioManager.Instance?.UI(ProceduralAudio.Typewriter, 1f);
        }

        public void CloseDocument()
        {
            if (!docOpen) return;
            docOpen = false;
            docPanel.gameObject.SetActive(false);
            InputGate.CloseModal();
            AudioManager.Instance?.UI(ProceduralAudio.UIClick, 0.6f);
            var cb = docClosed; docClosed = null;
            cb?.Invoke();
        }

        // ---------------- Title cards ----------------

        public IEnumerator ShowTitle(string big, string small, float fadeIn, float hold, float fadeOut, Color? bigColor = null)
        {
            titleBig.text = big;
            titleSmall.text = small;
            titleBig.color = bigColor ?? Color.white;
            for (float t = 0; t < fadeIn; t += Time.unscaledDeltaTime) { titleGroup.alpha = t / fadeIn; yield return null; }
            titleGroup.alpha = 1f;
            yield return new WaitForSecondsRealtime(hold);
            if (fadeOut > 0)
            {
                for (float t = 0; t < fadeOut; t += Time.unscaledDeltaTime) { titleGroup.alpha = 1f - t / fadeOut; yield return null; }
                titleGroup.alpha = 0f;
            }
        }

        public void HideTitle() { if (titleGroup != null) titleGroup.alpha = 0f; }

        /// <summary>Scrambles a string for glitchy speaker names.</summary>
        public static string Scramble(string s, float amount)
        {
            const string junk = "#%&@$*!?/\\|01";
            var sb = new StringBuilder(s.Length);
            foreach (char c in s)
                sb.Append(c != ' ' && UnityEngine.Random.value < amount ? junk[UnityEngine.Random.Range(0, junk.Length)] : c);
            return sb.ToString();
        }
    }
}
