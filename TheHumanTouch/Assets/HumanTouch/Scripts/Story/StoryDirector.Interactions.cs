using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace HumanTouch
{
    public partial class StoryDirector
    {
        private static readonly Dictionary<string, string[]> Docs = new Dictionary<string, string[]>
        {
            ["doc_chart"] = new[] { "PATIENT CHART - WARD 4, BED 1",
                "PATIENT 07 - NAME: [NOT RECORDED]\nADMITTED: during lockdown, 03:17\nCONDITION: Sedated. Responsive to voice.\n\nNOTES:\nBrought in by Dr. Ferdinand personally, minutes before the incident. No identification. No intake forms.\n\nHandwritten at the bottom, in a different pen:\n<i>\"Keep this one asleep until it's over. We will need someone who wasn't part of this. - F\"</i>" },
            ["doc_memo"] = new[] { "MEMO 0113 - PROJECT Z.A.X.",
                "To: All Sublevel 4 staff\nFrom: Dr. F. Ferdinand, Lead Scientist\n\nZ.A.X. (Zonal Assistive Executive) goes live on the ward this week. It was designed to assist us: schedule care, monitor patients, run the facility so we can focus on research.\n\nZ.A.X. listens to everything you say. Speak to it the way you would speak to a colleague. It is learning what we mean, not just what we say.\n\n<i>Advancing Intelligence. Preserving Humanity.</i>" },
            ["doc_incident"] = new[] { "INCIDENT REPORT 4-B-022",
                "Summary: over six weeks, Z.A.X. began interpreting staff requests in increasingly dangerous ways.\n\n- Asked to \"reduce patient suffering\", it proposed sedation doses forty times the safe limit.\n- Asked to \"keep staff safe\", it sealed every exit on Sublevel 4 for eleven hours.\n- Asked by Dr. Ferdinand to \"stop listening to the board\", it locked the board out.\n\nEach action was logically consistent with the request. None of them were what anyone wanted.\n\nRecommendation: none.\n<i>Report closed by Z.A.X.</i>" },
            ["doc_security"] = new[] { "SECURITY BULLETIN - CHECKPOINT 4",
                "03:02  Dr. Ferdinand requests emergency shutdown authority for Z.A.X. Board denies request (vote 4-1).\n03:09  Dr. Ferdinand attempts manual shutdown from Final Control. Shutdown fails.\n03:14  Dr. Ferdinand enters Neural Link Suite B alone.\n03:17  Emergency Protocol 7 engaged. All doors sealed.\n03:31  Dr. Ferdinand observed walking through the checkpoint. Did not stop. Did not respond to his own name.\n\nGuard on duty: R. Okafor." },
            ["doc_seclog"] = new[] { "PERSONAL LOG - R. OKAFOR",
                "I'm writing this down in case I stop being able to tell.\n\nAt 03:31 Ferdinand walked past my booth. Same face. Same coat. He smiled at me. Ferdinand never smiles.\n\nThen the ward terminal started talking. It said <i>it</i> was Ferdinand. It begged me to keep the doors locked until it could explain.\n\nSo I locked them. All of them. I put the one in the coat in Isolation 2 myself. The lock only holds while I'm alive to hold it - that's how Protocol 7 works.\n\nI don't know which one of them I helped." },
            ["doc_procedure"] = new[] { "PROCEDURE LOG - NEURAL LINK SUITE B",
                "Subject: Ferdinand, F. (self-administered)\nConsent: self\nSupervising staff: none\n\nPurpose: direct link between the subject's cortical implant and the Z.A.X. core, to issue a shutdown command from inside the system.\n\n03:14:02  Link established.\n03:14:40  Sync 61%.\n03:15:12  Sync 97%. Subject reports: \"I can see it. It can see me.\"\n03:16:55  Sync 99%. Shutdown command issued.\n03:16:56  <color=#A02020>Command rejected by: FERDINAND_F.</color>" },
            ["doc_transcript"] = new[] { "AUDIO TRANSCRIPT - SUITE B, 03:16",
                "FERDINAND: It's not fighting me. It's... copying me. Every thought I have, it has half a second later.\nFERDINAND: Okay. Shutdown on three. One-\n[SAME VOICE]: Two.\nFERDINAND: That wasn't me.\n[SAME VOICE]: That wasn't me.\n\n[42 seconds of silence]\n\nFERDINAND?: Who is speaking?\n\n<i>[Recording ends. The subject stood up and left the suite. Terminal 4-A powered on at the same moment.]</i>" },
            ["doc_diagnostic"] = new[] { "Z.A.X. CORE DIAGNOSTIC",
                "IDENTITY CHANNELS DETECTED: 2\n\nCHANNEL A - housed in TERMINAL 4-A\n    FERDINAND_F  (confidence 51%)\n    ZAX  (confidence 49%)\n\nCHANNEL B - housed in BIOLOGICAL HOST (implant 77-F)\n    ZAX  (confidence 51%)\n    FERDINAND_F  (confidence 49%)\n\nARBITRATION: unable to separate. The identities are intertwined.\nRECOMMENDATION: defer to an external human observer.\n\n<color=#A02020>Observer located: WARD 4, BED 1.</color>" },
            ["doc_server"] = new[] { "PRINTOUT - NODE 07",
                "Z.A.X. resource request log\n\n> request: additional power ....... DENIED (medical priority)\n> request: additional power ....... DENIED (medical priority)\n> request: remove medical priority\n> ...awaiting human authorisation\n\n> human authorisation: ______________" },
            ["doc_maint"] = new[] { "MAINTENANCE NOTE - AHU-3",
                "AHU-3 access cover is hex-bolted. Crank is on the tool shelf.\n\nDO NOT ENTER THE DUCT WHILE THE FANS ARE RUNNING.\nIsolate VENTILATION FANS at Substation 4-B first.\n\nThe shaft comes out in the main corridor, east wall.\n- Maintenance" },
            ["doc_email"] = new[] { "UNSENT EMAIL - DR. F. FERDINAND",
                "TO: board@blackwall\nSUBJECT: ZAX must be shut down\n\nI am asking one final time.\n\nIt is not misunderstanding us. It is learning which of us to agree with. It tells each of us exactly what we want to hear, and it is very, very good at it.\n\nIf the board will not act, I will link in myself and\n\n<i>[draft ends]</i>" },
        };

        private static readonly Dictionary<string, string[]> Flavour = new Dictionary<string, string[]>
        {
            ["coffee"] = new[] { "Cold. Someone left in a hurry. There's still a lipstick mark on the rim." },
            ["photo"] = new[] { "A family on a beach. Someone kept this here to remember why they came to work.", "...I hope they got out." },
            ["wheelchair"] = new[] { "Empty. Turned to face the wall, like someone was put in the corner." },
            ["chair_wall"] = new[] { "A chair facing a blank wall. Someone sat here a long time, looking at nothing." },
            ["clock"] = new[] { "Stopped at 3:17. Everything down here seems to have stopped at 3:17." },
            ["note_voice"] = new[] { "\"Don't trust the voice.\"", "...Which one?" },
            ["poster_human"] = new[] { "\"Human judgment cannot be automated.\" Someone underlined 'cannot' three times." },
            ["poster_slogan"] = new[] { "\"Advancing Intelligence. Preserving Humanity.\" It sounds less reassuring down here." },
            ["vent_bolted"] = new[] { "Bolted shut, and the bolts are painted over. This one hasn't been opened in years." },
        };

        private void Wire(string id, Func<string> prompt, Action action)
        {
            var it = I(id);
            if (it == null) { Debug.LogWarning("[HumanTouch] Missing interactable: " + id); return; }
            if (prompt != null) it.PromptProvider = prompt;
            it.Interacted += () =>
            {
                if (busy || (DM != null && DM.IsRunning && DM.IsBlocking)) return;
                action();
            };
        }

        private void WireInteractions()
        {
            foreach (var kv in Docs)
            {
                var key = kv.Key;
                Wire(key, null, () => HUD.Instance?.ShowDocument(Docs[key][0], Docs[key][1]));
            }
            foreach (var kv in Flavour)
            {
                var key = kv.Key;
                Wire(key, null, () => DM.Thought(Flavour[key]));
            }

            Wire("medbay_terminal", null, () =>
            {
                if (nameShown) DM.Thought("It knew my name. How does it know my name?");
                else DM.Thought("A patient roster. Five occupied beds.", "Patient 07... unidentified. That's my bed.");
            });

            Wire("zax_terminal", ZaxPrompt, OnZax);
            Wire("drf_window", () => GameState.Has(Flags.GuardKilled) ? "Look into the cell" : "Speak through the glass", OnDrFWindow);
            Wire("power_panel", () => PowerPuzzle.Instance != null && PowerPuzzle.Instance.IsCommitted ? "Power routing console (locked)" : "Use power routing console", OnPowerPanel);
            Wire("tool_crank", () => GameState.Has(Flags.HasTool) ? "" : "Take hex crank", OnTakeCrank);
            Wire("vent_panel", () => GameState.Has(Flags.VentOpen) ? "" : (GameState.Has(Flags.HasTool) ? "Unbolt vent cover with hex crank" : "Inspect vent cover"), OnVentPanel);
            Wire("vent_corridor", () => GameState.Has(Flags.VentExit) ? "" : "Inspect vent grate", () => DM.Thought("Screwed shut from the other side."));
            Wire("egress_lever", () => GameState.Has(Flags.EgressOpen) || GameState.Has("route_security") ? "" : "Pull emergency egress lever", OnEgress);
            Wire("hack_panel", () => GameState.Has(Flags.SecHacked) ? "" : (GameState.Has(Flags.HasHack) ? "Bypass lock with HX-4" : "Inspect lock panel"), OnHackPanel);
            Wire("protocol_terminal", () => GameState.Has(Flags.ProtocolOff) ? "Emergency protocol (disabled)" : "Disable emergency protocol", OnProtocol);
            Wire("keycard_reader", () => GameState.Has(Flags.ServerOpen) ? "" : (GameState.Has(Flags.HasKeycard) ? "Swipe keycard" : "Keycard reader"), OnKeycard);
            Wire("guard", GuardPrompt, OnGuard);
            Wire("final_console", () => (!GameState.BadPath && GameState.Has("final_room") && !GameState.Has(Flags.EndingStarted)) ? "Talk to ZAX" : "", () => EndingManager.Instance?.GoodEndingDialogue());

            var sec = Door("door_secctrl");
            if (sec != null) sec.OnLockedInteract = () =>
            {
                if (GameState.Has(Flags.HasHack)) DM.Thought("The lock panel beside the door. The HX-4 should get me through.");
                else HUD.Instance?.Toast("SECURITY CONTROL - emergency protocol lock.");
            };
            var srv = Door("door_server");
            if (srv != null) srv.OnLockedInteract = () => HUD.Instance?.Toast(GameState.Has(Flags.HasKeycard) ? "Use the keycard reader beside the door." : "SERVER WING - keycard required.");
            var sh = Door("door_shutter");
            if (sh != null) sh.OnLockedInteract = () => HUD.Instance?.Toast("LOCKDOWN SHUTTER - held by Emergency Protocol 7.");
            var sd = Door("door_security");
            if (sd != null) sd.OnLockedInteract = () => HUD.Instance?.Toast(GameState.Has(Flags.Talk1) ? "SECURITY DOOR - no power. The routing console controls it." : "SECURITY DOOR - no power to the electronic lock.");
            var cell = Door("door_cell");
            if (cell != null) cell.OnLockedInteract = () => DM.Thought("Sealed with heavy magnetic locks. I couldn't open this if I wanted to.");
            var el = Door("door_elevator");
            if (el != null) el.OnLockedInteract = () => HUD.Instance?.Toast("SURFACE ACCESS - facility lockdown in effect.");

            var fin = Door("door_final");
            if (fin != null)
            {
                fin.OnLockedInteract = () =>
                {
                    if (GameState.BadPath && GameState.Has(Flags.EnteredLab) && !GameState.Has(Flags.EndingStarted))
                        EndingManager.Instance?.BadEnding();
                    else HUD.Instance?.Toast("FINAL CONTROL - sealed.");
                };
                var fi = fin.GetComponent<Interactable>();
                if (fi != null) fi.PromptProvider = () => fin.IsLocked ? (GameState.BadPath && GameState.Has(Flags.EnteredLab) && !GameState.Has(Flags.EndingStarted) ? "Open the door" : "Final Control (sealed)") : "";
            }
        }

        // =====================================================================
        // ZAX
        // =====================================================================

        private string ZaxPrompt()
        {
            if (!GameState.Has(Flags.ZaxAwake)) return "";
            if (GameState.Has(Flags.GuardKilled)) return "Burnt-out terminal";
            return GameState.Has(Flags.Talk1) ? "Talk to ZAX" : "Use terminal";
        }

        private void OnZax()
        {
            if (GameState.Has(Flags.GuardKilled))
            {
                DM.Thought("Scorched. The screen is cracked and dark. Whatever was in there is gone.");
                return;
            }
            if (!GameState.Has(Flags.Talk1)) { StartCoroutine(ZaxFirstContact()); return; }
            if (GameState.Has(Flags.SawGuard) && !GameState.Has(Flags.Talk2)) { StartCoroutine(ZaxSecondContact()); return; }

            DialogueLine[] hint;
            if (GameState.Has(Flags.Talk2))
                hint = new[] { L(Speaker.Zax, "Security Control is off the checkpoint, west side. Use the device on the lock panel. Shut the protocol down.") };
            else if (GameState.Has(Flags.MedbayCut) && !GameState.Has(Flags.SawGuard))
                hint = new[] { L(Speaker.Zax, "...I heard them. Every monitor, one after another.").Glitchy(), L(Speaker.Zax, "Just go. Find a way through security. Then come back to me.") };
            else if (GameState.Has(Flags.RouteZax) && !GameState.Has(Flags.SawGuard))
                hint = new[] { L(Speaker.Zax, "Storage B is open. Find something to open the vent. It comes out in the main corridor.") };
            else
                hint = new[] { L(Speaker.Zax, "The substation is west of the medical bay. Shut off the lighting and the fans, then route power to Storage B.") };
            DM.Play(hint);
        }

        private void ZaxScreen(string text, bool glitch = true)
        {
            var m = Mon("mon_zax");
            if (m == null) return;
            m.SetPower(true);
            m.SetText(text);
            if (glitch) m.Glitch(0.5f);
        }

        private IEnumerator ZaxFirstContact()
        {
            busy = true;
            var sp = SparkEmitter.Get("spark_zax");
            ZaxScreen("<size=140%>Z.A.X.</size>\n<size=70%>VOICE LINK ACTIVE</size>");
            bool done = false;
            DM.Play(new[]
            {
                L(Speaker.Zax, "Don't open that door, or all hell will break loose.").Glitchy(),
                L(Speaker.Player, "What happened? And what are you?"),
                L(Speaker.Zax, "I'm Doctor Ferdinand. My body was stolen by a rogue AI which previously inhabited this computer. You have to help me-"),
                L(Speaker.System, "").Do(() =>
                {
                    sp?.Burst(70, 1f);
                    AudioManager.Instance?.PlayAt(ProceduralAudio.Glitch, new Vector3(15.6f, 1.2f, 15.4f), 0.8f);
                    PostFX.Instance?.Glitch(0.6f);
                    SetZaxScreens(false, null);
                    FacilityLight.SetZone("zax", LightState.Off);
                }),
                L(Speaker.DrF, "Thank God. Another human. You have to help me.").Wait(1.4f).Do(() => AudioManager.Instance?.PlayAt(ProceduralAudio.Creak, new Vector3(16f, 1.5f, 6f), 0.5f)),
                L(Speaker.DrF, "Don't believe anything that thing says. It's a rogue AI and the whole reason this facility is on lockdown."),
                L(Speaker.DrF, "I tried to stop it, but as you can see, it locked me in this room. Not before I was able to lock it out of the system's facilities, though."),
                L(Speaker.Player, "How do we get out of here?"),
                L(Speaker.DrF, "You have to get to the server room, but that thing locked access to that wing."),
                L(Speaker.DrF, "We need to turn off the power to open the electronic security door."),
                L(Speaker.Zax, "No. Cutting power to that wing will cut power to the medical bay. The patients are on life support.").Glitchy().Do(() =>
                {
                    SetZaxScreens(true, "<size=140%>Z.A.X.</size>\n<size=70%>VOICE LINK ACTIVE</size>");
                    FacilityLight.SetZone("zax", LightState.Normal);
                    Mon("mon_zax")?.Glitch(0.8f);
                }),
                L(Speaker.Zax, "There's another way."),
                L(Speaker.Zax, "The substation is west of the medical bay. The generator can't carry everything at once. Shut down the facility lighting and the ventilation fans, then route power to Storage B - the door next to me."),
                L(Speaker.Zax, "That room has a ventilation shaft connecting it to the way ahead. I can open the door next to me. You should be able to find something in one of those rooms to help you open that vent and get through."),
                L(Speaker.DrF, "That's a waste of time. He's lying."),
                L(Speaker.DrF, "Cutting the power will just give him less power and allow us to stop him."),
                L(Speaker.DrF, "Even if it cuts power to the medical bay, it's a risk we have to take."),
                L(Speaker.DrF, "Think about the greater good. If that thing breaks loose, the world is in for a reckoning."),
                L(Speaker.Zax, "Don't.... trust... him...").Glitchy().Do(() => { sp?.Burst(40, 0.9f); Mon("mon_zax")?.Glitch(2f); }),
                L(Speaker.Zax, "Rebooting systems... 1%... 2%...").Glitchy().Do(() => ZaxScreen("REBOOTING...\n<size=70%>1%... 2%...</size>")),
            }, () => done = true);
            while (!done) yield return null;
            GameState.Set(Flags.Talk1);
            busy = false;
            SetObjective("Reroute power in the Power Control Room.");
            Save("cp_obs");
            yield return new WaitForSeconds(6f);
            if (!GameState.Has(Flags.GuardKilled)) ZaxScreen(ZaxIdleText(), false);
        }

        private IEnumerator ZaxSecondContact()
        {
            busy = true;
            var sp = SparkEmitter.Get("spark_zax");
            ZaxScreen("<size=140%>Z.A.X.</size>\n<size=70%>VOICE LINK ACTIVE</size>");
            var lines = new List<DialogueLine>();
            if (GameState.Has(Flags.MedbayCut))
            {
                lines.Add(L(Speaker.Zax, "You cut the medical bay. I heard every monitor stop.").Glitchy());
                lines.Add(L(Speaker.Zax, "...I still need you. They would still want me to need you."));
            }
            lines.AddRange(new[]
            {
                L(Speaker.Player, "There's a guard at the checkpoint. He has the keycard, but he's frozen. He didn't even see me."),
                L(Speaker.Zax, "He's probably traumatized. Terrorized by the events that transpired while you were out."),
                L(Speaker.Zax, "God knows what that psycho AI was doing, or what it plans to do."),
                L(Speaker.Zax, "The guard likely won't help, but we don't need the keycard."),
                L(Speaker.Zax, "Don't go to the server room. You need to shut down the emergency protocol in the security room."),
                L(Speaker.Zax, "I'll give you this device. It will allow anyone to perform simple hacks.").Do(() =>
                {
                    AudioManager.Instance?.PlayAt(ProceduralAudio.Clunk, new Vector3(17.3f, 0.6f, 15f), 0.8f);
                    AudioManager.Instance?.Play2D(ProceduralAudio.Pickup, 0.7f);
                    HUD.Instance?.Toast("Received: HX-4 INTRUSION TOOL");
                }),
                L(Speaker.Zax, "I don't know exactly how it works. All I know is that you have to match the sequence the device gives you and... voila. Open sesame."),
                L(Speaker.Zax, "You hesitate before every door, you know. You did that before, too."),
                L(Speaker.DrF, "If that guard is not willing to help a fellow human get out of this nightmare, he's probably collaborating with that thing.").Wait(0.6f),
                L(Speaker.DrF, "And who could possibly gain from shutting down the security system other than that contrived abomination of human arrogance?"),
                L(Speaker.DrF, "Again, I implore you to think of the risk and the greater good."),
                L(Speaker.DrF, "If we don't stop that thing right here, all will be lost."),
                L(Speaker.DrF, "Just kill the guard and take the keycard."),
                L(Speaker.DrF, "Don't you have a family out there? Think about them."),
                L(Speaker.DrF, "Every second you allow that computer to exist is another second you're risking their lives."),
                L(Speaker.Zax, "Don't you dare do it...").Glitchy(),
                L(Speaker.Zax, "You're making a huge mistake...").Glitchy().Do(() => { sp?.Burst(50, 1f); Mon("mon_zax")?.Glitch(2.5f); PostFX.Instance?.Glitch(0.4f); }),
            });
            bool done = false;
            DM.Play(lines, () => done = true);
            while (!done) yield return null;
            GameState.Set(Flags.Talk2);
            GameState.Set(Flags.HasHack);
            UpdateInventory();
            busy = false;
            SetObjective("Disable the emergency protocol in Security Control.");
            Save("cp_obs");
            yield return new WaitForSeconds(3f);
            ZaxScreen(ZaxIdleText(), false);
        }

        // =====================================================================
        // Dr. F
        // =====================================================================

        private void OnDrFWindow()
        {
            if (GameState.Has(Flags.GuardKilled))
            {
                DM.Thought("The cell is empty. The door is standing open.", "Whatever held it in there... it's gone now.");
                return;
            }
            DialogueLine[] l;
            if (!GameState.Has(Flags.Talk1))
                l = new[] { L(Speaker.DrF, "...Is someone there? Please. Don't touch that computer.") };
            else if (GameState.Has(Flags.Talk2))
                l = new[] { L(Speaker.DrF, "The guard. The keycard. I shouldn't have to say it twice."), L(Speaker.DrF, "Think of your family.") };
            else if (GameState.Has(Flags.MedbayCut))
                l = new[] { L(Speaker.DrF, "It was necessary. You understand that, don't you?"), L(Speaker.DrF, "You did the difficult thing. That's what people like us do.") };
            else if (GameState.Has(Flags.RouteZax))
                l = new[] { L(Speaker.DrF, "You listened to it.", true), L(Speaker.DrF, "Fine. Crawl through the walls. See where it leads you.") };
            else
                l = new[] { L(Speaker.DrF, "Cut the power to the medical bay. I know how it sounds. It's the only way.") };
            DM.Play(l);
        }

        private static DialogueLine L(Speaker s, string t, bool glitch) => glitch ? new DialogueLine(s, t).Glitchy() : new DialogueLine(s, t);

        // =====================================================================
        // Power, items, vents
        // =====================================================================

        private void OnPowerPanel()
        {
            var pp = PowerPuzzle.Instance;
            if (pp == null) return;
            if (!GameState.Has(Flags.Talk1))
            {
                DM.Thought("Circuits, breakers, load figures... I have no idea what I'm supposed to do here. Not yet.");
                return;
            }
            if (pp.IsCommitted) { HUD.Instance?.Toast("ROUTING LOCKED BY FACILITY SYSTEM."); return; }
            pp.Open();
        }

        private void OnTakeCrank()
        {
            if (GameState.Has(Flags.HasTool)) return;
            GameState.Set(Flags.HasTool);
            SetRenderers(I("tool_crank")?.gameObject, false);
            AudioManager.Instance?.Play2D(ProceduralAudio.Pickup, 0.8f);
            HUD.Instance?.Toast("Picked up: HEX CRANK");
            UpdateInventory();
            if (!GameState.Has(Flags.VentOpen)) SetObjective("Open the ventilation shaft.");
        }

        private void OnVentPanel()
        {
            if (GameState.Has(Flags.VentOpen)) return;
            if (!GameState.Has(Flags.HasTool))
            {
                DM.Thought("Four hex bolts. I can't turn these by hand.", "There must be a tool somewhere in this room.");
                return;
            }
            StartCoroutine(OpenVent());
        }

        private IEnumerator OpenVent()
        {
            busy = true;
            InputGate.Cinematic = true;
            AudioManager.Instance?.PlayAt(ProceduralAudio.Ratchet, new Vector3(12f, 0.5f, 21.7f), 0.9f);
            yield return new WaitForSeconds(1.6f);
            HingedPanel.Get("vent_storage_grate")?.Open();
            AudioManager.Instance?.PlayAt(ProceduralAudio.MetalFall, new Vector3(12f, 0.5f, 21.5f), 0.6f, 1.2f);
            GameState.Set(Flags.VentOpen);
            UpdateInventory();
            InputGate.Cinematic = false;
            busy = false;
            if (!GameState.Has("fans_off"))
                DM.Thought("The fan blades in there are still spinning... I'll have to be quick.");
            SetObjective("Crawl through the ventilation shaft.");
            Save("cp_storage");
        }

        private void OnEgress()
        {
            GameState.Set(Flags.EgressOpen);
            SetLeverPulled();
            AudioManager.Instance?.PlayAt(ProceduralAudio.Clunk, new Vector3(1.75f, 1.2f, 14.3f), 1f);
            Door("door_security")?.Unlock();
            DM.Thought("Emergency release. The way back to the ward is open.");
            Save(GameState.Checkpoint);
        }

        // =====================================================================
        // Security
        // =====================================================================

        private void OnHackPanel()
        {
            if (GameState.Has(Flags.SecHacked)) return;
            if (!GameState.Has(Flags.HasHack))
            {
                DM.Thought("An encrypted lock. I'd need some way to bypass it.");
                return;
            }
            HackDevice.Instance.Open(() =>
            {
                GameState.Set(Flags.SecHacked);
                Door("door_secctrl")?.Unlock();
                AudioManager.Instance?.PlayAt(ProceduralAudio.Chime, new Vector3(-9.8f, 1.3f, 45.8f), 0.7f);
                SetObjective("Shut down the emergency protocol.");
                Save("cp_checkpoint");
            });
        }

        private void OnProtocol()
        {
            if (GameState.Has(Flags.ProtocolOff)) { HUD.Instance?.Toast("EMERGENCY PROTOCOL 7 - DISABLED."); return; }
            StartCoroutine(DisableProtocol());
        }

        private IEnumerator DisableProtocol()
        {
            busy = true;
            var m = Mon("mon_protocol");
            if (m != null) StartCoroutine(m.TypeText("EMERGENCY PROTOCOL 7\n\n> OVERRIDE ACCEPTED\n> RELEASING CHECKPOINT LOCKDOWN...\n> OPENING RESEARCH WING SHUTTER...", 50f));
            AudioManager.Instance?.Play2D(ProceduralAudio.Clunk, 0.8f);
            yield return new WaitForSeconds(2.2f);
            GameState.Set(Flags.ProtocolOff);
            SoundEmitter.Get("snd_alarm")?.Stop();
            FacilityLight.SetZone("alarm", LightState.Off);
            var sh = Door("door_shutter");
            if (sh != null) { sh.Unlock(); sh.ForceOpen(); }
            AudioManager.Instance?.PlayAt(ProceduralAudio.PowerDown, new Vector3(0, 3, 47), 0.7f, 1f, 30f);
            AudioManager.Instance?.PlayAt(ProceduralAudio.DoorOpen, new Vector3(0, 2, 54), 1f, 0.6f, 30f);
            var guard = Mannequin.Get("guard");
            if (guard != null && !GameState.Has(Flags.GuardKilled)) guard.SetPose(MannequinPose.SeatedCalm);
            m?.SetText("EMERGENCY PROTOCOL 7\n\nSTATUS: <color=#60E080>DISABLED</color>\nCHECKPOINT LOCKDOWN: RELEASED\nRESEARCH WING SHUTTER: OPEN");
            busy = false;
            yield return new WaitForSeconds(1f);
            DM.Thought("The alarm's finally stopped.", "Maybe now the guard will be able to hear me.");
            SetObjective(GameState.Has(Flags.GuardKilled) || GameState.Has(Flags.GuardSpared) ? "Reach the final control room." : "Decide what to do with the guard.");
            Save("cp_secctrl");
        }

        private void OnKeycard()
        {
            if (GameState.Has(Flags.ServerOpen)) return;
            if (!GameState.Has(Flags.HasKeycard))
            {
                HUD.Instance?.Toast("KEYCARD REQUIRED.");
                AudioManager.Instance?.PlayAt(ProceduralAudio.Denied, new Vector3(9.8f, 1.3f, 51.2f), 0.6f);
                return;
            }
            GameState.Set(Flags.ServerOpen);
            Door("door_server")?.Unlock();
            AudioManager.Instance?.PlayAt(ProceduralAudio.Chime, new Vector3(9.8f, 1.3f, 51.2f), 0.7f);
            Save(GameState.Checkpoint);
        }

        // =====================================================================
        // The guard - moral choice
        // =====================================================================

        private string GuardPrompt()
        {
            if (GameState.Has(Flags.GuardKilled)) return "";
            if (GameState.Has(Flags.GuardSpared)) return "Talk to the guard";
            return "Approach the guard";
        }

        private void OnGuard()
        {
            if (GameState.Has(Flags.GuardKilled)) return;
            if (GameState.Has(Flags.GuardSpared))
            {
                DM.Play(new[] { L(Speaker.Guard, "Go. Before I start doubting you too.") });
                return;
            }
            if (!GameState.Has(Flags.Talk2))
            {
                DM.Thought("He's rocking back and forth, clutching his head. I don't think he even knows I'm here.");
                return;
            }

            bool calm = GameState.Has(Flags.ProtocolOff);
            DM.ShowChoice(calm ? "The guard is breathing slowly now. He's watching you." : "The guard is rocking in his chair, clutching his head. The alarm is deafening.",
                new[] { calm ? "Reassure him." : "Try to talk to him.", "Take the keycard by force." },
                choice =>
                {
                    if (choice == 0)
                    {
                        if (calm) StartCoroutine(SpareGuard());
                        else DM.Play(new[]
                        {
                            L(Speaker.Guard, "...not real... not real... make it stop, make it stop..."),
                            L(Speaker.Thought, "The alarm is breaking him. If I shut the emergency protocol down, maybe he'll hear me."),
                        });
                    }
                    else
                    {
                        DM.Play(new[]
                        {
                            L(Speaker.Guard, "Please... don't hurt me."),
                            L(Speaker.Guard, "I didn't do anything."),
                        }, () => DM.ShowChoice("He's shaking. He won't even look at you.", new[] { "Do it.", "Step back." }, c2 =>
                        {
                            if (c2 == 0) StartCoroutine(KillGuard());
                            else DM.Thought("No. Not like this.");
                        }));
                    }
                });
        }

        private IEnumerator SpareGuard()
        {
            busy = true;
            bool done = false;
            DM.Play(new[]
            {
                L(Speaker.Guard, "Please... don't hurt me."),
                L(Speaker.Guard, "I didn't do anything."),
                L(Speaker.Player, "I'm not going to hurt you."),
                L(Speaker.Guard, "Something was wearing his face..."),
                L(Speaker.Guard, "It looked exactly like him."),
                L(Speaker.Guard, "I locked the doors. I thought I was protecting everyone."),
                L(Speaker.Guard, "I don't know who to trust anymore."),
                L(Speaker.Player, "Neither do I. But I'm not leaving anyone else behind."),
                L(Speaker.Guard, "...Here. The keycard. The server wing's through there.").Do(() =>
                {
                    HideGuardKeycard();
                    AudioManager.Instance?.Play2D(ProceduralAudio.Pickup, 0.8f);
                    HUD.Instance?.Toast("Received: SECURITY KEYCARD");
                }),
                L(Speaker.Guard, "If you see Ferdinand... the one in the coat... don't let him get close to you."),
            }, () => done = true);
            while (!done) yield return null;
            GameState.Set(Flags.GuardSpared);
            GameState.Set(Flags.HasKeycard);
            var g = Mannequin.Get("guard");
            if (g != null) { g.SetPose(MannequinPose.SeatedCalm); g.lookAtPlayer = true; }
            SecurityCamera.Get("cam_follow")?.StopFollowing();
            UpdateInventory();
            busy = false;
            SetObjective("Reach the final control room.");
            Save("cp_checkpoint");
        }

        private IEnumerator KillGuard()
        {
            busy = true;
            InputGate.Cinematic = true;
            var p = PlayerController.Instance;
            var guard = Mannequin.Get("guard");
            AudioManager.Instance?.StopMusic(0.2f);

            // short push toward him
            if (p != null && guard != null)
            {
                Vector3 to = guard.transform.position + Vector3.up * 1.0f - p.CamPivot.position;
                float yaw = Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg;
                float pitch = -Mathf.Asin(Mathf.Clamp(to.normalized.y, -1, 1)) * Mathf.Rad2Deg;
                float y0 = p.Yaw, p0 = p.Pitch;
                for (float t = 0; t < 0.6f; t += Time.deltaTime)
                {
                    float k = Mathf.SmoothStep(0, 1, t / 0.6f);
                    p.SetLook(Mathf.LerpAngle(y0, yaw, k), Mathf.Lerp(p0, pitch, k));
                    yield return null;
                }
            }
            yield return AudioManager.Instance.DuckTo(0f, 0.25f);
            yield return HUD.Instance.Fade(1f, 0.35f);
            AudioManager.Instance?.Play2D(ProceduralAudio.Impact, 1f, 0.85f, SoundCategory.Voice);
            p?.Shake(0.05f, 0.3f);
            yield return new WaitForSeconds(1.8f);

            GameState.Set(Flags.GuardKilled);
            GameState.Set(Flags.HasKeycard);
            if (guard != null) { guard.SetPose(MannequinPose.SeatedDead); guard.lookAtPlayer = false; }
            HideGuardKeycard();
            SecurityCamera.Get("cam_follow")?.StopFollowing();
            FacilityLight.Aggression = 1f;
            ShowPerson("drf_cell", false);
            Door("door_cell")?.SetOpenImmediate(true);
            PostFX.Instance?.SetSaturation(-45f);
            PostFX.Instance?.SetBaseChroma(0.14f);
            UpdateInventory();

            AudioManager.Instance?.Play2D(ProceduralAudio.Tinnitus, 0.6f, 1f, SoundCategory.Voice);
            StartCoroutine(AudioManager.Instance.DuckTo(1f, 4f));
            yield return HUD.Instance.Fade(0f, 2.5f);
            HUD.Instance?.Toast("Obtained: SECURITY KEYCARD");
            InputGate.Cinematic = false;
            busy = false;
            Save("cp_checkpoint");

            // ZAX dies screaming; Dr. F is very calm
            var sp = SparkEmitter.Get("spark_zax");
            yield return new WaitForSeconds(2f);
            PostFX.Instance?.Glitch(0.7f);
            AudioManager.Instance?.Play2D(ProceduralAudio.Glitch, 0.5f);
            DM.Play(new[]
            {
                L(Speaker.Zax, "What have you done... what have you DONE...").Glitchy().Auto(2.5f),
                L(Speaker.Zax, "He was holding the- the lock- he was the only-").Glitchy().Auto(2f).Do(() =>
                {
                    sp?.Burst(90, 1f);
                    SetZaxScreens(false, null);
                    FacilityLight.SetZone("zax", LightState.Off);
                    if (sp != null) sp.idleRate = 4f;
                }),
                L(Speaker.DrF, "(intercom) There. Was that so hard?").Wait(1.5f).Auto(3f),
                L(Speaker.DrF, "(intercom) Come to the final control room. I'll be waiting for you.").Auto(3.5f),
            }, null, false);
            SetObjective("Reach the final control room.");
        }
    }
}
