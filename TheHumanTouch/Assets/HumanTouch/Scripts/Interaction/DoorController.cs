using System;
using UnityEngine;

namespace HumanTouch
{
    /// <summary>
    /// Sliding door. Unlocked doors open automatically when the player is near (or can be
    /// forced open/closed by story). Locked doors show their reason when interacted with.
    /// </summary>
    public class DoorController : RegisteredBehaviour<DoorController>
    {
        public Transform leaf;
        public Vector3 openOffset = new Vector3(1.4f, 0, 0);
        public bool locked = true;
        public bool autoOpen = true;
        public string displayName = "Door";
        public string lockedReason = "Locked.";
        public float openTime = 0.9f;
        public float proximity = 2.4f;
        public Renderer indicator;

        /// <summary>Optional custom handler when a locked door is used (replaces the default message).</summary>
        [NonSerialized] public Action OnLockedInteract;

        private Vector3 closedPos;
        private float t;
        private bool forcedOpen;
        private bool forcedClosed;
        private bool lastWant;
        private Material indicatorMat;
        private bool initialized;

        protected override void Awake()
        {
            base.Awake();
            Init();
        }

        private void Init()
        {
            if (initialized) return;
            initialized = true;
            if (leaf == null) leaf = transform;
            closedPos = leaf.localPosition;
            if (indicator != null) indicatorMat = indicator.material;
            var it = GetComponent<Interactable>();
            if (it == null) it = gameObject.AddComponent<Interactable>();
            it.highlight = false;
            it.PromptProvider = () => (locked && !forcedOpen) ? displayName + " (locked)" : "";
            it.Interacted += () =>
            {
                if (!locked || forcedOpen) return;
                if (OnLockedInteract != null) OnLockedInteract();
                else HUD.Instance?.Toast(lockedReason);
                AudioManager.Instance?.PlayAt(ProceduralAudio.Denied, leaf.position, 0.5f);
            };
            UpdateIndicator();
        }

        public bool IsOpen => t > 0.95f;
        public bool IsLocked => locked;

        public void Unlock() { Init(); locked = false; forcedClosed = false; UpdateIndicator(); }
        public void Lock() { Init(); locked = true; forcedOpen = false; UpdateIndicator(); }
        public void ForceOpen() { Init(); forcedOpen = true; forcedClosed = false; UpdateIndicator(); }
        public void ForceClose() { Init(); forcedOpen = false; forcedClosed = true; }
        public void ReleaseForce() { forcedOpen = false; forcedClosed = false; UpdateIndicator(); }

        public void SetOpenImmediate(bool open)
        {
            Init();
            forcedOpen = open;
            t = open ? 1f : 0f;
            lastWant = open;
            Apply();
            UpdateIndicator();
        }

        private void UpdateIndicator()
        {
            if (indicatorMat == null) return;
            bool open = !locked || forcedOpen;
            Color c = open ? new Color(0.25f, 0.9f, 0.45f) : new Color(0.95f, 0.15f, 0.12f);
            indicatorMat.SetColor("_BaseColor", c * 0.5f);
            indicatorMat.SetColor("_EmissionColor", c * 2.2f);
        }

        private void Update()
        {
            bool want = forcedOpen;
            if (!want && !forcedClosed && !locked && autoOpen)
            {
                var p = PlayerController.Instance;
                if (p != null)
                {
                    Vector3 a = p.transform.position; a.y = 0;
                    Vector3 b = transform.position; b.y = 0;
                    want = Vector3.Distance(a, b) < proximity && Mathf.Abs(p.transform.position.y - transform.position.y) < 3f;
                }
            }
            if (want != lastWant)
            {
                lastWant = want;
                AudioManager.Instance?.PlayAt(ProceduralAudio.DoorOpen, leaf.position + Vector3.up, want ? 0.55f : 0.4f, want ? 1f : 0.9f, 14f);
            }
            float target = want ? 1f : 0f;
            if (!Mathf.Approximately(t, target))
            {
                t = Mathf.MoveTowards(t, target, Time.deltaTime / Mathf.Max(0.05f, openTime));
                Apply();
            }
        }

        private void Apply()
        {
            if (leaf == null) return;
            leaf.localPosition = closedPos + openOffset * Mathf.SmoothStep(0, 1, t);
        }
    }
}
