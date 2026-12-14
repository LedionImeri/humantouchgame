using UnityEngine;

namespace HumanTouch
{
    public static partial class FacilityBuilder
    {
        /*  FACILITY MAP (metres, +Z = north)
         *
         *   Final Control (x -8..8, z 90..104) -- window --> Core chamber (z 104..124)
         *        | elevator west (x -11..-8, z 95.5..98.5)
         *   Lab Corridor (x -2.5..2.5, z 54..90)  [bulkhead door at z 76]
         *        |  east at z 64 <- Passage P2 (x 2.5..11, z 63..65) <- P1 (x 11..13, z 60..65) <- Server room
         *   Security Checkpoint (x -10..10, z 40..54)
         *        west: Security Control (x -20..-10, z 42..52)   east: Server room (x 10..22, z 44..60)
         *   Main Corridor (x -2.5..2.5, z 14..40), 6 m tall  <- vent exits east wall at z 30
         *   Medical Bay (x -8..8, z 0..14)
         *        west: hall (x -14..-8, z 3..5.5) -> Power room (x -24..-14, z -2..10)
         *        east: Observation (x 8..18, z 8.5..16) -> Storage B north (x 9..15, z 16..22) -> vent
         *              Dr. F's cell (x 12..18, z 4..8.5) south of observation
         */

        private static void DefinePortals()
        {
            P(0, 14, false, 2.0f, 2.6f);           // medbay -> corridor (security door)
            P(8, 11, true, 2.2f, 2.6f);            // medbay -> observation (open doorway)
            P(-8, 4.25f, true, 1.8f, 2.4f);        // medbay -> power hall
            P(-14, 4.25f, true, 1.8f, 2.4f);       // power hall -> power room
            P(12, 16, false, 1.4f, 2.3f);          // observation -> storage B
            P(13.4f, 8.5f, false, 1.2f, 2.2f);     // observation -> cell (locked)
            P(16.2f, 8.5f, false, 2.6f, 2.15f, 1.0f); // cell observation window
            P(12, 22, false, 1.0f, 0.95f, 0.05f);  // storage vent mouth
            P(2.5f, 30, true, 1.0f, 0.95f, 0.05f); // corridor vent mouth
            P(0, 40, false, 5.0f, 4.4f);           // corridor -> checkpoint
            P(-10, 47, true, 1.6f, 2.4f);          // checkpoint -> security control
            P(10, 50, true, 1.6f, 2.4f);           // checkpoint -> server room
            P(0, 54, false, 3.0f, 3.2f);           // checkpoint -> lab corridor (shutter)
            P(12, 60, false, 1.4f, 2.4f);          // server -> P1
            P(11, 64, true, 1.8f, 2.6f);           // P1 -> P2
            P(2.5f, 64, true, 1.8f, 2.6f);         // P2 -> lab corridor
            P(-2.5f, 73, true, 6f, 2.7f, 1.0f);    // lab A window
            P(2.5f, 79, true, 5f, 2.7f, 1.0f);     // lab B window
            P(0, 90, false, 2.0f, 2.6f);           // lab corridor -> final control
            P(0, 104, false, 10f, 3.8f, 1.0f);     // final control -> core window
            P(-8, 97, true, 1.6f, 2.4f);           // final -> elevator
            // decorative fake doors along the main corridor
            for (int i = 0; i < 4; i++)
            {
                P(-2.5f, 18 + i * 6, true, 1.2f, 2.3f);
                P(2.5f, 21 + i * 6, true, 1.2f, 2.3f);
            }
        }

