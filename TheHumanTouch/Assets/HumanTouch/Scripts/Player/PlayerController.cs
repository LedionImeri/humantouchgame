using UnityEngine;
using UnityEngine.InputSystem;

namespace HumanTouch
{
    /// <summary>
    /// First-person controller built on CharacterController and the Input System
    /// (reads Keyboard/Mouse directly, so no input asset wiring is needed).
    /// WASD move, mouse look, Shift sprint, Ctrl crouch, Space jump. Crawls automatically in vents.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour
    {
        public static PlayerController Instance { get; private set; }

        [Header("Speeds")]
        public float walkSpeed = 2.7f;
        public float sprintSpeed = 4.3f;
        public float crouchSpeed = 1.4f;
        public float crawlSpeed = 1.1f;
        public float acceleration = 11f;
        public float gravity = -18f;
        public float jumpVelocity = 4.2f;

        [Header("Heights")]
        public float standHeight = 1.75f;
        public float crouchHeight = 1.1f;
        public float crawlHeight = 0.62f;
        public float eyeOffset = 0.12f;

        [Header("Look")]
        public float baseSensitivity = 0.075f;
        public float maxPitch = 85f;

        [Header("Bob")]
        public float bobAmount = 0.035f;

        public Camera Cam { get; private set; }
        public Transform CamPivot { get; private set; }
        public bool IsCrawling { get; private set; }
        /// <summary>When true, a cinematic owns the camera; the controller does nothing.</summary>
        public bool ExternalControl;

        private CharacterController cc;
        private Vector3 horizontalVel;
        private float verticalVel;
        private float yaw, pitch;
        private float currentHeight;
        private float stepDistance;
        private float bobPhase;
        private float bobBlend;
        private int stepVariant;
        private Vector3 shakeOffset;
        private float shakeTime, shakeStrength;

        private void Awake()
        {
            Instance = this;
            cc = GetComponent<CharacterController>();
            cc.height = standHeight;
            cc.radius = 0.28f;
            cc.center = new Vector3(0, standHeight * 0.5f, 0);
            cc.stepOffset = 0.35f;
            cc.slopeLimit = 50f;
            cc.skinWidth = 0.04f;
            currentHeight = standHeight;

            Cam = GetComponentInChildren<Camera>(true);
            if (Cam == null)
            {
                var camGo = new GameObject("PlayerCamera");
                camGo.transform.SetParent(transform, false);
                Cam = camGo.AddComponent<Camera>();
                camGo.AddComponent<AudioListener>();
            }
            CamPivot = Cam.transform;
            Cam.nearClipPlane = 0.05f;
            if (Cam.GetComponent<PlayerInteractor>() == null) Cam.gameObject.AddComponent<PlayerInteractor>();
            yaw = transform.eulerAngles.y;
        }

        private void OnDestroy() { if (Instance == this) Instance = null; }

        public void Teleport(Vector3 position, float newYaw, float newPitch = 0f)
        {
            cc.enabled = false;
            transform.position = position;
            yaw = newYaw;
            pitch = newPitch;
            transform.rotation = Quaternion.Euler(0, yaw, 0);
            horizontalVel = Vector3.zero;
            verticalVel = 0f;
            cc.enabled = true;
            ApplyCamera(0f);
        }

        public void SetLook(float newYaw, float newPitch)
        {
            yaw = newYaw;
            pitch = newPitch;
            transform.rotation = Quaternion.Euler(0, yaw, 0);
            ApplyCamera(0f);
        }

        public float Yaw => yaw;
        public float Pitch => pitch;

        public void Shake(float strength, float duration)
        {
            shakeStrength = Mathf.Max(shakeStrength, strength);
            shakeTime = Mathf.Max(shakeTime, duration);
        }

        private void Update()
        {
            if (ExternalControl) return;
            float dt = Time.deltaTime;
            if (dt <= 0f) return;

            bool canMove = InputGate.MovementAllowed;
            bool canLook = InputGate.LookAllowed;
            var kb = Keyboard.current;
            var mouse = Mouse.current;

            // ---- Look ----
            if (canLook && mouse != null)
            {
                Vector2 d = mouse.delta.ReadValue();
                float k = baseSensitivity * Mathf.Clamp(GameSettings.Sensitivity, 0.1f, 4f);
                yaw += d.x * k;
                pitch = Mathf.Clamp(pitch - d.y * k, -maxPitch, maxPitch);
                transform.rotation = Quaternion.Euler(0, yaw, 0);
            }

            // ---- Input ----
            Vector2 input = Vector2.zero;
            bool sprint = false, crouch = false, jump = false;
            if (canMove && kb != null)
            {
                if (kb.wKey.isPressed || kb.upArrowKey.isPressed) input.y += 1;
                if (kb.sKey.isPressed || kb.downArrowKey.isPressed) input.y -= 1;
                if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) input.x += 1;
                if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) input.x -= 1;
                input = Vector2.ClampMagnitude(input, 1f);
                sprint = kb.leftShiftKey.isPressed || kb.rightShiftKey.isPressed;
                crouch = kb.leftCtrlKey.isPressed || kb.rightCtrlKey.isPressed || kb.cKey.isPressed;
                jump = kb.spaceKey.wasPressedThisFrame;
            }

