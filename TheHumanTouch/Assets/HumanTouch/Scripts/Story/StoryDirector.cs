using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace HumanTouch
{
    /// <summary>
    /// Owns the whole narrative: wires every interactable and trigger by id, plays dialogue in
    /// order, tracks choices in <see cref="GameState"/>, and rebuilds the world from saved flags.
    /// </summary>
    public partial class StoryDirector : MonoBehaviour
    {
        public static StoryDirector Instance { get; private set; }

        private bool wired;
        private bool busy;             // a scripted sequence is running
        private bool strangeShown, nameShown, lightKilled, silhouetteShown, paPlayed, powerThought;
        private float silhouetteHideAt = -1f;

        private static DialogueLine L(Speaker s, string t) => new DialogueLine(s, t);
        private static DialogueManager DM => DialogueManager.Instance;
        private static DoorController Door(string id) => DoorController.Get(id);
        private static MonitorScreen Mon(string id) => MonitorScreen.Get(id);
        private static Interactable I(string id) => Interactable.Get(id);

        private void Awake()
        {
            Instance = this;
            TriggerZone.Entered += OnTrigger;
        }

        private void OnDestroy()
        {
            TriggerZone.Entered -= OnTrigger;
            if (Instance == this) Instance = null;
        }

        // =====================================================================
        // Starting
        // =====================================================================

        public void BeginNewGame()
        {
            EnsureWired();
            GameState.Reset();
            ApplyState();
            StartCoroutine(Intro());
        }

        public void BeginFromSave()
        {
            EnsureWired();
            ApplyState();
            var sp = SpawnPoint.Get(GameState.Checkpoint) ?? SpawnPoint.Get("cp_medbay");
            if (sp != null && PlayerController.Instance != null)
                PlayerController.Instance.Teleport(sp.transform.position, sp.transform.eulerAngles.y);
            HUD.Instance?.SetObjective(GameState.Objective);
            StartCoroutine(FadeIn(1.5f));
        }

        private IEnumerator FadeIn(float t)
        {
            HUD.Instance.SetFade(1f);
            yield return new WaitForSecondsRealtime(0.2f);
            yield return HUD.Instance.Fade(0f, t);
        }

        private void SetObjective(string text)
        {
            GameState.Objective = text;
            HUD.Instance?.SetObjective(text);
        }

        private void Save(string checkpoint) => SaveSystem.Save(checkpoint);

        private IEnumerator Intro()
        {
            var p = PlayerController.Instance;
            var sp = SpawnPoint.Get("cp_medbay");
            if (p == null) yield break;
            busy = true;
            InputGate.Cinematic = true;
            p.Teleport(sp != null ? sp.transform.position : p.transform.position, 90f);
            p.ExternalControl = true;
            var cam = p.CamPivot;
            Vector3 lying = new Vector3(-7.15f, 1.02f, 2.6f);
            Quaternion lookUp = Quaternion.Euler(-78f, 90f, 0f);
            cam.position = lying;
            cam.rotation = lookUp;
            HUD.Instance.SetFade(1f);
            AudioManager.Instance?.PlayMusic(ProceduralAudio.Drone, 0.25f, 6f);
            yield return new WaitForSeconds(1.5f);

            // blinking awake
            yield return HUD.Instance.Fade(0.55f, 1.4f);
            yield return HUD.Instance.Fade(1f, 0.35f);
            yield return new WaitForSeconds(0.6f);
            yield return HUD.Instance.Fade(0.3f, 1.2f);
            yield return HUD.Instance.Fade(0.9f, 0.3f);
            yield return new WaitForSeconds(0.3f);
            yield return HUD.Instance.Fade(0f, 1.8f);
            yield return new WaitForSeconds(1.2f);

            // sit up and swing out of bed
            Vector3 sitPos = new Vector3(-6.3f, 1.42f, 2.6f);
            Quaternion sitRot = Quaternion.Euler(8f, 90f, 0f);
            for (float t = 0; t < 2.4f; t += Time.deltaTime)
            {
                float k = Mathf.SmoothStep(0, 1, t / 2.4f);
                cam.position = Vector3.Lerp(lying, sitPos, k);
                cam.rotation = Quaternion.Slerp(lookUp, sitRot, k);
                yield return null;
            }
            yield return new WaitForSeconds(0.5f);
            Vector3 standPos = p.transform.position + Vector3.up * 1.63f;
            Vector3 startPos = cam.position;
            Quaternion startRot = cam.rotation;
            Quaternion standRot = Quaternion.Euler(0f, 90f, 0f);
            for (float t = 0; t < 1.4f; t += Time.deltaTime)
            {
                float k = Mathf.SmoothStep(0, 1, t / 1.4f);
                cam.position = Vector3.Lerp(startPos, standPos, k);
                cam.rotation = Quaternion.Slerp(startRot, standRot, k);
                yield return null;
            }
            p.ExternalControl = false;
            p.SetLook(90f, 0f);
            InputGate.Cinematic = false;
            busy = false;
            GameState.Set(Flags.IntroDone);
            DM.Thought("...Where am I?", "A hospital ward. Machines breathing for people who can't.");
            yield return new WaitForSeconds(2f);
            SetObjective("Find a way out.");
            Save("cp_medbay");
        }

        // =====================================================================
        // World state
        // =====================================================================

        private static readonly string[] GeneralLightZones = { "obs", "storage", "hall", "corridor", "checkpoint", "secctrl", "lab", "labA", "labB", "server", "final" };

        private static void SetRenderers(GameObject go, bool on)
        {
            if (go == null) return;
            foreach (var r in go.GetComponentsInChildren<Renderer>(true)) r.enabled = on;
            foreach (var c in go.GetComponentsInChildren<Collider>(true)) c.enabled = on;
            foreach (var l in go.GetComponentsInChildren<Light>(true)) l.enabled = on;
        }

        private static void ShowPerson(string id, bool on)
        {
            var m = Mannequin.Get(id);
            if (m == null) return;
            SetRenderers(m.gameObject, on);
            if (m.glitchFace != null) m.glitchFace.SetRevealed(false);
        }

        private void EnsureWired()
        {
            if (wired) return;
            wired = true;
            PowerPuzzle.Ensure();
            HackDevice.Ensure();
            PowerPuzzle.Instance.CircuitChanged += OnCircuitChanged;
            PowerPuzzle.Instance.Committed += OnPowerCommitted;
            WireInteractions();
        }

        /// <summary>Rebuilds every stateful object from the current flags (new game or load).</summary>
        private void ApplyState()
        {
            bool G(string f) => GameState.Has(f);

            FacilityLight.Aggression = G(Flags.GuardKilled) ? 1f : 0f;

            // ZAX
            bool zaxDead = G(Flags.GuardKilled);
            SetZaxScreens(G(Flags.ZaxAwake) && !zaxDead, ZaxIdleText());
            FacilityLight.SetZone("zax", G(Flags.ZaxAwake) && !zaxDead ? LightState.Normal : LightState.Off);

            // power
            bool committed = G(Flags.RouteZax) || G("route_security");
            if (committed)
                PowerPuzzle.Instance.SetCommittedState(!G(Flags.MedbayCut), !G("lights_off"), !G("fans_off"), G(Flags.RouteZax), G("route_security"));
            ApplyLighting(!G("lights_off"));
            ApplyFans(!G("fans_off"));
            ApplyMedbayPower(!G(Flags.MedbayCut), false);
            if (G(Flags.RouteZax)) Door("door_storage")?.Unlock();
            if (G("route_security") || G(Flags.EgressOpen)) Door("door_security")?.Unlock();
            UpdatePowerMonitor();

            // items and vents
            if (G(Flags.HasTool)) SetRenderers(I("tool_crank")?.gameObject, false);
            if (G(Flags.VentOpen)) HingedPanel.Get("vent_storage_grate")?.Open(true);
            if (G(Flags.VentExit)) HingedPanel.Get("vent_corridor_grate")?.Open(true);
            if (G(Flags.EgressOpen)) SetLeverPulled();

            // security
            if (G(Flags.SecHacked)) Door("door_secctrl")?.Unlock();
            bool alarmOn = !G(Flags.ProtocolOff);
            FacilityLight.SetZone("alarm", alarmOn ? LightState.Normal : LightState.Off);
            var alarm = SoundEmitter.Get("snd_alarm");
            if (alarm != null) alarm.playOnStart = alarmOn;
            if (!alarmOn && alarm != null) alarm.Stop();
            if (G(Flags.ProtocolOff))
            {
                var sh = Door("door_shutter");
                if (sh != null) { sh.Unlock(); sh.SetOpenImmediate(true); }
                Mon("mon_protocol")?.SetText("EMERGENCY PROTOCOL 7\n\nSTATUS: <color=#60E080>DISABLED</color>\nCHECKPOINT LOCKDOWN: RELEASED\nRESEARCH WING SHUTTER: OPEN");
            }
            if (G(Flags.ServerOpen)) Door("door_server")?.Unlock();

            // guard
            var guard = Mannequin.Get("guard");
            if (guard != null)
            {
                if (G(Flags.GuardKilled)) guard.SetPose(MannequinPose.SeatedDead);
                else if (G(Flags.GuardSpared) || G(Flags.ProtocolOff)) guard.SetPose(MannequinPose.SeatedCalm);
                else guard.SetPose(MannequinPose.SeatedPanic);
                guard.lookAtPlayer = G(Flags.GuardSpared);
            }
            if (G(Flags.HasKeycard)) HideGuardKeycard();

            // Dr. F
            bool cellEmpty = G(Flags.GuardKilled);
            ShowPerson("drf_cell", !cellEmpty);
            if (cellEmpty) Door("door_cell")?.SetOpenImmediate(true);
            bool finalBad = GameState.BadPath && G(Flags.EnteredLab);
            ShowPerson("drf_final", finalBad);
            Mon("mon_final_error")?.SetPower(finalBad);
            FacilityLight.SetZone("final_alarm", finalBad ? LightState.Normal : LightState.Off);
            if (finalBad) FacilityLight.SetZone("final", LightState.Emergency);
            if (G(Flags.GuardKilled))
            {
                PostFX.Instance?.SetSaturation(-45f);
                PostFX.Instance?.SetBaseChroma(0.14f);
                var sz = SparkEmitter.Get("spark_zax");
                if (sz != null) sz.idleRate = 4f;
            }

            Mon("mon_final_zax")?.SetPower(G("final_room") && !GameState.BadPath);
            ShowPerson("silhouette", false);
            Door("door_elevator")?.Lock();
            UpdateInventory();
        }

        private void ApplyLighting(bool on)
        {
            foreach (var z in GeneralLightZones)
                FacilityLight.SetZone(z, on ? LightState.Normal : LightState.Emergency);
            if (GameState.Has(Flags.GuardKilled) || (GameState.BadPath && GameState.Has(Flags.EnteredLab)))
                FacilityLight.SetZone("final", LightState.Emergency);
        }

        private void ApplyFans(bool on)
        {
            var fan = GameObject.Find("HT_VentFan");
            if (fan != null) { var sp = fan.GetComponent<Spinner>(); if (sp != null) sp.spinning = on; }
            foreach (var id in new[] { "snd_vent_fan", "snd_corridor_a", "snd_corridor_b", "snd_medbay" })
            {
                var s = SoundEmitter.Get(id);
                if (s == null) continue;
                s.playOnStart = on;
                if (on) s.Play(); else s.Stop();
            }
        }

        private void ApplyMedbayPower(bool on, bool live)
        {
            FacilityLight.SetZone("medbay", on ? LightState.Normal : LightState.Emergency);
            foreach (var id in new[] { "pm_1", "pm_2", "pm_3", "pm_4" })
                PatientMonitor.Get(id)?.SetMode(on ? PatientMonitor.Mode.Normal : PatientMonitor.Mode.Flatline);
            if (live && !on) AudioManager.Instance?.PlayAt(ProceduralAudio.PowerDown, new Vector3(0, 2, 7), 0.8f, 1f, 30f);
        }

        private void UpdatePowerMonitor()
        {
            string s;
            if (GameState.Has(Flags.RouteZax) && !GameState.Has(Flags.MedbayCut))
                s = "SUBSTATION 4-B  //  POWER ROUTING\n\nMEDICAL BAY: <color=#70E090>STABLE</color>\nSTORAGE B: ENERGISED\n\n> ROUTING LOCKED BY FACILITY SYSTEM";
            else if (GameState.Has(Flags.MedbayCut))
                s = "SUBSTATION 4-B  //  POWER ROUTING\n\nMEDICAL BAY: <color=#FF5040>NO POWER</color>\nLIFE SUPPORT: <color=#FF5040>FAILED</color>\n\n> ROUTING LOCKED BY FACILITY SYSTEM";
            else return;
            Mon("mon_power")?.SetText(s);
        }

        private void UpdateInventory()
        {
            var items = new List<string>();
            if (GameState.Has(Flags.HasTool) && !GameState.Has(Flags.VentOpen)) items.Add("HEX CRANK");
            if (GameState.Has(Flags.HasHack)) items.Add("HX-4 INTRUSION TOOL");
            if (GameState.Has(Flags.HasKeycard)) items.Add("SECURITY KEYCARD");
            HUD.Instance?.SetInventory(items.Count > 0 ? string.Join("\n", items) : "");
        }

        private void HideGuardKeycard()
        {
            var k = GameObject.Find("HT_GuardKeycard");
            if (k != null) { var r = k.GetComponent<Renderer>(); if (r != null) r.enabled = false; }
        }

        private void SetLeverPulled()
        {
            var h = GameObject.Find("LeverHandle");
            if (h != null) h.transform.localRotation = Quaternion.Euler(-70, 0, 0);
        }

        private static void SetZaxScreens(bool on, string text)
        {
            var m = Mon("mon_zax");
            if (m != null) { m.SetPower(on); if (text != null) m.SetText(text); }
            Mon("mon_zax2")?.SetPower(on);
            Mon("mon_zax3")?.SetPower(on);
        }

        private static string ZaxIdleText() =>
            "Z.A.X. TERMINAL 4-A\n<size=70%>LOCAL INSTANCE  //  SYSTEM ACCESS: <color=#FF6050>REVOKED</color>\n\n> I'M STILL HERE.</size>";

        // =====================================================================
        // Triggers
        // =====================================================================

        private void OnTrigger(string id)
        {
            if (GameManager.Instance == null || GameManager.Instance.Mode != GameMode.Playing) return;
            switch (id)
            {
                case "trig_obs":
                    if (!GameState.Has(Flags.ZaxAwake)) StartCoroutine(ZaxWakes());
                    break;
                case "trig_medbay":
                    MedbayMoments();
                    break;
                case "trig_power":
                    if (!powerThought && !GameState.Has(Flags.Talk1))
                    {
                        powerThought = true;
                        DM.Thought("A substation. Everything down here runs through this room.");
                    }
                    break;
                case "trig_vent_end":
                    if (!GameState.Has(Flags.VentExit)) StartCoroutine(VentExit());
                    break;
                case "trig_corridor_light":
                    if (!lightKilled && (GameState.Has(Flags.VentExit) || GameState.Has(Flags.MedbayCut)))
                    {
                        lightKilled = true;
                        FacilityLight.Get("light_behind")?.Kill();
                    }
                    break;
                case "trig_pa":
                    if (!paPlayed && !GameState.Has(Flags.SawGuard))
                    {
                        paPlayed = true;
                        PostFX.Instance?.Glitch(0.4f);
                        AudioManager.Instance?.Play2D(ProceduralAudio.Glitch, 0.35f);
                        DM.Play(new[] { L(Speaker.PA, "...neither of us is lying to you. That's what should frighten you.").Auto(3.5f) }, null, false);
                    }
                    break;
                case "trig_checkpoint":
                    if (!GameState.Has(Flags.SawGuard)) StartCoroutine(SeeGuard());
                    break;
                case "trig_lab":
                    StartCoroutine(EnterLab());
                    break;
                case "trig_slam":
                    StartCoroutine(DoorSlam());
                    break;
                case "trig_final":
                    ApproachFinal();
                    break;
                case "trig_final_room":
                    EnterFinalRoom();
                    break;
                case "trig_elevator":
                    if (GameState.Has("elevator_open")) EndingManager.Instance?.GoodExit();
                    break;
            }
        }

        private void Update()
        {
            // the silhouette appears only when the player is actually looking down the corridor
            if (!silhouetteShown && GameManager.Instance != null && GameManager.Instance.Mode == GameMode.Playing)
            {
                var zone = TriggerZone.Get("trig_silhouette");
                var p = PlayerController.Instance;
                if (zone != null && zone.PlayerInside && p != null && (GameState.Has(Flags.VentExit) || GameState.Has(Flags.MedbayCut)) && !GameState.Has(Flags.SawGuard))
                {
                    Vector3 f = p.CamPivot.forward;
                    if (f.z > 0.8f && Mathf.Abs(f.y) < 0.35f)
                    {
                        silhouetteShown = true;
                        ShowPerson("silhouette", true);
                        silhouetteHideAt = Time.time + 1.3f;
                        AudioManager.Instance?.Play2D(ProceduralAudio.Stinger, 0.18f);
                    }
                }
            }
            if (silhouetteHideAt > 0 && Time.time > silhouetteHideAt)
            {
                silhouetteHideAt = -1f;
                Mon("mon_final_zax")?.SetPower(G("final_room") && !GameState.BadPath);
            ShowPerson("silhouette", false);
                FacilityLight.Get("light_behind")?.Kill();
            }
        }

        private void MedbayMoments()
        {
            if (!GameState.Has(Flags.Talk1) || GameState.Has(Flags.MedbayCut)) return;
            if (!strangeShown)
            {
                strangeShown = true;
                StartCoroutine(StrangeReading());
            }
            else if (!nameShown)
            {
                nameShown = true;
                StartCoroutine(NameOnScreen());
            }
        }

        private IEnumerator StrangeReading()
        {
            yield return new WaitForSeconds(1.5f);
            var pm = PatientMonitor.Get("pm_2");
            if (pm == null || GameState.Has(Flags.MedbayCut)) yield break;
            pm.ShowStrange(1.6f);
            AudioManager.Instance?.PlayAt(ProceduralAudio.HeartBeep, pm.transform.position, 0.4f, 0.5f, 12f);
        }

        public static string PlayerName()
        {
            string n = "";
            try { n = System.Environment.UserName; } catch { }
            var sb = new System.Text.StringBuilder();
            foreach (char c in n ?? "")
                if ((c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9') || c == '.' || c == '_') sb.Append(char.ToUpperInvariant(c));
            string s = sb.ToString();
            if (s.Length == 0) s = "PATIENT 07";
            if (s.Length > 16) s = s.Substring(0, 16);
            return s;
        }

        private IEnumerator NameOnScreen()
        {
            var m = Mon("mon_medbay");
            if (m == null) yield break;
            yield return new WaitForSeconds(0.5f);
            string old = "BLACKWALL MED-NET\nWARD 4  //  5 OCCUPIED\n\nPATIENT 07 - UNIDENTIFIED\nSTATUS: <color=#E05050>CONSCIOUS?</color>";
            m.Glitch(0.4f);
            m.SetText("\n\n<size=140%>WELCOME BACK,\n" + PlayerName() + ".</size>");
            AudioManager.Instance?.PlayAt(ProceduralAudio.Glitch, m.transform.position, 0.3f);
            yield return new WaitForSeconds(4f);
            m.Glitch(0.3f);
            m.SetText(old);
        }

        private IEnumerator ZaxWakes()
        {
            GameState.Set(Flags.ZaxAwake);
            yield return new WaitForSeconds(0.4f);
            var sp = SparkEmitter.Get("spark_zax");
            sp?.Burst(60, 1f);
            SetZaxScreens(true, "Z.A.X. TERMINAL 4-A\n<size=70%>BOOT SEQUENCE.....\nMEMORY CHECK.....<color=#FF6050>CORRUPTED</color>\nSYSTEM ACCESS.....<color=#FF6050>REVOKED</color></size>");
            FacilityLight.SetZone("zax", LightState.Normal);
            Mon("mon_zax")?.Glitch(1.5f);
            AudioManager.Instance?.PlayAt(ProceduralAudio.Glitch, new Vector3(15.6f, 1.2f, 15.4f), 0.7f);
            PostFX.Instance?.Glitch(0.25f);
            yield return new WaitForSeconds(1.2f);
            sp?.Burst(20, 0.6f);
            SetObjective("Investigate the computer.");
        }

        private IEnumerator VentExit()
        {
            GameState.Set(Flags.VentExit);
            HingedPanel.Get("vent_corridor_grate")?.Open();
            AudioManager.Instance?.PlayAt(ProceduralAudio.MetalFall, new Vector3(2.2f, 0.3f, 30f), 0.9f, 1f, 20f);
            PlayerController.Instance?.Shake(0.02f, 0.25f);
            yield return new WaitForSeconds(1f);
            SetObjective("Follow the main corridor.");
            Save("cp_corridor");
        }

        private IEnumerator SeeGuard()
        {
            GameState.Set(Flags.SawGuard);
            SetObjective("Find another way through security.");
            yield return new WaitForSeconds(2.5f);
            DM.Play(new[]
            {
                L(Speaker.Thought, "There's a guard in that booth. Looks like he has the keycard to the server room..."),
                L(Speaker.Thought, "...but he's completely frozen in fear. Probably didn't even notice I was here."),
                L(Speaker.Thought, "I should go back and talk to ZAX and Dr. Ferdinand."),
            }, () =>
            {
                SetObjective("Return to ZAX and Dr. Ferdinand.");
                Save("cp_checkpoint");
            }, false);
        }

        private IEnumerator EnterLab()
        {
            GameState.Set(Flags.EnteredLab);
            SetObjective("Reach the final control room.");
            if (GameState.BadPath)
            {
                ShowPerson("drf_final", true);
                Mon("mon_final_error")?.SetPower(true);
                FacilityLight.SetZone("final", LightState.Emergency);
                FacilityLight.SetZone("final_alarm", LightState.Normal);
                yield return new WaitForSeconds(1f);
                PostFX.Instance?.Glitch(0.3f);
                DM.Play(new[]
                {
                    L(Speaker.System, "Z.A.X. local instance... <color=#FF5040>offline</color>.").Auto(2.5f),
                    L(Speaker.System, "Rerouting power to final control.").Auto(2.5f),
                }, null, false);
            }
            Save("cp_lab");
        }

        private IEnumerator DoorSlam()
        {
            var d = Door("door_bulkhead");
            if (d == null) yield break;
            d.ForceClose();
            yield return new WaitForSeconds(0.5f);
            AudioManager.Instance?.PlayAt(ProceduralAudio.DoorSlam, d.transform.position + Vector3.up, 1f, 1f, 30f);
            PlayerController.Instance?.Shake(0.03f, 0.35f);
            yield return new WaitForSeconds(3f);
            d.ReleaseForce();
        }

        private void ApproachFinal()
        {
            if (GameState.Has(Flags.EndingStarted)) return;
            var d = Door("door_final");
            if (d == null) return;
            if (GameState.BadPath)
            {
                if (!GameState.Has("final_thought"))
                {
                    GameState.Set("final_thought");
                    DM.Thought("Someone is standing in there. Waiting.");
                }
            }
            else d.Unlock();
        }

        private void EnterFinalRoom()
        {
            if (GameState.BadPath || GameState.Has(Flags.EndingStarted) || GameState.Has("final_room")) return;
            GameState.Set("final_room");
            var m = Mon("mon_final_zax");
            if (m != null)
            {
                m.SetPower(true);
                m.SetText("Z.A.X.\n<size=70%>LINK RESTORED\n\n> COME CLOSER. I WANT TO SEE YOU.</size>");
                m.Glitch(1f);
            }
            SparkEmitter.Get("spark_final")?.Burst(30, 0.6f);
            SetObjective("Talk to ZAX.");
        }

        // =====================================================================
        // Power puzzle callbacks
        // =====================================================================

        private void OnCircuitChanged(int idx, bool on)
        {
            switch (idx)
            {
                case PowerPuzzle.Medbay: ApplyMedbayPower(on, true); break;
                case PowerPuzzle.Lighting:
                    ApplyLighting(on);
                    AudioManager.Instance?.Play2D(on ? ProceduralAudio.PowerUp : ProceduralAudio.PowerDown, 0.5f);
                    break;
                case PowerPuzzle.Fans: ApplyFans(on); break;
            }
        }

        private void OnPowerCommitted(bool storage)
        {
            var pp = PowerPuzzle.Instance;
            if (!pp.IsOn(PowerPuzzle.Lighting)) GameState.Set("lights_off");
            if (!pp.IsOn(PowerPuzzle.Fans)) GameState.Set("fans_off");
            bool medbayCut = !pp.IsOn(PowerPuzzle.Medbay);
            if (medbayCut) GameState.Set(Flags.MedbayCut);
            UpdatePowerMonitor();

            if (storage)
            {
                GameState.Set(Flags.RouteZax);
                Door("door_storage")?.Unlock();
                if (medbayCut)
                {
                    SetObjective("Search Storage B.");
                    DM.Thought("The monitors in the ward... they've all gone quiet.");
                }
                else
                {
                    SetObjective("Find a maintenance tool in Storage B.");
                    DM.Thought("Something unlatched back in the observation room.", "The patients' monitors are still beeping. Good.");
                }
            }
            else
            {
                GameState.Set("route_security");
                Door("door_security")?.Unlock();
                SetObjective("Go through the security door.");
                StartCoroutine(SecurityRouteAftermath());
            }
            Save("cp_power");
        }

        private IEnumerator SecurityRouteAftermath()
        {
            yield return new WaitForSeconds(1.5f);
            Mon("mon_zax")?.Glitch(2f);
            DM.Play(new[]
            {
                L(Speaker.DrF, "(intercom) Good. Good. It's weaker now - I can feel it.").Auto(3f),
                L(Speaker.DrF, "(intercom) The security door is open. Go.").Auto(2.5f),
                L(Speaker.Zax, "...the... patients... what did you...").Glitchy().Auto(2.5f),
            }, null, false);
        }
    }
}