        private static void BuildRooms()
        {
            Room("MedBay", -8, 8, 0, 14, 3.6f, M.WallWhite, M.Floor, M.Ceiling);
            Room("Observation", 8, 18, 8.5f, 16, 3.2f, M.WallDark, M.FloorDark, M.Ceiling);
            Room("Cell", 12, 18, 4, 8.5f, 3.0f, M.ConcreteDark, M.FloorDark, M.ConcreteDark);
            Room("StorageB", 9, 15, 16, 22, 3.0f, M.WallWhite, M.Floor, M.Ceiling);
            Room("PowerHall", -14, -8, 3, 5.5f, 2.8f, M.Concrete, M.FloorDark, M.Concrete);
            Room("PowerRoom", -24, -14, -2, 10, 4.6f, M.Concrete, M.FloorDark, M.ConcreteDark);
            Room("MainCorridor", -2.5f, 2.5f, 14, 40, 6.0f, M.WallWhite, M.Floor, M.Ceiling);
            Room("Checkpoint", -10, 10, 40, 54, 4.4f, M.WallWhite, M.Floor, M.Ceiling);
            Room("SecurityControl", -20, -10, 42, 52, 3.2f, M.WallDark, M.FloorDark, M.Ceiling);
            Room("ServerRoom", 10, 22, 44, 60, 4.0f, M.WallNavy, M.FloorDark, M.WallNavy);
            Room("PassageP1", 11, 13, 60, 65, 2.8f, M.WallNavy, M.FloorDark, M.WallNavy);
            Room("PassageP2", 2.5f, 11, 63, 65, 2.8f, M.WallNavy, M.FloorDark, M.WallNavy);
            Room("LabCorridor", -2.5f, 2.5f, 54, 90, 4.0f, M.Concrete, M.FloorDark, M.ConcreteDark);
            Room("LabA", -10, -2.5f, 66, 80, 4.0f, M.WallWhite, M.Floor, M.Ceiling);
            Room("LabB", 2.5f, 10, 72, 86, 4.0f, M.WallWhite, M.Floor, M.Ceiling);
            Room("FinalControl", -8, 8, 90, 104, 5.0f, M.WallWhite, M.Floor, M.Ceiling);
            Room("CoreChamber", -14, 14, 104, 124, 12f, M.ConcreteDark, M.ConcreteDark, M.ConcreteDark, false);
            Room("Elevator", -11, -8, 95.5f, 98.5f, 2.8f, M.Metal, M.Grate, M.Metal, false);

            // frames for the open doorways
            var frames = Group("Frames");
            Frame(frames, 8, 11, true, 2.2f, 2.6f);
            Frame(frames, -8, 4.25f, true, 1.8f, 2.4f);
            Frame(frames, -14, 4.25f, true, 1.8f, 2.4f);
            Frame(frames, 12, 60, false, 1.4f, 2.4f);
            Frame(frames, 11, 64, true, 1.8f, 2.6f);
            Frame(frames, 2.5f, 64, true, 1.8f, 2.6f);
            Frame(frames, 16.2f, 8.5f, false, 2.6f, 2.15f, 1.0f);
            Frame(frames, -2.5f, 73, true, 6f, 2.7f, 1.0f);
            Frame(frames, 2.5f, 79, true, 5f, 2.7f, 1.0f);
            Frame(frames, 0, 104, false, 10f, 3.8f, 1.0f);

            // glass panes
            var glass = Group("Glass");
            Box("CellWindow", glass, new Vector3(16.2f, 1.575f, 8.5f), new Vector3(2.6f, 1.15f, 0.04f), M.Glass);
            Box("LabAWindow", glass, new Vector3(-2.5f, 1.85f, 73), new Vector3(0.04f, 1.7f, 6f), M.Glass);
            Box("LabBWindow", glass, new Vector3(2.5f, 1.85f, 79), new Vector3(0.04f, 1.7f, 5f), M.Glass);
            Box("CoreWindow", glass, new Vector3(0, 2.4f, 104), new Vector3(10f, 2.8f, 0.04f), M.Glass);
        }

        private static void BuildDoors()
        {
            var sec = Door("door_security", "Security door", 0, 14, false, 2.0f, 2.6f, true, "No power to the security door. The lock is electronic.");
            var storage = Door("door_storage", "Storage B", 12, 16, false, 1.4f, 2.3f, true, "STORAGE B - the latch has no power.");
            Door("door_cell", "Isolation Room 2", 13.4f, 8.5f, false, 1.2f, 2.2f, true, "ISOLATION ROOM 2 - sealed. Heavy magnetic locks.", M.MetalDark);
            Door("door_secctrl", "Security Control", -10, 47, true, 1.6f, 2.4f, true, "SECURITY CONTROL - emergency protocol lock. The panel beside it might be bypassed.");
            Door("door_server", "Server Wing", 10, 50, true, 1.6f, 2.4f, true, "SERVER WING - keycard required.", M.MetalDark);
            Door("door_shutter", "Lockdown shutter", 0, 54, false, 3.0f, 3.2f, true, "LOCKDOWN SHUTTER - held by the emergency protocol.", M.Hazard, true);
            Door("door_final", "Final Control", 0, 90, false, 2.0f, 2.6f, true, "FINAL CONTROL", M.MetalDark);
            Door("door_elevator", "Surface elevator", -8, 97, true, 1.6f, 2.4f, true, "SURFACE ACCESS - facility lockdown in effect.", M.Metal);

            // decorative locked office doors along the corridor
            for (int i = 0; i < 4; i++)
            {
                Door("", "Office 4-1" + (i * 2 + 1).ToString("00"), -2.5f, 18 + i * 6, true, 1.2f, 2.3f, true, "Locked. No response from the reader.");
                Door("", "Office 4-1" + (i * 2 + 2).ToString("00"), 2.5f, 21 + i * 6, true, 1.2f, 2.3f, true, "Locked. Someone scratched the reader screen.");
            }

            // storage door and security door start locked; unlocked by story
            sec.autoOpen = true;
            storage.autoOpen = true;
        }

        // =====================================================================
        // Spawns, triggers, player
        // =====================================================================

        private static void Spawn(Transform g, string id, Vector3 pos, float yaw)
        {
            var go = new GameObject(id);
            go.transform.SetParent(g, false);
            go.transform.localPosition = pos;
            go.transform.localRotation = Quaternion.Euler(0, yaw, 0);
            go.AddComponent<SpawnPoint>().id = id;
        }

