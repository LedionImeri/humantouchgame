using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace HumanTouch
{
    /// <summary>
    /// The HX-4 intrusion tool: a Simon-says sequence puzzle with four symbols.
    /// Three rounds (3, 4 and 5 symbols). A mistake replays the current round.
    /// Click the pads or press 1-4.
    /// </summary>
    public class HackDevice : MonoBehaviour
    {
        public static HackDevice Instance { get; private set; }

        private static readonly int[] RoundLengths = { 3, 4, 5 };
        private static readonly Color[] PadColors =
        {
            new Color(0.55f, 0.78f, 0.88f), // triangle - pale blue
            new Color(0.48f, 0.75f, 0.55f), // circle - muted green
            new Color(0.92f, 0.66f, 0.30f), // square - amber
            new Color(0.82f, 0.30f, 0.30f), // diamond - muted red
        };

        private RectTransform panel, device;
        private readonly List<Image> pads = new List<Image>();
        private readonly List<Image> padIcons = new List<Image>();
        private readonly List<Image> progress = new List<Image>();
        private TextMeshProUGUI screenText, subText;
        private Image screen;

        private bool open, acceptingInput, showing, done;
        private int round;
        private List<int> sequence = new List<int>();
        private int inputIndex;
        private float openedAt;
        private Action onSuccess;

        public bool IsOpen => open;

        public static HackDevice Ensure()
        {
            if (Instance != null) return Instance;
            var go = new GameObject("HT_HackDevice");
            if (HUD.Instance != null) go.transform.SetParent(HUD.Instance.transform.parent, false);
            return go.AddComponent<HackDevice>();
        }

        private void Awake()
        {
            Instance = this;
            Build();
            panel.gameObject.SetActive(false);
        }

        private void OnDestroy() { if (Instance == this) Instance = null; }

        private void Build()
        {
            var canvas = UIFactory.CreateCanvas("HackCanvas", 26, transform);
            var root = (RectTransform)canvas.transform;
            panel = UIFactory.Stretch(root, "Panel");
            UIFactory.Image(panel, new Color(0, 0, 0, 0.55f), null, true);

            // device body
            device = UIFactory.Box(panel, "Device", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -20), new Vector2(760, 900));
            UIFactory.Image(device, new Color(0.12f, 0.13f, 0.14f));
            var trim = UIFactory.Rect(device, "Trim", Vector2.zero, Vector2.one, new Vector2(10, 10), new Vector2(-10, -10));
            UIFactory.Image(trim, new Color(0.18f, 0.19f, 0.2f));
            var stripe = UIFactory.Rect(device, "Stripe", new Vector2(0, 1), new Vector2(1, 1), new Vector2(10, -64), new Vector2(-10, -54));
            UIFactory.Image(stripe, new Color(0.7f, 0.12f, 0.1f));
            var label = UIFactory.Rect(device, "Label", new Vector2(0, 1), new Vector2(1, 1), new Vector2(40, -50), new Vector2(-40, -16));
            UIFactory.Text(label, "BLACKWALL HX-4  //  INTRUSION TOOL", 20, new Color(0.75f, 0.77f, 0.8f), TextAlignmentOptions.MidlineLeft, FontStyles.Bold).characterSpacing = 8f;

            var scr = UIFactory.Rect(device, "Screen", new Vector2(0, 1), new Vector2(1, 1), new Vector2(50, -300), new Vector2(-50, -90));
            screen = UIFactory.Image(scr, new Color(0.05f, 0.12f, 0.14f));
            var stt = UIFactory.Rect(scr, "Text", Vector2.zero, Vector2.one, new Vector2(24, 60), new Vector2(-24, -20));
            screenText = UIFactory.Text(stt, "", 44, Palette.PaleBlue, TextAlignmentOptions.Center, FontStyles.Bold);
            screenText.characterSpacing = 14f;
            var sbt = UIFactory.Rect(scr, "Sub", new Vector2(0, 0), new Vector2(1, 0), new Vector2(24, 14), new Vector2(-24, 60));
            subText = UIFactory.Text(sbt, "", 18, new Color(0.5f, 0.7f, 0.75f), TextAlignmentOptions.Center);
            subText.characterSpacing = 6f;

            for (int i = 0; i < 3; i++)
            {
                var p = UIFactory.Box(scr, "Progress" + i, new Vector2(0, 1), new Vector2(0, 1), new Vector2(30 + i * 30, -24), new Vector2(18, 18));
                progress.Add(UIFactory.Image(p, new Color(0.2f, 0.3f, 0.32f), UIFactory.Circle));
            }

            Sprite[] icons = { UIFactory.Triangle, UIFactory.Circle, UIFactory.White, UIFactory.Diamond };
            for (int i = 0; i < 4; i++)
            {
                int idx = i;
                float x = (i % 2 == 0) ? -150 : 150;
                float y = (i < 2) ? -420 : -680;
                var pad = UIFactory.Box(device, "Pad" + i, new Vector2(0.5f, 1), new Vector2(0.5f, 0.5f), new Vector2(x, y), new Vector2(260, 220));
                var img = UIFactory.Image(pad, PadColors[i] * 0.35f, null, true);
                var b = pad.gameObject.AddComponent<Button>();
                b.targetGraphic = img;
                var cb = b.colors; cb.highlightedColor = new Color(1.15f, 1.15f, 1.15f); cb.pressedColor = new Color(1.3f, 1.3f, 1.3f); b.colors = cb;
                var nav = b.navigation; nav.mode = Navigation.Mode.None; b.navigation = nav;
                b.onClick.AddListener(() => Press(idx));
                pads.Add(img);
                var icon = UIFactory.Box(pad, "Icon", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 8), new Vector2(i == 2 ? 80 : 100, i == 2 ? 80 : 100));
                padIcons.Add(UIFactory.Image(icon, new Color(0.1f, 0.1f, 0.1f, 0.8f), icons[i]));
                var key = UIFactory.Box(pad, "Key", new Vector2(1, 0), new Vector2(1, 0), new Vector2(-12, 8), new Vector2(40, 30));
                UIFactory.Text(key, (i + 1).ToString(), 18, new Color(0, 0, 0, 0.6f), TextAlignmentOptions.BottomRight);
            }

            var close = UIFactory.Rect(device, "Close", new Vector2(0, 0), new Vector2(1, 0), new Vector2(40, 18), new Vector2(-40, 60));
            UIFactory.Text(close, "[1-4] / CLICK  INPUT        [ESC]  ABORT", 16, new Color(0.55f, 0.57f, 0.6f), TextAlignmentOptions.Center).characterSpacing = 6f;
        }

        public void Open(Action success)
        {
            if (open) return;
            onSuccess = success;
            open = true;
            done = false;
            openedAt = Time.unscaledTime;
            panel.gameObject.SetActive(true);
            InputGate.OpenModal();
            round = 0;
            for (int i = 0; i < progress.Count; i++) progress[i].color = new Color(0.2f, 0.3f, 0.32f);
            StopAllCoroutines();
            StartCoroutine(Boot());
        }

        public void Close()
        {
            if (!open) return;
            open = false;
            StopAllCoroutines();
            for (int i = 0; i < pads.Count; i++) SetPad(i, false);
            panel.gameObject.SetActive(false);
            InputGate.CloseModal();
        }

        private IEnumerator Boot()
        {
            acceptingInput = false;
            screenText.text = "HANDSHAKE";
            subText.text = "ESTABLISHING LINK WITH LOCK CONTROLLER";
            AudioManager.Instance?.UI(ProceduralAudio.PowerUp, 0.4f);
            for (int i = 0; i < 4; i++)
            {
                screenText.text = "HANDSHAKE" + new string('.', i);
                yield return new WaitForSecondsRealtime(0.25f);
            }
            yield return NewRound();
        }

        private IEnumerator NewRound()
        {
            sequence = new List<int>();
            int len = RoundLengths[round];
            int last = -1;
            for (int i = 0; i < len; i++)
            {
                int s;
                do s = UnityEngine.Random.Range(0, 4); while (s == last && UnityEngine.Random.value < 0.7f);
                sequence.Add(s);
                last = s;
            }
            yield return ShowSequence();
        }

        private IEnumerator ShowSequence()
        {
            acceptingInput = false;
            showing = true;
            screenText.text = "OBSERVE";
            screenText.color = Palette.PaleBlue;
            subText.text = "LAYER " + (round + 1) + " OF " + RoundLengths.Length + "  //  " + sequence.Count + " SYMBOLS";
            yield return new WaitForSecondsRealtime(0.7f);
            float on = Mathf.Lerp(0.55f, 0.4f, round / 2f);
            foreach (int s in sequence)
            {
                SetPad(s, true);
                AudioManager.Instance?.UI(ProceduralAudio.SimonTone(s), 0.7f);
                yield return new WaitForSecondsRealtime(on);
                SetPad(s, false);
                yield return new WaitForSecondsRealtime(0.18f);
            }
            showing = false;
            inputIndex = 0;
            screenText.text = "REPEAT";
            subText.text = "INPUT 0 / " + sequence.Count;
            acceptingInput = true;
        }

        private void SetPad(int i, bool lit)
        {
            if (i < 0 || i >= pads.Count) return;
            pads[i].color = lit ? PadColors[i] * 1.1f : PadColors[i] * 0.35f;
            padIcons[i].color = lit ? new Color(1, 1, 1, 0.95f) : new Color(0.1f, 0.1f, 0.1f, 0.8f);
            pads[i].rectTransform.localScale = lit ? Vector3.one * 1.04f : Vector3.one;
        }

        private void Press(int i)
        {
            if (!open || done || showing || !acceptingInput) return;
            StartCoroutine(Blink(i));
            AudioManager.Instance?.UI(ProceduralAudio.SimonTone(i), 0.7f);
            if (sequence[inputIndex] == i)
            {
                inputIndex++;
                subText.text = "INPUT " + inputIndex + " / " + sequence.Count;
                if (inputIndex >= sequence.Count)
                {
                    acceptingInput = false;
                    StartCoroutine(RoundComplete());
                }
            }
            else
            {
                acceptingInput = false;
                StartCoroutine(Mistake());
            }
        }

        private IEnumerator Blink(int i)
        {
            SetPad(i, true);
            yield return new WaitForSecondsRealtime(0.18f);
            if (!showing) SetPad(i, false);
        }

        private IEnumerator Mistake()
        {
            AudioManager.Instance?.UI(ProceduralAudio.ErrorBuzz, 0.7f);
            screenText.text = "REJECTED";
            screenText.color = new Color(0.95f, 0.35f, 0.3f);
            subText.text = "SEQUENCE MISMATCH  //  RETRYING LAYER";
            screen.color = new Color(0.2f, 0.05f, 0.05f);
            yield return new WaitForSecondsRealtime(1.1f);
            screen.color = new Color(0.05f, 0.12f, 0.14f);
            yield return ShowSequence();
        }

        private IEnumerator RoundComplete()
        {
            progress[round].color = Palette.PaleBlue;
            AudioManager.Instance?.UI(ProceduralAudio.Chime, 0.5f);
            screenText.text = "LAYER CLEARED";
            yield return new WaitForSecondsRealtime(0.8f);
            round++;
            if (round < RoundLengths.Length)
            {
                yield return NewRound();
                yield break;
            }

            done = true;
            screenText.text = "ACCESS GRANTED";
            screenText.color = new Color(0.55f, 0.95f, 0.65f);
            subText.text = "LOCK CONTROLLER OVERRIDDEN";
            AudioManager.Instance?.UI(ProceduralAudio.Success, 0.8f);
            for (int k = 0; k < 6; k++)
            {
                for (int i = 0; i < 4; i++) SetPad(i, k % 2 == 0);
                yield return new WaitForSecondsRealtime(0.15f);
            }
            for (int i = 0; i < 4; i++) SetPad(i, false);
            yield return new WaitForSecondsRealtime(0.8f);
            var cb = onSuccess; onSuccess = null;
            Close();
            cb?.Invoke();
        }

        private void Update()
        {
            if (!open) return;
            var kb = Keyboard.current;
            if (kb == null) return;
            if (kb.escapeKey.wasPressedThisFrame && Time.unscaledTime - openedAt > 0.2f && !done) { Close(); return; }
            if (kb.digit1Key.wasPressedThisFrame || kb.numpad1Key.wasPressedThisFrame) Press(0);
            if (kb.digit2Key.wasPressedThisFrame || kb.numpad2Key.wasPressedThisFrame) Press(1);
            if (kb.digit3Key.wasPressedThisFrame || kb.numpad3Key.wasPressedThisFrame) Press(2);
            if (kb.digit4Key.wasPressedThisFrame || kb.numpad4Key.wasPressedThisFrame) Press(3);
        }
    }
}
