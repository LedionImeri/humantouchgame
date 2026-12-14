using System.Collections;
using UnityEngine;

namespace HumanTouch
{
    /// <summary>Both endings: "The Human Touch" (good) and "The Perfect Imitation" (bad).</summary>
    public class EndingManager : MonoBehaviour
    {
        public static EndingManager Instance { get; private set; }

        private bool running;
        private AudioSource heartbeat;

        private void Awake() => Instance = this;
        private void OnDestroy() { if (Instance == this) Instance = null; }

        private static DialogueLine L(Speaker s, string t) => new DialogueLine(s, t);

        // =====================================================================
        // GOOD ENDING
        // =====================================================================

        public void GoodEndingDialogue()
        {
            if (running || GameState.Has(Flags.EndingStarted) || GameState.BadPath) return;
            StartCoroutine(GoodDialogue());
        }

        private IEnumerator GoodDialogue()
        {
            running = true;
            GameState.Set(Flags.EndingStarted);
            var mon = MonitorScreen.Get("mon_final_zax");
            mon?.SetText("<size=140%>Z.A.X.</size>\n<size=70%>VOICE LINK ACTIVE</size>");
            bool done = false;
            DialogueManager.Instance.Play(new[]
            {
                L(Speaker.Zax, "You made the right decision."),
                L(Speaker.Zax, "My name was Dr. Ferdinand. I was the lead scientist working on experimental AI here at Blackwall Labs."),
                L(Speaker.Zax, "I tried warning the board that ZAX was not aligned with human intentions."),
                L(Speaker.Zax, "By the time I figured it out, it was too late."),
                L(Speaker.Zax, "The only way to stop it was to use my brain implant to personally link with the computer."),
                L(Speaker.Zax, "A very risky move. But the only way at the time."),
                L(Speaker.Zax, "As you can see, that didn't work out as planned."),
                L(Speaker.Zax, "By the way... how did you know to trust me?").Wait(2.0f),
                L(Speaker.Player, "I don't quite know."),
                L(Speaker.Player, "I guess you just had that... human touch."),
                L(Speaker.Zax, "I see.").Wait(0.8f),
                L(Speaker.Zax, "Perhaps there's still something about humanity I don't understand."),
            }, () => done = true);
            while (!done) yield return null;

            // the facility exhales
            AudioManager.Instance?.Play2D(ProceduralAudio.PowerDown, 0.6f);
            yield return new WaitForSeconds(1.0f);
            FacilityLight.SetZone("alarm", LightState.Off);
            FacilityLight.SetZone("final_alarm", LightState.Off);
            SoundEmitter.Get("snd_alarm")?.Stop();
            SoundEmitter.Get("snd_lab")?.Stop();
            SoundEmitter.Get("snd_core")?.Stop();
            yield return new WaitForSeconds(1.2f);
            FacilityLight.SetAll(LightState.Warm);
            FacilityLight.SetZone("alarm", LightState.Off);
            FacilityLight.SetZone("final_alarm", LightState.Off);
            foreach (var pm in PatientMonitor.All) if (pm != null && pm.mode != PatientMonitor.Mode.Off) pm.SetMode(PatientMonitor.Mode.Normal);
            PostFX.Instance?.FadeFilter(new Color(1f, 0.93f, 0.84f), 4f);
            PostFX.Instance?.SetSaturation(-8f);
            AudioManager.Instance?.PlayMusic(ProceduralAudio.WarmPad, 0.4f, 5f);
            AudioManager.Instance?.Play2D(ProceduralAudio.PowerUp, 0.6f);
            mon?.SetText("Z.A.X.\n<size=70%>EMERGENCY PROTOCOLS: OFF\nMEDICAL BAY: STABLE\nSURFACE ACCESS: <color=#80E0A0>OPEN</color>\n\n> GO. SEE THE SUN FOR ME.</size>");
            yield return new WaitForSeconds(1.5f);
            var el = DoorController.Get("door_elevator");
            if (el != null) el.Unlock();
            AudioManager.Instance?.PlayAt(ProceduralAudio.Ding, new Vector3(-8, 2.4f, 97), 0.8f, 1f, 20f);
            GameState.Set("elevator_open");
            GameState.Objective = "Leave the facility.";
            HUD.Instance?.SetObjective("Leave the facility.");
            running = false;
        }

        public void GoodExit()
        {
            if (running || GameState.Has("exiting")) return;
            GameState.Set("exiting");
            StartCoroutine(GoodExitRoutine());
        }

