using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace HumanTouch
{
    public enum Speaker { Zax, DrF, Player, Guard, PA, Thought, System }

    /// <summary>One line of dialogue with optional timing and a callback for synced effects.</summary>
    public class DialogueLine
    {
        public Speaker speaker;
        public string text;
        public bool glitch;
        public float delayBefore;
        public float autoAdvance = -1f;
        public Action onStart;

        public DialogueLine(Speaker s, string t) { speaker = s; text = t; }
        public DialogueLine Glitchy() { glitch = true; return this; }
        public DialogueLine Wait(float seconds) { delayBefore = seconds; return this; }
        public DialogueLine Auto(float seconds) { autoAdvance = seconds; return this; }
        public DialogueLine Do(Action a) { onStart += a; return this; }
    }

    /// <summary>
    /// Typewriter dialogue with per-speaker voice blips, ZAX glitch effects, non-blocking
    /// thoughts and a simple choice UI. Advance with E, Space or left click.
    /// </summary>
    public class DialogueManager : MonoBehaviour
    {
        public static DialogueManager Instance { get; private set; }

        private class Request
        {
            public List<DialogueLine> lines;
            public Action done;
            public bool blocking;
        }

        private readonly Queue<Request> queue = new Queue<Request>();
        private bool running;
        private bool blocking;

        private RectTransform panel;
        private CanvasGroup panelGroup;
        private TextMeshProUGUI nameText, bodyText, continueText;
        private Image accent;
        private RectTransform thoughtRt;
        private CanvasGroup thoughtGroup;
        private TextMeshProUGUI thoughtText;

        private RectTransform choicePanel;
        private TextMeshProUGUI choiceTitle;
        private readonly List<Button> choiceButtons = new List<Button>();
        private Action<int> choiceCallback;
        private bool choiceOpen;
        private float choiceOpenedAt;

        public bool IsBlocking => (running && blocking) || choiceOpen;
        public bool IsRunning => running || queue.Count > 0;
        public bool ChoiceOpen => choiceOpen;

        public static DialogueManager Ensure(Transform parent)
        {
            if (Instance != null) return Instance;
            var go = new GameObject("HT_Dialogue");
            go.transform.SetParent(parent, false);
            return go.AddComponent<DialogueManager>();
        }

        private void Awake()
        {
            Instance = this;
            var canvas = UIFactory.CreateCanvas("DialogueCanvas", 20, transform);
            var root = (RectTransform)canvas.transform;

            panel = UIFactory.Box(root, "Panel", new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 70), new Vector2(1320, 210));
            panelGroup = panel.gameObject.AddComponent<CanvasGroup>();
            UIFactory.Image(panel, new Color(0.04f, 0.05f, 0.06f, 0.82f));
            var acc = UIFactory.Rect(panel, "Accent", new Vector2(0, 0), new Vector2(0, 1), Vector2.zero, new Vector2(5, 0));
            accent = UIFactory.Image(acc, Palette.PaleBlue);
            var nm = UIFactory.Rect(panel, "Name", new Vector2(0, 1), new Vector2(1, 1), new Vector2(40, -58), new Vector2(-40, -16));
            nameText = UIFactory.Text(nm, "", 22, Palette.PaleBlue, TextAlignmentOptions.TopLeft, FontStyles.Bold);
            nameText.characterSpacing = 12f;
            var bd = UIFactory.Rect(panel, "Body", new Vector2(0, 0), new Vector2(1, 1), new Vector2(40, 30), new Vector2(-40, -62));
            bodyText = UIFactory.Text(bd, "", 30, new Color(0.93f, 0.93f, 0.92f), TextAlignmentOptions.TopLeft);
            var ct = UIFactory.Rect(panel, "Continue", new Vector2(1, 0), new Vector2(1, 0), new Vector2(-300, 12), new Vector2(-24, 44));
            continueText = UIFactory.Text(ct, "[E]  CONTINUE", 15, new Color(0.7f, 0.75f, 0.8f, 0.8f), TextAlignmentOptions.BottomRight);
            continueText.characterSpacing = 8f;
            panelGroup.alpha = 0f;

            thoughtRt = UIFactory.Box(root, "Thought", new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 120), new Vector2(1400, 110));
            thoughtGroup = thoughtRt.gameObject.AddComponent<CanvasGroup>();
            thoughtText = UIFactory.Text(thoughtRt, "", 28, new Color(0.85f, 0.86f, 0.88f, 0.95f), TextAlignmentOptions.Center, FontStyles.Italic);
            thoughtGroup.alpha = 0f;

            BuildChoice(root);
        }

        private void OnDestroy() { if (Instance == this) Instance = null; }

        private void BuildChoice(RectTransform root)
        {
            choicePanel = UIFactory.Box(root, "Choice", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -120), new Vector2(900, 360));
            UIFactory.Image(choicePanel, new Color(0.04f, 0.05f, 0.06f, 0.9f), null, true);
            var t = UIFactory.Rect(choicePanel, "Title", new Vector2(0, 1), new Vector2(1, 1), new Vector2(40, -80), new Vector2(-40, -24));
            choiceTitle = UIFactory.Text(t, "", 24, new Color(0.85f, 0.85f, 0.85f), TextAlignmentOptions.Left);
            choiceTitle.characterSpacing = 4f;
            for (int i = 0; i < 3; i++)
            {
                int idx = i;
                var b = UIFactory.Button(choicePanel, "Option" + i, "", new Vector2(820, 64), () => Choose(idx),
                    new Color(0.12f, 0.13f, 0.14f), new Color(0.92f, 0.92f, 0.92f), new Color(0.55f, 0.75f, 0.85f), 26);
                var rt = (RectTransform)b.transform;
                rt.anchoredPosition = new Vector2(0, 40 - i * 80);
                choiceButtons.Add(b);
            }
            choicePanel.gameObject.SetActive(false);
        }

        // ---------------- Public API ----------------

        public void Play(IEnumerable<DialogueLine> lines, Action onComplete = null, bool isBlocking = true)
        {
            var list = new List<DialogueLine>(lines);
            if (list.Count == 0) { onComplete?.Invoke(); return; }
            queue.Enqueue(new Request { lines = list, done = onComplete, blocking = isBlocking });
            if (!running) StartCoroutine(Run());
        }

        /// <summary>Non-blocking internal thought subtitles.</summary>
        public void Thought(params string[] lines)
        {
            var l = new List<DialogueLine>();
            foreach (var s in lines) l.Add(new DialogueLine(Speaker.Thought, s));
            Play(l, null, false);
        }

        public void ShowChoice(string title, string[] options, Action<int> callback)
        {
            choiceTitle.text = title;
            for (int i = 0; i < choiceButtons.Count; i++)
            {
                bool on = i < options.Length;
                choiceButtons[i].gameObject.SetActive(on);
                if (on) UIFactory.Label(choiceButtons[i]).text = "<color=#8FC7E0>" + (i + 1) + "</color>    " + options[i];
            }
            choiceCallback = callback;
            choicePanel.gameObject.SetActive(true);
            choiceOpen = true;
            choiceOpenedAt = Time.unscaledTime;
            InputGate.OpenModal();
        }

        private void Choose(int index)
        {
            if (!choiceOpen || Time.unscaledTime - choiceOpenedAt < 0.35f) return;
            if (index < 0 || index >= choiceButtons.Count || !choiceButtons[index].gameObject.activeSelf) return;
            choiceOpen = false;
            choicePanel.gameObject.SetActive(false);
            InputGate.CloseModal();
            var cb = choiceCallback; choiceCallback = null;
            cb?.Invoke(index);
        }

        public void StopAll()
        {
            StopAllCoroutines();
            queue.Clear();
            running = false;
            blocking = false;
            if (panelGroup != null) panelGroup.alpha = 0f;
            if (thoughtGroup != null) thoughtGroup.alpha = 0f;
            if (choiceOpen) { choiceOpen = false; choicePanel.gameObject.SetActive(false); InputGate.CloseModal(); }
        }

        // ---------------- Runner ----------------

        private static void Style(Speaker s, out string name, out Color color, out string voice)
        {
            switch (s)
            {
                case Speaker.Zax: name = "ZAX"; color = Palette.PaleBlue; voice = "zax"; break;
                case Speaker.DrF: name = "DR. FERDINAND"; color = Palette.Amber; voice = "drf"; break;
                case Speaker.Player: name = "YOU"; color = new Color(0.85f, 0.85f, 0.85f); voice = "player"; break;
                case Speaker.Guard: name = "SECURITY GUARD"; color = new Color(0.62f, 0.75f, 0.62f); voice = "guard"; break;
                case Speaker.PA: name = "P.A. SYSTEM"; color = new Color(0.85f, 0.3f, 0.28f); voice = "pa"; break;
                case Speaker.System: name = "BLACKWALL OS"; color = new Color(0.6f, 0.62f, 0.65f); voice = "zax"; break;
                default: name = ""; color = Color.white; voice = "player"; break;
            }
        }

        private bool AdvancePressed()
        {
            var kb = Keyboard.current;
            var m = Mouse.current;
            if (GameManager.Instance != null && GameManager.Instance.Mode == GameMode.Paused) return false;
            return (kb != null && (kb.eKey.wasPressedThisFrame || kb.spaceKey.wasPressedThisFrame || kb.enterKey.wasPressedThisFrame))
                   || (m != null && m.leftButton.wasPressedThisFrame && !choiceOpen);
        }

        private IEnumerator Run()
        {
            running = true;
            while (queue.Count > 0)
            {
                var req = queue.Dequeue();
                blocking = req.blocking;
                foreach (var line in req.lines)
                {
                    if (line.delayBefore > 0) yield return new WaitForSeconds(line.delayBefore);
                    try { line.onStart?.Invoke(); }
                    catch (Exception e) { Debug.LogException(e); }
                    if (string.IsNullOrEmpty(line.text)) continue;

                    if (line.speaker == Speaker.Thought || !req.blocking)
                        yield return ThoughtLine(line);
                    else
                        yield return SpokenLine(line);
                }
                if (panelGroup.alpha > 0) yield return FadePanel(0f, 0.2f);
                blocking = false;
                try { req.done?.Invoke(); }
                catch (Exception e) { Debug.LogException(e); }
            }
            running = false;
            blocking = false;
        }

        private IEnumerator FadePanel(float to, float seconds)
        {
            float from = panelGroup.alpha;
            for (float t = 0; t < seconds; t += Time.unscaledDeltaTime)
            {
                panelGroup.alpha = Mathf.Lerp(from, to, t / seconds);
                yield return null;
            }
            panelGroup.alpha = to;
        }

        private IEnumerator SpokenLine(DialogueLine line)
        {
            Style(line.speaker, out var name, out var color, out var voice);
            nameText.text = name;
            nameText.color = color;
            accent.color = color;
            bodyText.text = line.text;
            bodyText.maxVisibleCharacters = 0;
            continueText.alpha = 0f;
            if (panelGroup.alpha < 1f) yield return FadePanel(1f, 0.15f);

            var basePos = panel.anchoredPosition;
            if (line.glitch || line.speaker == Speaker.Zax)
            {
                if (line.glitch)
                {
                    AudioManager.Instance?.Play2D(ProceduralAudio.Glitch, 0.4f, 1f, SoundCategory.Voice);
                    PostFX.Instance?.Glitch(0.35f);
                }
            }

            var clip = ProceduralAudio.Blip(voice);
            float started = Time.unscaledTime;
            int total = line.text.Length;
            float cps = line.speaker == Speaker.DrF ? 38f : (line.speaker == Speaker.Zax ? 46f : 42f);
            float acc = 0f;
            int shown = 0;
            while (shown < total)
            {
                if (GameManager.Instance != null && GameManager.Instance.Mode == GameMode.Paused) { yield return null; continue; }
                acc += Time.unscaledDeltaTime * cps;
                while (acc >= 1f && shown < total)
                {
                    acc -= 1f;
                    char c = line.text[shown];
                    shown++;
                    if (c == '<') { int close = line.text.IndexOf('>', shown); if (close > 0) shown = close + 1; }
                    if (shown % 2 == 0 && char.IsLetterOrDigit(c))
                        AudioManager.Instance?.Play2D(clip, 0.22f, UnityEngine.Random.Range(0.9f, 1.1f), SoundCategory.Voice);
                    if (c == '.' || c == ',' || c == '?' || c == '!') acc -= 3f;
                }
                bodyText.maxVisibleCharacters = shown;

                if (line.glitch || line.speaker == Speaker.Zax)
                {
                    float g = line.glitch ? 0.25f : 0.04f;
                    nameText.text = HUD.Scramble(name, g);
                    panel.anchoredPosition = basePos + (UnityEngine.Random.value < g ? UnityEngine.Random.insideUnitCircle * 6f : Vector2.zero);
                }

                if (Time.unscaledTime - started > 0.25f && AdvancePressed())
                {
                    shown = total;
                    bodyText.maxVisibleCharacters = total;
                    yield return null;
                    break;
                }
                yield return null;
            }
            bodyText.maxVisibleCharacters = total;
            nameText.text = name;
            panel.anchoredPosition = basePos;

            if (line.autoAdvance >= 0f)
            {
                yield return new WaitForSecondsRealtime(line.autoAdvance);
                yield break;
            }

            float readyAt = Time.unscaledTime + 0.3f;
            while (true)
            {
                if (Time.unscaledTime >= readyAt)
                {
                    continueText.alpha = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 4f);
                    if (AdvancePressed()) break;
                }
                yield return null;
            }
            continueText.alpha = 0f;
            AudioManager.Instance?.UI(ProceduralAudio.UIClick, 0.25f);
            yield return null;
        }

        private IEnumerator ThoughtLine(DialogueLine line)
        {
            bool isThought = line.speaker == Speaker.Thought;
            if (isThought) thoughtText.text = line.text;
            else
            {
                Style(line.speaker, out var name, out var color, out _);
                thoughtText.text = "<color=#" + ColorUtility.ToHtmlStringRGB(color) + ">" + name + ":</color>  " + line.text;
            }
            thoughtText.fontStyle = isThought ? FontStyles.Italic : FontStyles.Normal;
            for (float t = 0; t < 0.3f; t += Time.unscaledDeltaTime) { thoughtGroup.alpha = t / 0.3f; yield return null; }
            thoughtGroup.alpha = 1f;
            float hold = line.autoAdvance >= 0 ? line.autoAdvance : Mathf.Clamp(1.4f + line.text.Length * 0.05f, 2.2f, 6.5f);
            yield return new WaitForSeconds(hold);
            for (float t = 0; t < 0.5f; t += Time.unscaledDeltaTime) { thoughtGroup.alpha = 1f - t / 0.5f; yield return null; }
            thoughtGroup.alpha = 0f;
        }

        private void Update()
        {
            if (!choiceOpen) return;
            var kb = Keyboard.current;
            if (kb == null) return;
            if (kb.digit1Key.wasPressedThisFrame || kb.numpad1Key.wasPressedThisFrame) Choose(0);
            else if (kb.digit2Key.wasPressedThisFrame || kb.numpad2Key.wasPressedThisFrame) Choose(1);
            else if (kb.digit3Key.wasPressedThisFrame || kb.numpad3Key.wasPressedThisFrame) Choose(2);
        }
    }
}