        private static void Trigger(Transform g, string id, Vector3 center, Vector3 size, bool once = true)
        {
            var go = new GameObject("Trigger_" + id);
            go.transform.SetParent(g, false);
            go.transform.localPosition = center;
            var t = go.AddComponent<TriggerZone>();
            t.id = id;
            t.size = size;
            t.once = once;
        }

        private static void BuildSpawnsAndTriggers()
        {
            var s = Group("Spawns");
            Spawn(s, "cp_medbay", new Vector3(-4.6f, 0, 2.6f), 90);
            Spawn(s, "cp_obs", new Vector3(10.2f, 0, 11.5f), 90);
            Spawn(s, "cp_power", new Vector3(-18f, 0, 4.25f), -90);
            Spawn(s, "cp_storage", new Vector3(12f, 0, 18.5f), 0);
            Spawn(s, "cp_corridor", new Vector3(0, 0, 31f), 0);
            Spawn(s, "cp_checkpoint", new Vector3(0, 0, 43f), 0);
            Spawn(s, "cp_secctrl", new Vector3(-13f, 0, 47f), -90);
            Spawn(s, "cp_lab", new Vector3(0, 0, 57f), 0);
            Spawn(s, "drf_final_pos", new Vector3(0, 0, 102.6f), 0);
            Spawn(s, "player_final_door", new Vector3(0, 0, 88.6f), 0);
            Spawn(s, "exterior_start", new Vector3(0, 0, 602f), 0);
            Spawn(s, "guard_kill_pos", new Vector3(3.9f, 0, 45f), 90);

            var t = Group("Triggers");
            Trigger(t, "trig_obs", new Vector3(13, 1.5f, 12.2f), new Vector3(9.4f, 3, 7));
            Trigger(t, "trig_medbay", new Vector3(0, 1.5f, 7), new Vector3(15, 3, 13), false);
            Trigger(t, "trig_power", new Vector3(-19, 1.5f, 4), new Vector3(9.5f, 3, 11.5f), false);
            Trigger(t, "trig_vent_end", new Vector3(3.6f, 0.5f, 30), new Vector3(1.6f, 1.4f, 1.4f));
            Trigger(t, "trig_corridor_light", new Vector3(0, 1.5f, 34f), new Vector3(5, 3, 1.5f), false);
            Trigger(t, "trig_silhouette", new Vector3(0, 1.5f, 31.8f), new Vector3(5, 3, 3), false);
            Trigger(t, "trig_pa", new Vector3(0, 1.5f, 37.2f), new Vector3(5, 3, 1.5f), false);
            Trigger(t, "trig_checkpoint", new Vector3(0, 1.5f, 42.5f), new Vector3(19, 3, 4), false);
            Trigger(t, "trig_lab", new Vector3(0, 1.5f, 61f), new Vector3(5, 3, 12));
            Trigger(t, "trig_slam", new Vector3(0, 1.5f, 79f), new Vector3(5, 3, 2));
            Trigger(t, "trig_final", new Vector3(0, 1.5f, 87.5f), new Vector3(5, 3, 4), false);
            Trigger(t, "trig_final_room", new Vector3(0, 1.5f, 95), new Vector3(15, 3, 9), false);
            Trigger(t, "trig_elevator", new Vector3(-9.5f, 1.2f, 97), new Vector3(2.6f, 2.4f, 2.6f), false);
        }

        private static void BuildPlayerAndCameras()
        {
            var p = new GameObject("HT_Player");
            p.transform.SetParent(R, false);
            p.transform.localPosition = new Vector3(-4.6f, 0, 2.6f);
            p.transform.localRotation = Quaternion.Euler(0, 90, 0);
            p.AddComponent<CharacterController>();
            var camGo = new GameObject("PlayerCamera");
            camGo.transform.SetParent(p.transform, false);
            camGo.transform.localPosition = new Vector3(0, 1.63f, 0);
            var cam = camGo.AddComponent<Camera>();
            cam.nearClipPlane = 0.05f;
            cam.farClipPlane = 300f;
            cam.fieldOfView = 68f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.02f, 0.022f, 0.025f);
            camGo.AddComponent<AudioListener>().enabled = false;
            camGo.AddComponent<PlayerInteractor>();
            p.AddComponent<PlayerController>();

            var mc = new GameObject("HT_MenuCamera");
            mc.transform.SetParent(R, false);
            mc.transform.localPosition = new Vector3(6.6f, 2.5f, 0.8f);
            mc.transform.localRotation = Quaternion.LookRotation(new Vector3(-4.5f, 0.9f, 9f) - new Vector3(6.6f, 2.5f, 0.8f));
            var mcam = mc.AddComponent<Camera>();
            mcam.fieldOfView = 55f;
            mcam.clearFlags = CameraClearFlags.SolidColor;
            mcam.backgroundColor = new Color(0.02f, 0.022f, 0.025f);
            mcam.farClipPlane = 120f;
            mc.AddComponent<AudioListener>();
            mc.AddComponent<MenuCameraDrift>();
        }
    }
}