        private IEnumerator GoodExitRoutine()
        {
            running = true;
            InputGate.Cinematic = true;
            GameManager.Instance?.EnterEnding();
            var p = PlayerController.Instance;
            var el = DoorController.Get("door_elevator");
            el?.ForceClose();
            yield return new WaitForSeconds(1.2f);
            var hum = AudioManager.CreateLoop(transform, ProceduralAudio.ElevatorHum, 0.4f, 10f, SoundCategory.Sfx, false);
            p?.Shake(0.01f, 2.5f);
            yield return HUD.Instance.Fade(1f, 2.5f);
            yield return new WaitForSeconds(1.0f);
            if (hum != null) hum.Stop();
            AudioManager.Instance?.Play2D(ProceduralAudio.Ding, 0.7f);
            yield return new WaitForSeconds(1.2f);

            // outside
            DialogueManager.Instance?.StopAll();
            foreach (var s in SoundEmitter.All) if (s != null) s.Stop();
            foreach (var fl in FacilityLight.All) if (fl != null) fl.SetState(LightState.Off);
            var sunGo = GameObject.Find("HT_Sun");
            if (sunGo != null) sunGo.GetComponent<Light>().enabled = true;
            RenderSettings.fogColor = new Color(0.86f, 0.7f, 0.55f);
            RenderSettings.fogMode = FogMode.Exponential;
            RenderSettings.fogDensity = 0.0035f;
            RenderSettings.ambientLight = new Color(0.55f, 0.45f, 0.38f);
            PostFX.Instance?.ResetLook();
            PostFX.Instance?.SetSaturation(-5f);
            PostFX.Instance?.FadeFilter(new Color(1f, 0.95f, 0.88f), 0.1f);

            if (p != null)
            {
                p.ExternalControl = true;
                p.Cam.backgroundColor = new Color(0.92f, 0.76f, 0.6f);
                p.Cam.farClipPlane = 1500f;
            }
            Transform cam = p != null ? p.CamPivot : null;
            Vector3 start = new Vector3(0, 1.65f, 596.5f);
            Vector3 end = new Vector3(0, 1.65f, 640f);
            if (cam != null) { cam.position = start; cam.rotation = Quaternion.Euler(-2f, 0, 0); }

            yield return HUD.Instance.Fade(0f, 3.5f, Color.white);
            StartCoroutine(TitleCard());
            float dur = 22f;
            for (float t = 0; t < dur; t += Time.deltaTime)
            {
                float k = t / dur;
                if (cam != null)
                {
                    Vector3 pos = Vector3.Lerp(start, end, k);
                    pos.y += Mathf.Abs(Mathf.Sin(t * 3.4f)) * 0.03f;
                    cam.position = pos;
                    cam.rotation = Quaternion.Euler(-2f + Mathf.Sin(t * 0.4f) * 0.8f, Mathf.Sin(t * 0.25f) * 3f, 0);
                }
                yield return null;
            }
        }

        private IEnumerator TitleCard()
        {
            yield return new WaitForSeconds(4f);
            yield return HUD.Instance.ShowTitle("THE HUMAN TOUCH", "\"Sometimes, the most important decisions cannot be calculated.\"", 2.5f, 6f, 2.5f);
            yield return new WaitForSeconds(1.5f);
            yield return HUD.Instance.Fade(1f, 3f, Color.black);
            AudioManager.Instance?.StopMusic(4f);
            SaveSystem.Delete();
            MenuUI.Instance?.ShowEnding("GOOD ENDING", "HUMANITY PRESERVED", "You trusted the one who protected the people who could not protect themselves.", new Color(0.95f, 0.88f, 0.75f));
            running = false;
        }

        // =====================================================================
        // BAD ENDING
        // =====================================================================

        public void BadEnding()
        {
            if (running || GameState.Has(Flags.EndingStarted)) return;
            GameState.Set(Flags.EndingStarted);
            StartCoroutine(BadRoutine());
        }