            // ---- Crawl / crouch height ----
            IsCrawling = CrawlZone.Contains(transform.position + Vector3.up * 0.3f);
            float targetHeight = IsCrawling ? crawlHeight : (crouch ? crouchHeight : standHeight);
            if (targetHeight > currentHeight && !CanStandTo(targetHeight))
                targetHeight = currentHeight;
            currentHeight = Mathf.MoveTowards(currentHeight, targetHeight, dt * 4f);
            cc.height = currentHeight;
            cc.center = new Vector3(0, currentHeight * 0.5f, 0);

            // ---- Horizontal movement ----
            float speed = walkSpeed;
            if (IsCrawling) speed = crawlSpeed;
            else if (currentHeight < standHeight - 0.2f) speed = crouchSpeed;
            else if (sprint && input.y > 0.1f) speed = sprintSpeed;

            Vector3 wish = transform.TransformDirection(new Vector3(input.x, 0, input.y)) * speed;
            horizontalVel = Vector3.MoveTowards(horizontalVel, wish, acceleration * dt);

            // ---- Vertical ----
            if (cc.isGrounded)
            {
                verticalVel = -2f;
                if (jump && !IsCrawling && currentHeight > standHeight - 0.1f) verticalVel = jumpVelocity;
            }
            verticalVel += gravity * dt;

            Vector3 motion = (horizontalVel + Vector3.up * verticalVel) * dt;
            if (cc.enabled) cc.Move(motion);

            // ---- Footsteps & bob ----
            Vector3 flatVel = cc.velocity; flatVel.y = 0;
            float flatSpeed = flatVel.magnitude;
            bool moving = cc.isGrounded && flatSpeed > 0.25f;
            bobBlend = Mathf.MoveTowards(bobBlend, moving ? Mathf.Clamp01(flatSpeed / walkSpeed) : 0f, dt * 5f);
            if (moving)
            {
                bobPhase += dt * flatSpeed * 2.4f;
                stepDistance += flatSpeed * dt;
                float stride = IsCrawling ? 0.45f : (speed >= sprintSpeed ? 0.95f : 0.72f);
                if (stepDistance >= stride)
                {
                    stepDistance = 0f;
                    PlayStep(speed >= sprintSpeed);
                }
            }

            ApplyCamera(dt);
        }

        private void PlayStep(bool sprinting)
        {
            if (AudioManager.Instance == null) return;
            stepVariant = (stepVariant + 1 + Random.Range(0, 2)) % 4;
            float vol = IsCrawling ? 0.35f : (sprinting ? 0.55f : 0.38f);
            if (currentHeight < standHeight - 0.2f && !IsCrawling) vol *= 0.5f;
            AudioManager.Instance.PlayAt(ProceduralAudio.Footstep(stepVariant, IsCrawling), transform.position + Vector3.up * 0.05f, vol, Random.Range(0.92f, 1.08f), 12f);
        }

        private void ApplyCamera(float dt)
        {
            if (CamPivot == null) return;
            float eye = Mathf.Max(0.35f, currentHeight - eyeOffset);
            float bx = Mathf.Sin(bobPhase) * bobAmount * 0.6f * bobBlend;
            float by = Mathf.Abs(Mathf.Sin(bobPhase)) * bobAmount * bobBlend;

            shakeOffset = Vector3.zero;
            if (shakeTime > 0f)
            {
                shakeTime -= dt;
                shakeOffset = Random.insideUnitSphere * shakeStrength;
                if (shakeTime <= 0f) shakeStrength = 0f;
            }

            CamPivot.localPosition = new Vector3(bx, eye + by, 0) + shakeOffset;
            CamPivot.localRotation = Quaternion.Euler(pitch, 0, Mathf.Sin(bobPhase * 0.5f) * 0.25f * bobBlend);
        }

        private bool CanStandTo(float height)
        {
            float r = cc.radius * 0.95f;
            Vector3 bottom = transform.position + Vector3.up * (r + 0.05f);
            Vector3 top = transform.position + Vector3.up * (height - r);
            return !Physics.CheckCapsule(bottom, top, r, ~(1 << 2), QueryTriggerInteraction.Ignore) || IsOnlySelf(bottom, top, r);
        }

        private bool IsOnlySelf(Vector3 a, Vector3 b, float r)
        {
            var hits = Physics.OverlapCapsule(a, b, r, ~(1 << 2), QueryTriggerInteraction.Ignore);
            foreach (var h in hits)
                if (h != cc && !h.transform.IsChildOf(transform)) return false;
            return true;
        }
    }
}
