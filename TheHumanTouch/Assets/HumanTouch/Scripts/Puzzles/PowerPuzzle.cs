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
    /// Power routing puzzle. The generator can carry 5 MW. Every circuit draws power; switching a
    /// circuit on past capacity trips the breaker (spark + reset). Powering Storage B (2 MW) needs the
    /// lighting and fans shut off; powering the Security Door (3 MW) needs Medical Bay life support cut.
    /// Whichever door gets power first commits the route.
    /// </summary>
    public class PowerPuzzle : MonoBehaviour
    {
        public const int Medbay = 0, Lighting = 1, Fans = 2, Lockdown = 3, Storage = 4, Security = 5;
        public const int Capacity = 5;

        public static PowerPuzzle Instance { get; private set; }

        private class Circuit
        {
            public string name, sub;
            public int load;
            public bool on, locked;
            public Image lamp, line, toggleBg;
            public TextMeshProUGUI toggleText, nameText;
            public Button button;
        }

        private readonly List<Circuit> circuits = new List<Circuit>();
        private RectTransform panel;
        private readonly List<Image> capCells = new List<Image>();
        private TextMeshProUGUI status, loadText;
        private Image flash;
        private bool open;
        private bool committed;
        private float openedAt;

        /// <summary>(circuit index, on) - lets the world react live.</summary>
        public event Action<int, bool> CircuitChanged;
        /// <summary>true = Storage B powered (ZAX route), false = Security door powered (Dr. F route).</summary>
        public event Action<bool> Committed;

        public bool IsOpen => open;
        public bool IsCommitted => committed;
        public bool IsOn(int i) => i >= 0 && i < circuits.Count && circuits[i].on;

        public static PowerPuzzle Ensure()
        {
            if (Instance != null) return Instance;
            var go = new GameObject("HT_PowerPuzzle");
            if (HUD.Instance != null) go.transform.SetParent(HUD.Instance.transform.parent, false);
            return go.AddComponent<PowerPuzzle>();
        }

        private void Awake()
        {
            Instance = this;
            circuits.Add(new Circuit { name = "MEDICAL BAY", sub = "LIFE SUPPORT - DO NOT ISOLATE", load = 2, on = true });
            circuits.Add(new Circuit { name = "FACILITY LIGHTING", sub = "SUBLEVEL 4 GENERAL LIGHTING", load = 1, on = true });
            circuits.Add(new Circuit { name = "VENTILATION FANS", sub = "AIR HANDLING UNITS 1-3", load = 1, on = true });
            circuits.Add(new Circuit { name = "LOCKDOWN CONTROLLER", sub = "LOCKED BY SECURITY SYSTEM", load = 1, on = true, locked = true });
            circuits.Add(new Circuit { name = "STORAGE B", sub = "DOOR LATCH - OBSERVATION WING", load = 2, on = false });
            circuits.Add(new Circuit { name = "SECURITY DOOR", sub = "WING ACCESS - MEDICAL BAY NORTH", load = 3, on = false });
            Build();
            panel.gameObject.SetActive(false);
        }

        private void OnDestroy() { if (Instance == this) Instance = null; }

        private int Load()
        {
            int l = 0;
            foreach (var c in circuits) if (c.on) l += c.load;
            return l;
        }

        private void Build()
        {
            var canvas = UIFactory.CreateCanvas("PowerCanvas", 25, transform);
            var root = (RectTransform)canvas.transform;
            panel = UIFactory.Stretch(root, "Panel");
            UIFactory.Image(panel, new Color(0, 0, 0, 0.7f), null, true);

            var board = UIFactory.Box(panel, "Board", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1560, 900));
            UIFactory.Image(board, new Color(0.13f, 0.14f, 0.15f));
            var inset = UIFactory.Rect(board, "Inset", Vector2.zero, Vector2.one, new Vector2(16, 16), new Vector2(-16, -16));
            UIFactory.Image(inset, new Color(0.07f, 0.085f, 0.1f));

            var head = UIFactory.Rect(inset, "Header", new Vector2(0, 1), new Vector2(1, 1), new Vector2(40, -70), new Vector2(-40, -20));
            UIFactory.Text(head, "BLACKWALL POWER ROUTING  //  SUBSTATION 4-B", 26, Palette.PaleBlue, TextAlignmentOptions.MidlineLeft, FontStyles.Bold).characterSpacing = 10f;
            var hint = UIFactory.Rect(inset, "Hint", new Vector2(0, 1), new Vector2(1, 1), new Vector2(40, -110), new Vector2(-40, -70));
            UIFactory.Text(hint, "Total load must not exceed generator output. Overloaded circuits trip their breaker.", 20, new Color(0.65f, 0.68f, 0.7f), TextAlignmentOptions.MidlineLeft);

            // generator block
            var gen = UIFactory.Box(inset, "Generator", new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(50, -10), new Vector2(330, 520));
            UIFactory.Image(gen, new Color(0.11f, 0.12f, 0.13f));
            var gt = UIFactory.Rect(gen, "Title", new Vector2(0, 1), new Vector2(1, 1), new Vector2(24, -90), new Vector2(-24, -20));
            UIFactory.Text(gt, "MAIN\nGENERATOR", 30, new Color(0.9f, 0.9f, 0.88f), TextAlignmentOptions.TopLeft, FontStyles.Bold).characterSpacing = 6f;
            var go = UIFactory.Rect(gen, "Output", new Vector2(0, 1), new Vector2(1, 1), new Vector2(24, -130), new Vector2(-24, -96));
            UIFactory.Text(go, "OUTPUT  " + Capacity + " MW", 20, new Color(0.6f, 0.63f, 0.66f), TextAlignmentOptions.TopLeft).characterSpacing = 6f;
            for (int i = 0; i < Capacity; i++)
            {
                var cell = UIFactory.Box(gen, "Cell" + i, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 60 + i * 62), new Vector2(240, 50));
                capCells.Add(UIFactory.Image(cell, new Color(0.2f, 0.22f, 0.24f)));
            }
            var lt = UIFactory.Rect(gen, "Load", new Vector2(0, 0), new Vector2(1, 0), new Vector2(24, 8), new Vector2(-24, 52));
            loadText = UIFactory.Text(lt, "", 20, Color.white, TextAlignmentOptions.Center);
            loadText.characterSpacing = 6f;

            // main bus
            var bus = UIFactory.Box(inset, "Bus", new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(400, -10), new Vector2(8, 600));
            UIFactory.Image(bus, new Color(0.35f, 0.62f, 0.75f));
            var feed = UIFactory.Box(inset, "Feed", new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(380, -10), new Vector2(28, 8));
            UIFactory.Image(feed, new Color(0.35f, 0.62f, 0.75f));

            for (int i = 0; i < circuits.Count; i++)
            {
                var c = circuits[i];
                int idx = i;
                float y = 260 - i * 104;
                var row = UIFactory.Box(inset, "Circuit" + i, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(404, y), new Vector2(1060, 88));
                var line = UIFactory.Box(row, "Line", new Vector2(0, 0.5f), new Vector2(0, 0.5f), Vector2.zero, new Vector2(120, 6));
                line.pivot = new Vector2(0, 0.5f);
                c.line = UIFactory.Image(line, new Color(0.2f, 0.22f, 0.24f));
                var card = UIFactory.Rect(row, "Card", Vector2.zero, Vector2.one, new Vector2(120, 0), Vector2.zero);
                UIFactory.Image(card, i == Medbay ? new Color(0.16f, 0.12f, 0.12f) : new Color(0.11f, 0.12f, 0.13f));
                var lamp = UIFactory.Box(card, "Lamp", new Vector2(0, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(38, 0), new Vector2(26, 26));
                c.lamp = UIFactory.Image(lamp, Color.grey, UIFactory.Circle);
                var nm = UIFactory.Rect(card, "Name", new Vector2(0, 0.5f), new Vector2(0.62f, 1), new Vector2(72, 0), new Vector2(0, -8));
                c.nameText = UIFactory.Text(nm, c.name, 26, new Color(0.9f, 0.9f, 0.9f), TextAlignmentOptions.BottomLeft, FontStyles.Bold);
                c.nameText.characterSpacing = 5f;
                var sb = UIFactory.Rect(card, "Sub", new Vector2(0, 0), new Vector2(0.62f, 0.5f), new Vector2(72, 8), Vector2.zero);
                UIFactory.Text(sb, c.sub, 16, i == Medbay ? new Color(0.9f, 0.35f, 0.3f) : new Color(0.55f, 0.58f, 0.6f), TextAlignmentOptions.TopLeft).characterSpacing = 4f;
                var ld = UIFactory.Rect(card, "LoadVal", new Vector2(0.62f, 0), new Vector2(0.76f, 1), Vector2.zero, Vector2.zero);
                UIFactory.Text(ld, c.load + " MW", 24, new Color(0.75f, 0.78f, 0.8f), TextAlignmentOptions.Center);

                var b = UIFactory.Button(card, "Toggle", "", new Vector2(190, 62), () => Toggle(idx),
                    new Color(0.2f, 0.21f, 0.22f), Color.white, new Color(0.8f, 0.9f, 1f), 24);
                var brt = (RectTransform)b.transform;
                brt.anchorMin = brt.anchorMax = new Vector2(1, 0.5f);
                brt.pivot = new Vector2(1, 0.5f);
                brt.anchoredPosition = new Vector2(-16, 0);
                c.button = b;
                c.toggleBg = b.GetComponent<Image>();
                c.toggleText = UIFactory.Label(b);
                c.toggleText.alignment = TextAlignmentOptions.Center;
                c.toggleText.characterSpacing = 10f;
            }

            var st = UIFactory.Rect(inset, "Status", new Vector2(0, 0), new Vector2(1, 0), new Vector2(40, 24), new Vector2(-300, 80));
            status = UIFactory.Text(st, "", 22, Palette.Amber, TextAlignmentOptions.MidlineLeft);
            status.characterSpacing = 4f;

            var close = UIFactory.Button(inset, "Close", "STEP AWAY  [ESC]", new Vector2(260, 56), Close,
                new Color(1, 1, 1, 0.06f), new Color(0.85f, 0.85f, 0.85f), Palette.PaleBlue, 20);
            var crt = (RectTransform)close.transform;
            crt.anchorMin = crt.anchorMax = new Vector2(1, 0);
            crt.pivot = new Vector2(1, 0);
            crt.anchoredPosition = new Vector2(-30, 24);

            var fl = UIFactory.Stretch(board, "Flash");
            flash = UIFactory.Image(fl, new Color(1, 0.2f, 0.1f, 0));
            Refresh();
        }

        private void Refresh()
        {
            int load = Load();
            for (int i = 0; i < capCells.Count; i++)
                capCells[i].color = i < load ? (load >= Capacity ? new Color(0.85f, 0.55f, 0.25f) : new Color(0.38f, 0.7f, 0.82f)) : new Color(0.2f, 0.22f, 0.24f);
            loadText.text = "LOAD  " + load + " / " + Capacity + " MW";

            for (int i = 0; i < circuits.Count; i++)
            {
                var c = circuits[i];
                Color onCol = i == Medbay ? new Color(0.45f, 0.85f, 0.55f) : new Color(0.42f, 0.75f, 0.88f);
                c.lamp.color = c.on ? onCol : (i == Medbay ? new Color(0.9f, 0.15f, 0.12f) : new Color(0.25f, 0.27f, 0.28f));
                c.line.color = c.on ? new Color(0.35f, 0.62f, 0.75f) : new Color(0.2f, 0.22f, 0.24f);
                c.toggleText.text = c.locked ? "LOCKED" : (c.on ? "ON" : "OFF");
                c.toggleBg.color = c.locked ? new Color(0.3f, 0.12f, 0.1f) : (c.on ? new Color(0.22f, 0.42f, 0.5f) : new Color(0.2f, 0.21f, 0.22f));
                c.button.interactable = !committed;
            }
        }

        private void Toggle(int i)
        {
            if (committed || i < 0 || i >= circuits.Count) return;
            var c = circuits[i];
            if (c.locked)
            {
                Error("LOCKDOWN CONTROLLER CANNOT BE ISOLATED FROM THIS CONSOLE.");
                return;
            }

            if (!c.on)
            {
                if (Load() + c.load > Capacity)
                {
                    StartCoroutine(Trip(i));
                    return;
                }
                c.on = true;
                AudioManager.Instance?.UI(ProceduralAudio.Clunk, 0.9f);
                status.text = c.name + " ENERGISED.";
                status.color = Palette.PaleBlue;
            }
            else
            {
                c.on = false;
                AudioManager.Instance?.UI(ProceduralAudio.Clunk, 0.7f);
                if (i == Medbay)
                {
                    status.text = "WARNING: LIFE SUPPORT OFFLINE. PATIENTS AT RISK.";
                    status.color = new Color(0.95f, 0.3f, 0.25f);
                    AudioManager.Instance?.UI(ProceduralAudio.ErrorBuzz, 0.6f);
                }
                else
                {
                    status.text = c.name + " ISOLATED.";
                    status.color = Palette.Amber;
                }
            }
            Refresh();
            CircuitChanged?.Invoke(i, c.on);

            if (circuits[Storage].on) Commit(true);
            else if (circuits[Security].on) Commit(false);
        }

        private IEnumerator Trip(int i)
        {
            var c = circuits[i];
            c.toggleText.text = "ON";
            c.toggleBg.color = new Color(0.6f, 0.2f, 0.15f);
            AudioManager.Instance?.UI(ProceduralAudio.Spark, 0.9f);
            AudioManager.Instance?.UI(ProceduralAudio.ErrorBuzz, 0.7f);
            Error("BREAKER TRIPPED - " + c.name + " NEEDS " + c.load + " MW. FREE UP CAPACITY FIRST.");
            for (float t = 0; t < 0.35f; t += Time.unscaledDeltaTime)
            {
                flash.color = new Color(1, 0.25f, 0.1f, 0.35f * (1f - t / 0.35f));
                yield return null;
            }
            flash.color = new Color(1, 0.2f, 0.1f, 0);
            Refresh();
        }

        private void Error(string msg)
        {
            status.text = msg;
            status.color = new Color(0.95f, 0.35f, 0.25f);
            AudioManager.Instance?.UI(ProceduralAudio.Denied, 0.6f);
        }

        private void Commit(bool storage)
        {
            committed = true;
            Refresh();
            status.text = storage ? "STORAGE B LATCH ENERGISED. MEDICAL BAY STABLE. ROUTING LOCKED BY FACILITY SYSTEM."
                                  : "SECURITY DOOR ENERGISED. MEDICAL BAY LIFE SUPPORT: NO POWER. ROUTING LOCKED BY FACILITY SYSTEM.";
            status.color = storage ? Palette.PaleBlue : new Color(0.95f, 0.3f, 0.25f);
            AudioManager.Instance?.UI(storage ? ProceduralAudio.Success : ProceduralAudio.PowerDown, 0.8f);
            StartCoroutine(CloseAfter(2.8f, storage));
        }

        private IEnumerator CloseAfter(float seconds, bool storage)
        {
            yield return new WaitForSecondsRealtime(seconds);
            Close();
            Committed?.Invoke(storage);
        }

        /// <summary>Restores a committed state (used after loading a save).</summary>
        public void SetCommittedState(bool medbayOn, bool lightingOn, bool fansOn, bool storageOn, bool securityOn)
        {
            committed = true;
            circuits[Medbay].on = medbayOn;
            circuits[Lighting].on = lightingOn;
            circuits[Fans].on = fansOn;
            circuits[Storage].on = storageOn;
            circuits[Security].on = securityOn;
            Refresh();
        }

        public void Open()
        {
            if (open) return;
            open = true;
            openedAt = Time.unscaledTime;
            panel.gameObject.SetActive(true);
            InputGate.OpenModal();
            if (!committed)
            {
                status.text = "SELECT A CIRCUIT TO ENERGISE OR ISOLATE.";
                status.color = new Color(0.7f, 0.72f, 0.75f);
            }
            Refresh();
            AudioManager.Instance?.UI(ProceduralAudio.PowerUp, 0.4f);
        }

        public void Close()
        {
            if (!open) return;
            open = false;
            panel.gameObject.SetActive(false);
            InputGate.CloseModal();
        }

        private void Update()
        {
            if (!open) return;
            var kb = Keyboard.current;
            if (kb != null && kb.escapeKey.wasPressedThisFrame && Time.unscaledTime - openedAt > 0.2f) Close();
        }
    }
}