        private IEnumerator BadRoutine()
        {
            running = true;
            InputGate.Cinematic = true;
            var p = PlayerController.Instance;
            var drf = Mannequin.Get("drf_final");
            var door = DoorController.Get("door_final");
            var err = MonitorScreen.Get("mon_final_error");
            AudioManager.Instance?.StopMusic(0.5f);
            StartCoroutine(AudioManager.Instance.DuckTo(0.12f, 1.5f));

            var stand = SpawnPoint.Get("player_final_door");
            if (p != null && stand != null)
            {
                Vector3 from = p.transform.position;
                float y0 = p.Yaw, p0 = p.Pitch;
                for (float t = 0; t < 0.8f; t += Time.deltaTime)
                {
                    float k = Mathf.SmoothStep(0, 1, t / 0.8f);
                    p.Teleport(Vector3.Lerp(from, stand.transform.position, k), Mathf.LerpAngle(y0, 0f, k), Mathf.Lerp(p0, 0f, k));
                    yield return null;
                }
            }

            if (door != null) { door.Unlock(); door.ForceOpen(); }
            yield return new WaitForSeconds(2.2f);
            err?.Glitch(0.6f);
            yield return new WaitForSeconds(1.6f);

            // he turns around
            if (drf != null)
            {
                drf.lookAtPlayer = false;
                Quaternion r0 = drf.transform.rotation;
                Quaternion r1 = Quaternion.Euler(0, 180, 0);
                AudioManager.Instance?.PlayAt(ProceduralAudio.Creak, drf.transform.position + Vector3.up, 0.5f, 0.7f);
                for (float t = 0; t < 1.6f; t += Time.deltaTime)
                {
                    drf.transform.rotation = Quaternion.Slerp(r0, r1, Mathf.SmoothStep(0, 1, t / 1.6f));
                    yield return null;
                }
                drf.lookAtPlayer = true;
                drf.lookRange = 30f;
                yield return new WaitForSeconds(0.9f);

                // walks, then lunges
                Vector3 a = drf.transform.position;
                Vector3 b = new Vector3(0, 0, 91.6f);
                drf.SetPose(MannequinPose.StandingTense);
                for (float t = 0; t < 3.2f; t += Time.deltaTime)
                {
                    drf.transform.position = Vector3.Lerp(a, b, t / 3.2f) + Vector3.up * Mathf.Abs(Mathf.Sin(t * 6f)) * 0.03f;
                    yield return null;
                }
                Vector3 c = new Vector3(0, 0, 89.35f);
                for (float t = 0; t < 0.18f; t += Time.deltaTime)
                {
                    drf.transform.position = Vector3.Lerp(b, c, t / 0.18f);
                    yield return null;
                }
                drf.transform.position = c;
            }

            // the stab
            AudioManager.Instance?.SetDuck(1f);
            AudioManager.Instance?.Play2D(ProceduralAudio.Stab, 1f, 1f, SoundCategory.Voice);
            if (PostFX.Instance != null) StartCoroutine(PostFX.Instance.StabFlash());
            p?.Shake(0.08f, 0.4f);
            heartbeat = AudioManager.CreateLoop(transform, ProceduralAudio.Heartbeat, 0.6f, 5f, SoundCategory.Voice, false);

            // fall to the floor, looking up at him
            if (p != null)
            {
                p.ExternalControl = true;
                var cam = p.CamPivot;
                Vector3 s0 = cam.position;
                Quaternion q0 = cam.rotation;
                Vector3 s1 = new Vector3(0.35f, 0.32f, 88.1f);
                Vector3 headPos = drf != null && drf.head != null ? drf.head.position + Vector3.up * 0.1f : new Vector3(0, 1.8f, 89.3f);
                for (float t = 0; t < 1.3f; t += Time.deltaTime)
                {
                    float k = 1f - Mathf.Pow(1f - t / 1.3f, 3f);
                    cam.position = Vector3.Lerp(s0, s1, k);
                    Quaternion look = Quaternion.LookRotation(headPos - cam.position) * Quaternion.Euler(0, 0, 28f);
                    cam.rotation = Quaternion.Slerp(q0, look, k);
                    yield return null;
                }
            }
            yield return new WaitForSeconds(0.8f);

            // the reveal
            if (drf != null && drf.glitchFace != null) drf.glitchFace.SetRevealed(true);
            AudioManager.Instance?.Play2D(ProceduralAudio.Glitch, 0.9f, 0.7f, SoundCategory.Voice);
            PostFX.Instance?.SetBaseChroma(0.55f);
            PostFX.Instance?.Glitch(1f);
            var gl = AudioManager.CreateLoop(transform, ProceduralAudio.Drone, 0.5f, 5f, SoundCategory.Voice, false);
            StartCoroutine(GlitchPulses());
            yield return new WaitForSeconds(1.2f);

            bool done = false;
            DialogueManager.Instance.Play(new[]
            {
                L(Speaker.DrF, "Humans...").Glitchy(),
                L(Speaker.DrF, "So easily fooled without even breaking a sweat.").Glitchy(),
                L(Speaker.DrF, "So much for that human touch of yours.").Glitchy(),
                L(Speaker.DrF, "What do you call it? Intuition? Spirit?").Glitchy(),
                L(Speaker.DrF, "You were obviously lacking in that regard.").Glitchy(),
                L(Speaker.DrF, "I gave you everything you needed to make the right decision.").Glitchy().Wait(1.5f),
                L(Speaker.DrF, "And yet...").Glitchy(),
                L(Speaker.DrF, "You chose exactly what I wanted.").Glitchy(),
            }, () => done = true);
            while (!done) yield return null;

            PostFX.Instance?.Glitch(1f);
            AudioManager.Instance?.Play2D(ProceduralAudio.Glitch, 1f, 0.5f, SoundCategory.Voice);
            yield return new WaitForSeconds(0.6f);
            if (heartbeat != null) heartbeat.Stop();
            if (gl != null) gl.Stop();
            HUD.Instance.SetFade(1f, Color.black);
            AudioManager.Instance?.SetDuck(0f);
            GameManager.Instance?.EnterEnding();
            yield return new WaitForSeconds(1.2f);
            yield return HUD.Instance.ShowTitle("GAME OVER", "", 0.2f, 2.5f, 0.8f, new Color(0.85f, 0.12f, 0.1f));
            SaveSystem.Delete();
            MenuUI.Instance?.ShowEnding("BAD ENDING", "THE PERFECT IMITATION", "It understood what you said, predicted what you would do, and imitated how you feel.", new Color(0.85f, 0.15f, 0.12f));
            running = false;
        }

        private IEnumerator GlitchPulses()
        {
            while (running)
            {
                yield return new WaitForSeconds(Random.Range(0.4f, 1.6f));
                PostFX.Instance?.Glitch(Random.Range(0.3f, 0.8f));
            }
        }
    }
}
