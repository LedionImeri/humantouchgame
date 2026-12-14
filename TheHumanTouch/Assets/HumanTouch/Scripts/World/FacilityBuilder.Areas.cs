using TMPro;
using UnityEngine;

namespace HumanTouch
{
    public static partial class FacilityBuilder
    {
        private static readonly Color SignInk = new Color(0.12f, 0.13f, 0.14f);
        private static readonly Color SignPale = new Color(0.86f, 0.86f, 0.84f);
        private static readonly Color SignRed = new Color(0.62f, 0.1f, 0.08f);
        private static readonly Color SignNavy = new Color(0.1f, 0.13f, 0.2f);

        private static void Strip(Transform g, Vector3 a, Vector3 b, float width, Material mat)
        {
            Vector3 mid = (a + b) * 0.5f; mid.y = 0.004f;
            bool alongX = Mathf.Abs(b.x - a.x) > Mathf.Abs(b.z - a.z);
            float len = alongX ? Mathf.Abs(b.x - a.x) : Mathf.Abs(b.z - a.z);
            Box("FloorMark", g, mid, alongX ? new Vector3(len, 0.008f, width) : new Vector3(width, 0.008f, len), mat, false);
        }

        private static GameObject InteractBox(Transform parent, string id, string prompt, Vector3 center, Vector3 size)
        {
            var go = new GameObject("Interact_" + id);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = center;
            var c = go.AddComponent<BoxCollider>();
            c.size = size;
            c.isTrigger = true;
            Interact(go, id, prompt);
            return go;
        }

        // =====================================================================
        // MEDICAL BAY
        // =====================================================================
        private static void BuildMedbay()
        {
            var g = Group("Area_MedBay");
            Bed(g, new Vector3(-6.7f, 0, 2.6f), 90, false, "pm_player", true);
            Bed(g, new Vector3(-6.7f, 0, 6.4f), 90, true, "pm_1");
            Bed(g, new Vector3(-6.7f, 0, 10.2f), 90, true, "pm_2");
            Bed(g, new Vector3(6.7f, 0, 2.6f), -90, true, "pm_3");
            Bed(g, new Vector3(6.7f, 0, 6.4f), -90, true, "pm_4");

            // curtains
            foreach (float z in new[] { 4.5f, 8.3f })
            {
                Box("Rail", g, new Vector3(-6.4f, 2.35f, z), new Vector3(2.8f, 0.03f, 0.03f), M.Metal, false);
                Box("Curtain", g, new Vector3(-6.9f, 1.3f, z), new Vector3(1.6f, 1.9f, 0.03f), M.Curtain, false);
                Box("Rail", g, new Vector3(6.4f, 2.35f, z), new Vector3(2.8f, 0.03f, 0.03f), M.Metal, false);
                Box("Curtain", g, new Vector3(6.6f, 1.3f, z), new Vector3(1.2f, 1.9f, 0.03f), M.Curtain, false);
            }

            // lights
            foreach (float x in new[] { -3f, 3f })
                foreach (float z in new[] { 2.5f, 7f, 11.5f })
                    Fixture(g, "medbay", new Vector3(x, 3.52f, z), 3.6f, 2.0f, 7.5f, (x > 0 && Mathf.Approximately(z, 7f)) ? 0.12f : 0f);

            // nurse station
            Desk(g, new Vector3(0, 0, 1.6f), 180, 1.8f);
            Chair(g, new Vector3(0, 0, 0.85f), 0);
            var mon = Monitor(g, "mon_medbay", new Vector3(0, 0.89f, 1.75f), 0, 0.55f, 0.36f,
                "BLACKWALL MED-NET\nWARD 4  //  5 OCCUPIED\n\nPATIENT 07 - UNIDENTIFIED\nSTATUS: <color=#E05050>CONSCIOUS?</color>", new Color(0.55f, 0.82f, 0.9f), 0.026f);
            Interact(mon.gameObject, "medbay_terminal", "Read terminal");
            Paper(g, "doc_chart", "Read patient chart", new Vector3(0.6f, 0.765f, 1.45f), 15, true);

            // cabinets
            for (int i = 0; i < 3; i++)
            {
                Box("Cabinet", g, new Vector3(4.2f + i * 0.95f, 1.0f, 0.5f), new Vector3(0.9f, 2.0f, 0.55f), M.Furniture);
                Box("CabGlass", g, new Vector3(4.2f + i * 0.95f, 1.35f, 0.22f), new Vector3(0.7f, 0.9f, 0.01f), M.Glass, false);
            }
            Box("Sink", g, new Vector3(-3.5f, 0.85f, 0.45f), new Vector3(1.0f, 0.15f, 0.5f), M.Metal);
            Box("SinkBase", g, new Vector3(-3.5f, 0.4f, 0.45f), new Vector3(1.0f, 0.8f, 0.5f), M.Furniture);
            Box("Mirror", g, new Vector3(-3.5f, 1.7f, 0.22f), new Vector3(0.7f, 0.8f, 0.02f), M.Lit("Mirror", new Color(0.7f, 0.75f, 0.78f), 0.95f, 0.9f), false);

            // empty wheelchair facing the wall
            var wc = Place("Wheelchair", g, new Vector3(-1.8f, 0, 13.1f), 0);
            Box("Seat", wc, new Vector3(0, 0.5f, 0), new Vector3(0.48f, 0.05f, 0.45f), M.Trim);
            Box("Back", wc, new Vector3(0, 0.8f, -0.22f), new Vector3(0.48f, 0.55f, 0.04f), M.Trim, false);
            Cyl("WheelL", wc, new Vector3(-0.3f, 0.32f, -0.05f), 0.62f, 0.04f, M.MetalDark, false, new Vector3(0, 0, 90));
            Cyl("WheelR", wc, new Vector3(0.3f, 0.32f, -0.05f), 0.62f, 0.04f, M.MetalDark, false, new Vector3(0, 0, 90));
            Cyl("CasterL", wc, new Vector3(-0.2f, 0.08f, 0.25f), 0.14f, 0.03f, M.MetalDark, false, new Vector3(0, 0, 90));
            Cyl("CasterR", wc, new Vector3(0.2f, 0.08f, 0.25f), 0.14f, 0.03f, M.MetalDark, false, new Vector3(0, 0, 90));
            var wcc = wc.gameObject.AddComponent<BoxCollider>();
            wcc.center = new Vector3(0, 0.5f, 0); wcc.size = new Vector3(0.7f, 1f, 0.7f);
            Interact(wc.gameObject, "wheelchair", "Look at the wheelchair");

            // bolted vent (flavour, the "closed ventilation shaft")
            var vent = Box("BoltedVent", g, new Vector3(4.5f, 2.55f, 0.22f), new Vector3(0.9f, 0.55f, 0.04f), M.Grate);
            Interact(vent, "vent_bolted", "Inspect ventilation grate");

            // signage
            Text("WardTitle", g, new Vector3(-0.5f, 2.75f, 0.21f), Vector3.forward, "MEDICAL BAY 4", 0.32f, new Color(0.2f, 0.22f, 0.24f), 6f, TextAlignmentOptions.Center, FontStyles.Bold).characterSpacing = 18f;
            Plate(g, new Vector3(0, 3.0f, 13.79f), Vector3.back, "SECURITY DOOR  //  WING ACCESS", 0.11f, 3.4f, SignRed, SignPale);
            Plate(g, new Vector3(7.79f, 2.95f, 11f), Vector3.left, "OBSERVATION 4-A", 0.1f, 2.4f, SignNavy, SignPale);
            Plate(g, new Vector3(-7.79f, 2.75f, 4.25f), Vector3.right, "SUBSTATION 4-B", 0.1f, 2.2f, SignInk, SignPale);
            Poster(g, "poster_slogan", new Vector3(-7.78f, 1.6f, 8.3f), Vector3.right, "ADVANCING INTELLIGENCE.\nPRESERVING HUMANITY.", "Every patient at Blackwall is in the care of the most advanced assistive intelligence ever built.", Palette.PaleBlue);

            // floor markings
            Strip(g, new Vector3(0, 0, 3.2f), new Vector3(0, 0, 11f), 0.08f, M.Lit("MarkBlue", Palette.PaleBlue * 0.8f, 0.4f));
            Strip(g, new Vector3(0, 0, 11f), new Vector3(7.8f, 0, 11f), 0.08f, M.Lit("MarkBlue", Palette.PaleBlue * 0.8f, 0.4f));
            Strip(g, new Vector3(0.5f, 0, 11.5f), new Vector3(0.5f, 0, 13.8f), 0.08f, M.Lit("MarkRed", SignRed, 0.4f));
            Strip(g, new Vector3(-0.5f, 0, 11.5f), new Vector3(-0.5f, 0, 13.8f), 0.08f, M.Lit("MarkRed", SignRed, 0.4f));

            Sound(g, "snd_medbay", new Vector3(0, 3, 7), LoopSound.Vent, 0.12f, 14f);
            ReverbZone(g, new Vector3(0, 1.5f, 7), 4, 12, AudioReverbPreset.Room);
        }

        // =====================================================================
        // OBSERVATION ROOM + DR. F's CELL
        // =====================================================================
        private static void BuildObservation()
        {
            var g = Group("Area_Observation");

            // ZAX station against the north wall
            Desk(g, new Vector3(15.6f, 0, 15.35f), 0, 2.1f);
            var zax = Monitor(g, "mon_zax", new Vector3(15.6f, 0.9f, 15.5f), 0, 0.9f, 0.62f,
                "", Palette.PaleBlue, 0.045f, true, true);
            zax.startOn = false;
            Interact(zax.gameObject, "zax_terminal", "Use terminal");
            var z2 = Monitor(g, "mon_zax2", new Vector3(14.75f, 0.9f, 15.45f), 22, 0.45f, 0.32f, "CORE LINK\n<size=70%>SYNC: 51%\nSIGNATURES: 2</size>", Palette.PaleBlue, 0.04f);
            z2.startOn = false;
            var z3 = Monitor(g, "mon_zax3", new Vector3(16.45f, 0.9f, 15.45f), -22, 0.45f, 0.32f, "Z.A.X.\n<size=70%>ZONAL ASSISTIVE\nEXECUTIVE</size>", Palette.PaleBlue, 0.04f);
            z3.startOn = false;
            Box("Tower", g, new Vector3(17.35f, 0.65f, 15.25f), new Vector3(0.45f, 1.3f, 0.75f), M.MetalDark);
            for (int i = 0; i < 4; i++)
                Box("TowerLED", g, new Vector3(17.12f, 0.4f + i * 0.25f, 14.87f), new Vector3(0.03f, 0.03f, 0.01f), M.BlueGlow, false).AddComponent<Blinker>().rate = 1.3f + i;
            for (int i = 0; i < 5; i++)
                Box("Cable", g, new Vector3(14.6f + i * 0.35f, 0.01f, 14.3f - i * 0.15f), new Vector3(0.04f, 0.02f, 1.6f + i * 0.3f), M.Black, false).transform.localRotation = Quaternion.Euler(0, 10 + i * 9, 0);
            Sparks(g, "spark_zax", new Vector3(15.6f, 1.25f, 15.42f));
            Sound(g, "snd_zax_fans", new Vector3(17.3f, 0.8f, 15.2f), LoopSound.Server, 0.12f, 6f);
            var zaxLight = PointLight("ZaxGlow", g, new Vector3(15.6f, 1.6f, 14.3f), new Color(0.45f, 0.7f, 1f), 1.4f, 6f);
            var zaxFl = zaxLight.gameObject.AddComponent<FacilityLight>();
            zaxFl.zone = "zax";
            zaxFl.lightSource = zaxLight;
            zaxFl.normalColor = new Color(0.45f, 0.7f, 1f);
            zaxFl.normalIntensity = 1.4f;
            zaxFl.hum = false;
            zaxFl.state = LightState.Off;
            zaxFl.flickerChance = 0.08f;

            // ceiling fixtures (one dead, one flickering)
            Fixture(g, "obs", new Vector3(11f, 3.12f, 12.2f), 3.2f, 1.3f, 6f, 0.3f);
            var dead = Fixture(g, "obs_broken", new Vector3(15f, 3.12f, 11.5f), 3.2f, 1.3f, 6f);
            dead.state = LightState.Off;

            // researcher's desk
            Desk(g, new Vector3(10f, 0, 15.3f), 0, 1.4f);
            Chair(g, new Vector3(10.2f, 0, 14.5f), 160);
            Paper(g, "doc_memo", "Read memo", new Vector3(9.7f, 0.765f, 15.25f), -8);
            var cup = Cyl("Coffee", g, new Vector3(10.45f, 0.82f, 15.1f), 0.08f, 0.11f, M.Paper, true);
            Interact(cup, "coffee", "Look at the coffee cup");
            var photo = Place("Photo", g, new Vector3(10.55f, 0.76f, 15.45f), 200);
            Box("Frame", photo, new Vector3(0, 0.1f, 0), new Vector3(0.2f, 0.16f, 0.02f), M.Trim).transform.localRotation = Quaternion.Euler(-12, 0, 0);
            var pq = Prim(PrimitiveType.Quad, "Picture", photo, new Vector3(0, 0.1f, -0.013f), new Vector3(0.17f, 0.13f, 1), M.Photo, false, new Vector3(-12, 0, 0));
            var pc = photo.gameObject.AddComponent<BoxCollider>();
            pc.center = new Vector3(0, 0.1f, 0); pc.size = new Vector3(0.3f, 0.25f, 0.15f);
            Interact(photo.gameObject, "photo", "Look at the photograph");
            var email = Monitor(g, "mon_email", new Vector3(10.0f, 0.9f, 15.55f), 0, 0.5f, 0.34f,
                "TO: board@blackwall\nSUBJ: ZAX must be shut down\n\nI am asking one final time. It is not\nmisunderstanding us. It is learning\nwhich of us to agree with. If the board\nwill not act, I will link in myself and", new Color(0.8f, 0.82f, 0.85f), 0.022f);
            Interact(email.gameObject, "doc_email", "Read unsent email");

            Plate(g, new Vector3(17.79f, 2.5f, 12.2f), Vector3.left, "OBSERVATION 4-A", 0.12f, 2.6f, SignNavy, SignPale);
            Poster(g, "poster_human", new Vector3(17.78f, 1.55f, 10.2f), Vector3.left, "HUMAN JUDGMENT\nCANNOT BE\nAUTOMATED.", "Report any assistive-system behaviour that feels 'too helpful' to your supervisor.", SignRed);
            Plate(g, new Vector3(12f, 2.62f, 15.79f), Vector3.back, "STORAGE B", 0.1f, 1.6f, SignInk, SignPale);
            Plate(g, new Vector3(13.4f, 2.45f, 8.71f), Vector3.forward, "ISOLATION 2", 0.09f, 1.4f, SignRed, SignPale);

            // intercom + window interaction
            Box("Intercom", g, new Vector3(14.75f, 1.35f, 8.72f), new Vector3(0.18f, 0.28f, 0.04f), M.MetalDark, false);
            Box("IntercomGrille", g, new Vector3(14.75f, 1.38f, 8.745f), new Vector3(0.12f, 0.12f, 0.01f), M.Grate, false);
            InteractBox(g, "drf_window", "Speak through the glass", new Vector3(16.2f, 1.55f, 8.85f), new Vector3(2.6f, 1.2f, 0.3f));

            // the cell
            var c = Group("Area_Cell");
            var cellLight = PointLight("CellLight", c, new Vector3(16f, 2.6f, 5.2f), new Color(0.75f, 0.2f, 0.15f), 0.9f, 5f);
            var cfl = cellLight.gameObject.AddComponent<FacilityLight>();
            cfl.zone = "cell"; cfl.lightSource = cellLight; cfl.normalColor = new Color(0.75f, 0.2f, 0.15f); cfl.normalIntensity = 0.9f; cfl.hum = false; cfl.flickerChance = 0.05f;
            Box("Cot", c, new Vector3(13.2f, 0.25f, 5.2f), new Vector3(0.8f, 0.5f, 1.9f), M.MetalDark);
            Chair(c, new Vector3(17.2f, 0, 4.7f), -30, true);
            var drf = Person(c, "drf_cell", new Vector3(16.2f, 0, 6.1f), 0, M.Coat, M.Trousers, false, 1.04f);
            drf.lookAtPlayer = true;
            drf.lookRange = 9f;

            ReverbZone(g, new Vector3(13, 1.5f, 12), 3, 9, AudioReverbPreset.Room);
        }

        // =====================================================================
        // STORAGE B
        // =====================================================================
        private static void BuildStorage()
        {
            var g = Group("Area_StorageB");
            Shelf(g, new Vector3(9.5f, 0, 18.0f), 90);
            Shelf(g, new Vector3(9.5f, 0, 20.3f), 90);
            Shelf(g, new Vector3(14.5f, 0, 18.6f), 90, 1.8f, false);
            Desk(g, new Vector3(12.4f, 0, 17.0f), 0, 1.4f);
            Chair(g, new Vector3(11.6f, 0, 16.7f), 40, true);
            Paper(g, "doc_maint", "Read maintenance note", new Vector3(12.6f, 0.765f, 17.0f), 20);
            Fixture(g, "storage", new Vector3(12f, 2.92f, 18f), 3.0f, 1.6f, 6f, 0.05f);
            Fixture(g, "storage", new Vector3(12f, 2.92f, 20.6f), 3.0f, 1.6f, 6f);

            // the crank on the east shelf
            var crank = Place("HexCrank", g, new Vector3(14.45f, 0.77f, 18.2f), 0);
            Cyl("Shaft", crank, new Vector3(0, 0.03f, 0), 0.035f, 0.42f, M.Metal, false, new Vector3(90, 0, 0));
            Cyl("Handle", crank, new Vector3(0, 0.03f, 0.2f), 0.04f, 0.26f, M.Red, false, new Vector3(0, 0, 90));
            Box("Hex", crank, new Vector3(0, 0.03f, -0.22f), new Vector3(0.06f, 0.06f, 0.05f), M.MetalDark, false);
            var cc = crank.gameObject.AddComponent<BoxCollider>();
            cc.size = new Vector3(0.4f, 0.2f, 0.6f); cc.center = new Vector3(0, 0.05f, 0); cc.isTrigger = true;
            Interact(crank.gameObject, "tool_crank", "Take hex crank");
            Text("CrankLabel", g, new Vector3(14.24f, 0.72f, 18.2f), Vector3.left, "MAINT. TOOLS", 0.04f, new Color(0.3f, 0.3f, 0.3f), 0.6f);

            // vent cover (hinged at the top edge, swings into the room)
            var hinge = Group("VentCoverHinge", g);
            hinge.localPosition = new Vector3(12f, 0.95f, 21.77f);
            var grate = Box("Grate", hinge, new Vector3(0, -0.45f, 0), new Vector3(1.0f, 0.9f, 0.04f), M.Grate);
            foreach (var p in new[] { new Vector3(-0.44f, -0.06f, -0.03f), new Vector3(0.44f, -0.06f, -0.03f), new Vector3(-0.44f, -0.84f, -0.03f), new Vector3(0.44f, -0.84f, -0.03f) })
                Cyl("Bolt", hinge, p, 0.04f, 0.02f, M.Metal, false, new Vector3(90, 0, 0));
            var hp = hinge.gameObject.AddComponent<HingedPanel>();
            hp.id = "vent_storage_grate";
            hp.openEuler = new Vector3(100, 0, 0);
            Interact(grate, "vent_panel", "Inspect vent cover");
            Plate(g, new Vector3(12f, 1.35f, 21.79f), Vector3.back, "AHU-3 ACCESS", 0.06f, 0.9f, SignInk, SignPale);
        }

        // =====================================================================
        // POWER CONTROL ROOM
        // =====================================================================
        private static void BuildPower()
        {
            var g = Group("Area_Power");
            Fixture(g, "hall", new Vector3(-11f, 2.72f, 4.25f), 2.8f, 1.4f, 5f, 0.04f, false);

            // routing console on the west wall
            var console = Place("RoutingConsole", g, new Vector3(-23.35f, 0, 4.25f), 0);
            Box("Body", console, new Vector3(0, 0.55f, 0), new Vector3(0.7f, 1.1f, 2.4f), M.MetalDark);
            Box("Desk", console, new Vector3(0.15f, 1.12f, 0), new Vector3(0.9f, 0.05f, 2.4f), M.Trim);
            for (int i = 0; i < 6; i++)
                Box("Switch", console, new Vector3(0.45f, 1.17f, -0.9f + i * 0.36f), new Vector3(0.08f, 0.06f, 0.14f), i == 0 ? M.Red : M.Metal, false);
            var pmon = Monitor(console, "mon_power", new Vector3(-0.05f, 1.2f, 0), -90, 1.5f, 0.6f,
                "SUBSTATION 4-B  //  POWER ROUTING\n\nGENERATOR OUTPUT: 5 MW\nLOAD: 5 MW  <color=#E0A050>[AT CAPACITY]</color>\n\n> AWAITING OPERATOR", new Color(0.92f, 0.7f, 0.4f), 0.045f, false, true);
            var pcol = console.gameObject.AddComponent<BoxCollider>();
            pcol.center = new Vector3(0.1f, 1.1f, 0); pcol.size = new Vector3(1.0f, 1.2f, 2.4f);
            Interact(console.gameObject, "power_panel", "Use power routing console");

            // generator
            var gen = Place("Generator", g, new Vector3(-19f, 0, -0.4f), 0);
            Box("Plinth", gen, new Vector3(0, 0.15f, 0), new Vector3(5.4f, 0.3f, 2.6f), M.Hazard);
            Box("Body", gen, new Vector3(0, 1.3f, 0), new Vector3(4.6f, 2.0f, 2.0f), M.MetalDark);
            for (int i = 0; i < 3; i++)
            {
                Cyl("Turbine", gen, new Vector3(-1.5f + i * 1.5f, 2.6f, 0), 0.9f, 0.6f, M.Metal);
                Pipe(gen, new Vector3(-1.5f + i * 1.5f, 2.9f, 0), new Vector3(-1.5f + i * 1.5f, 4.6f, 0), 0.22f, M.Metal);
            }
            Box("Gauge", gen, new Vector3(0, 1.4f, 1.01f), new Vector3(0.9f, 0.5f, 0.02f), M.Emissive("GaugeAmber", new Color(0.9f, 0.6f, 0.25f), 1.2f), false);
            Text("GenLabel", gen, new Vector3(0, 1.95f, 1.02f), Vector3.forward, "GEN-4  //  5 MW", 0.12f, SignPale, 3f, TextAlignmentOptions.Center, FontStyles.Bold);
            Sparks(g, "spark_power", new Vector3(-17.2f, 2.2f, 0.65f), 3f);
            Sound(g, "snd_generator", new Vector3(-19f, 1.5f, -0.4f), LoopSound.Server, 0.35f, 16f);

            // breaker cabinets along the north wall
            for (int i = 0; i < 6; i++)
            {
                Box("Breaker", g, new Vector3(-23f + i * 1.4f, 1.1f, 9.45f), new Vector3(1.2f, 2.2f, 0.5f), M.Furniture);
                Box("BreakerHandle", g, new Vector3(-22.6f + i * 1.4f, 1.2f, 9.18f), new Vector3(0.05f, 0.3f, 0.05f), M.Black, false);
                Text("BreakerNo", g, new Vector3(-23f + i * 1.4f, 2.0f, 9.19f), Vector3.back, "CB-" + (i + 1).ToString("00"), 0.07f, SignInk, 1f);
            }
            CableTray(g, new Vector3(-19, 0, 0.8f), new Vector3(-19, 0, 9), 4.0f);
            CableTray(g, new Vector3(-23.4f, 0, 4.25f), new Vector3(-19, 0, 4.25f), 4.0f);
            Pipe(g, new Vector3(-23.7f, 3.8f, -1.8f), new Vector3(-23.7f, 3.8f, 9.8f), 0.18f, M.Metal);
            Pipe(g, new Vector3(-23.7f, 3.5f, -1.8f), new Vector3(-23.7f, 3.5f, 9.8f), 0.12f, M.Red);
            Strip(g, new Vector3(-22f, 0, 1.4f), new Vector3(-16f, 0, 1.4f), 0.25f, M.Hazard);

            foreach (float z in new[] { 1f, 5f, 8.6f })
                Fixture(g, "power", new Vector3(-19f, 4.0f, z), 4.6f, 2.0f, 8f, z > 7 ? 0.08f : 0f, false, new Color(1f, 0.88f, 0.72f));

            Plate(g, new Vector3(-19f, 3.3f, 9.79f), Vector3.back, "SUBSTATION 4-B", 0.2f, 4f, SignInk, SignPale);
            Plate(g, new Vector3(-14.21f, 2.0f, 1.0f), Vector3.left, "DANGER\nHIGH VOLTAGE", 0.1f, 1.2f, new Color(0.7f, 0.55f, 0.2f), SignInk, 0.5f);
            var table = Place("Table", g, new Vector3(-21f, 0, 8.1f), 0);
            Box("Top", table, new Vector3(0, 0.9f, 0), new Vector3(1.0f, 0.04f, 0.6f), M.Metal);
            Box("Leg", table, new Vector3(0, 0.45f, 0), new Vector3(0.9f, 0.9f, 0.5f), M.MetalDark, false);
            Paper(g, "doc_incident", "Read incident report", new Vector3(-21f, 0.93f, 8.1f), 10, true);
            ReverbZone(g, new Vector3(-19, 2, 4), 4, 14, AudioReverbPreset.Hangar);
        }

        // =====================================================================
        // MAIN CORRIDOR
        // =====================================================================
        private static void BuildCorridor()
        {
            var g = Group("Area_Corridor");
            for (int i = 0; i < 6; i++)
            {
                float z = 16f + i * 4.4f;
                var fl = Fixture(g, "corridor", new Vector3(0, 4.6f, z), 6.0f, 2.4f, 8.5f, i == 4 ? 0.06f : 0f);
                if (i == 3) fl.id = "light_behind";
            }
            Strip(g, new Vector3(-1.6f, 0, 14.2f), new Vector3(-1.6f, 0, 40f), 0.06f, M.Lit("MarkBlue", Palette.PaleBlue * 0.8f, 0.4f));
            Strip(g, new Vector3(1.6f, 0, 14.2f), new Vector3(1.6f, 0, 40f), 0.06f, M.Lit("MarkBlue", Palette.PaleBlue * 0.8f, 0.4f));

            for (int i = 0; i < 4; i++)
            {
                Plate(g, new Vector3(-2.29f, 2.62f, 18 + i * 6), Vector3.right, "4-1" + (i * 2 + 1).ToString("00"), 0.08f, 0.7f, SignInk, SignPale);
                Plate(g, new Vector3(2.29f, 2.62f, 21 + i * 6), Vector3.left, "4-1" + (i * 2 + 2).ToString("00"), 0.08f, 0.7f, SignInk, SignPale);
            }
            Text("CorridorTitle", g, new Vector3(-2.28f, 4.3f, 27f), Vector3.right, "MAIN CORRIDOR  //  SUBLEVEL 4", 0.42f, new Color(0.25f, 0.27f, 0.3f), 14f, TextAlignmentOptions.Center, FontStyles.Bold).characterSpacing = 16f;
            Plate(g, new Vector3(0, 3.4f, 37.5f), Vector3.back, "SECURITY CHECKPOINT  >>", 0.14f, 3.6f, SignNavy, SignPale);
            Box("SignHanger", g, new Vector3(0, 4.7f, 37.5f), new Vector3(0.02f, 2.4f, 0.02f), M.Black, false);
            Poster(g, "", new Vector3(2.29f, 1.7f, 36f), Vector3.left, "YOU ARE\nOUR MOST VALUABLE\nINSTRUMENT.", "Blackwall Laboratories - Advancing Intelligence. Preserving Humanity.", Palette.PaleBlue);
            Poster(g, "", new Vector3(-2.29f, 1.7f, 21f), Vector3.right, "ASSISTIVE SYSTEMS\nARE HERE\nTO HELP.", "If ZAX asks you a question, answer honestly. It is learning from you.", Palette.MutedGreen);

            // chair facing a blank wall
            Chair(g, new Vector3(-1.75f, 0, 33.3f), -90);
            InteractBox(g, "chair_wall", "Look at the chair", new Vector3(-1.75f, 0.6f, 33.3f), new Vector3(0.7f, 1.2f, 0.7f));

            // broken clock
            var clock = Place("Clock", g, new Vector3(2.27f, 2.7f, 24.2f), -90);
            Cyl("Face", clock, Vector3.zero, 0.42f, 0.04f, M.Paper, true, new Vector3(90, 0, 0));
            Cyl("Rim", clock, new Vector3(0, 0, 0.01f), 0.46f, 0.03f, M.Trim, false, new Vector3(90, 0, 0));
            var ct = Text("Time", clock, new Vector3(0, 0, -0.03f), Vector3.back, "03:17", 0.09f, SignInk, 0.4f, TextAlignmentOptions.Center, FontStyles.Bold);
            ct.transform.localRotation = Quaternion.identity;
            Box("Crack", clock, new Vector3(0.05f, 0.04f, -0.025f), new Vector3(0.3f, 0.01f, 0.005f), M.Black, false).transform.localRotation = Quaternion.Euler(0, 0, 35);
            Interact(clock.gameObject, "clock", "Look at the clock");

            // emergency egress lever beside the security door (corridor side)
            var lever = Place("EgressLever", g, new Vector3(1.75f, 1.15f, 14.25f), 180);
            Box("Housing", lever, Vector3.zero, new Vector3(0.3f, 0.45f, 0.1f), M.Lit("Green", new Color(0.25f, 0.5f, 0.3f), 0.3f));
            var handle = Box("Handle", lever, new Vector3(0, 0.05f, -0.1f), new Vector3(0.06f, 0.3f, 0.06f), M.Hazard, false);
            handle.name = "LeverHandle";
            Text("LeverLabel", lever, new Vector3(0, 0.32f, -0.06f), Vector3.back, "EMERGENCY EGRESS", 0.035f, SignPale, 0.5f).transform.localRotation = Quaternion.identity;
            Interact(lever.gameObject, "egress_lever", "Pull emergency egress lever");

            Pipe(g, new Vector3(-2.2f, 5.2f, 14.2f), new Vector3(-2.2f, 5.2f, 40f), 0.2f, M.Metal);
            Pipe(g, new Vector3(-2.2f, 5.5f, 14.2f), new Vector3(-2.2f, 5.5f, 40f), 0.12f, M.Metal);
            Duct(g, new Vector3(1.6f, 0, 14.2f), new Vector3(1.6f, 0, 40f), 5.5f, 0.8f);

            // silhouette at the far end (hidden until its moment)
            var sil = Person(g, "silhouette", new Vector3(0.6f, 0, 44.5f), 180, M.Black, M.Black, false, 1.08f);
            sil.GetComponent<Collider>().enabled = false;

            Sound(g, "snd_corridor_a", new Vector3(0, 4, 20), LoopSound.Vent, 0.12f, 12f);
            Sound(g, "snd_corridor_b", new Vector3(0, 4, 34), LoopSound.Vent, 0.12f, 12f);
            ReverbZone(g, new Vector3(0, 2, 27), 6, 18, AudioReverbPreset.Hallway);
        }

        // =====================================================================
        // VENT SHAFT
        // =====================================================================
        private static void BuildVent()
        {
            var g = Group("Area_Vent");
            float th = 0.05f;
            // duct A: storage north wall -> junction
            Box("A_Floor", g, new Vector3(12f, -th * 0.5f, 26.3f), new Vector3(1.1f, th, 8.6f), M.Grate);
            Box("A_Ceil", g, new Vector3(12f, 1.0f + th * 0.5f, 26.3f), new Vector3(1.2f, th, 8.6f), M.Metal);
            Box("A_West", g, new Vector3(11.45f - th * 0.5f, 0.5f, 25.72f), new Vector3(th, 1.05f, 7.45f), M.Metal);
            Box("A_East", g, new Vector3(12.55f + th * 0.5f, 0.5f, 26.3f), new Vector3(th, 1.05f, 8.6f), M.Metal);
            Box("A_End", g, new Vector3(12f, 0.5f, 30.55f + th * 0.5f), new Vector3(1.2f, 1.05f, th), M.Metal);
            // duct B: junction -> corridor east wall
            Box("B_Floor", g, new Vector3(7.5f, -th * 0.5f, 30f), new Vector3(10.1f, th, 1.1f), M.Grate);
            Box("B_Ceil", g, new Vector3(7.5f, 1.0f + th * 0.5f, 30f), new Vector3(10.1f, th, 1.2f), M.Metal);
            Box("B_South", g, new Vector3(6.97f, 0.5f, 29.45f - th * 0.5f), new Vector3(8.95f, 1.05f, th), M.Metal);
            Box("B_North", g, new Vector3(7.55f, 0.5f, 30.55f + th * 0.5f), new Vector3(10.1f, 1.05f, th), M.Metal);
            Text("VentLabel", g, new Vector3(12.52f, 0.6f, 24f), Vector3.left, "AHU-3  //  DO NOT ENTER WHILE FANS RUN", 0.05f, new Color(0.7f, 0.25f, 0.2f), 2f);
            Text("VentArrow", g, new Vector3(7f, 0.6f, 30.52f), Vector3.back, "<<  CORRIDOR 4-MAIN", 0.05f, new Color(0.35f, 0.4f, 0.42f), 2f);

            // fan in the junction ceiling
            var fanHolder = Group("Fan", g);
            fanHolder.localPosition = new Vector3(12f, 0.97f, 30f);
            for (int i = 0; i < 4; i++)
                Box("Blade", fanHolder, Vector3.zero, new Vector3(0.9f, 0.01f, 0.12f), M.MetalDark, false).transform.localRotation = Quaternion.Euler(0, i * 45, 0);
            var sp = fanHolder.gameObject.AddComponent<Spinner>();
            sp.speed = 900f;
            fanHolder.gameObject.name = "HT_VentFan";
            Sound(g, "snd_vent_fan", new Vector3(12f, 0.8f, 30f), LoopSound.Vent, 0.3f, 7f);

            var l1 = PointLight("VentLight", g, new Vector3(12f, 0.85f, 25f), new Color(0.6f, 0.75f, 0.85f), 0.5f, 3.5f);
            var l2 = PointLight("VentLight", g, new Vector3(6f, 0.85f, 30f), new Color(0.6f, 0.75f, 0.85f), 0.5f, 3.5f);

            var za = new GameObject("CrawlZone_A"); za.transform.SetParent(g, false);
            za.transform.localPosition = new Vector3(12f, 0.6f, 26.1f);
            za.AddComponent<CrawlZone>().size = new Vector3(1.3f, 1.4f, 10.0f);
            var zb = new GameObject("CrawlZone_B"); zb.transform.SetParent(g, false);
            zb.transform.localPosition = new Vector3(7.3f, 0.6f, 30f);
            zb.AddComponent<CrawlZone>().size = new Vector3(11.0f, 1.4f, 1.3f);

            // corridor-side grate (screwed from inside; falls out when you reach it)
            var hinge = Group("CorridorGrateHinge", g);
            hinge.localPosition = new Vector3(2.27f, 0.95f, 30f);
            var grate = Box("Grate", hinge, new Vector3(0, -0.45f, 0), new Vector3(0.04f, 0.9f, 1.0f), M.Grate);
            var hp = hinge.gameObject.AddComponent<HingedPanel>();
            hp.id = "vent_corridor_grate";
            hp.openEuler = new Vector3(0, 0, -100);
            Interact(grate, "vent_corridor", "Inspect vent grate");
        }

        // =====================================================================
        // SECURITY CHECKPOINT
        // =====================================================================
        private static void BuildCheckpoint()
        {
            var g = Group("Area_Checkpoint");
            foreach (var p in new[] { new Vector3(-5, 4.3f, 44), new Vector3(5, 4.3f, 44), new Vector3(-5, 4.3f, 50), new Vector3(5, 4.3f, 50) })
                Fixture(g, "checkpoint", p, 4.4f, 1.7f, 8f, 0.03f, false);

            // guard booth
            var b = Group("Booth", g);
            Box("WallS", b, new Vector3(5f, 0.55f, 43f), new Vector3(4f, 1.1f, 0.12f), M.WallDark);
            Box("WallN", b, new Vector3(5f, 0.55f, 47.5f), new Vector3(4f, 1.1f, 0.12f), M.WallDark);
            Box("WallE", b, new Vector3(7f, 0.55f, 45.25f), new Vector3(0.12f, 1.1f, 4.5f), M.WallDark);
            Box("WallW1", b, new Vector3(3f, 0.55f, 43.65f), new Vector3(0.12f, 1.1f, 1.3f), M.WallDark);
            Box("WallW2", b, new Vector3(3f, 0.55f, 46.9f), new Vector3(0.12f, 1.1f, 1.2f), M.WallDark);
            Box("Ledge", b, new Vector3(2.85f, 1.12f, 46.9f), new Vector3(0.4f, 0.04f, 1.2f), M.Trim);
            Box("GlassS", b, new Vector3(5f, 1.75f, 43f), new Vector3(4f, 1.3f, 0.03f), M.Glass);
            Box("GlassN", b, new Vector3(5f, 1.75f, 47.5f), new Vector3(4f, 1.3f, 0.03f), M.Glass);
            Box("GlassE", b, new Vector3(7f, 1.75f, 45.25f), new Vector3(0.03f, 1.3f, 4.5f), M.Glass);
            Box("GlassW1", b, new Vector3(3f, 1.75f, 43.65f), new Vector3(0.03f, 1.3f, 1.3f), M.Glass);
            Box("GlassW2", b, new Vector3(3f, 1.75f, 46.9f), new Vector3(0.03f, 1.3f, 1.2f), M.Glass);
            Box("Roof", b, new Vector3(5f, 2.45f, 45.25f), new Vector3(4.2f, 0.1f, 4.7f), M.Trim);
            Box("BoothDesk", b, new Vector3(6.4f, 0.75f, 45.25f), new Vector3(0.9f, 0.05f, 3.6f), M.Desk);
            for (int i = 0; i < 3; i++)
                Monitor(b, "mon_booth" + i, new Vector3(6.65f, 0.9f, 44.0f + i * 1.25f), -90, 0.42f, 0.3f, "CAM 0" + (i + 1) + "\n<size=70%>SIGNAL LOST</size>", new Color(0.7f, 0.75f, 0.8f), 0.04f);
            Plate(b, new Vector3(5f, 2.65f, 42.93f), Vector3.back, "SECURITY", 0.12f, 1.8f, SignNavy, SignPale);
            var boothLight = PointLight("BoothLight", b, new Vector3(5f, 2.2f, 45.25f), new Color(0.85f, 0.9f, 1f), 0.9f, 4f);
            var bfl = boothLight.gameObject.AddComponent<FacilityLight>();
            bfl.zone = "checkpoint"; bfl.lightSource = boothLight; bfl.normalIntensity = 0.9f; bfl.flickerChance = 0.1f; bfl.hum = false;

            Chair(b, new Vector3(4.55f, 0, 45.3f), -90);
            var guard = Person(b, "guard", new Vector3(4.55f, 0, 45.3f), -90, M.Uniform, M.Trousers, true);
            guard.pose = MannequinPose.SeatedPanic;
            Interact(guard.gameObject, "guard", "Approach the guard");
            Box("Keycard", guard.hips, new Vector3(0.2f, 0.05f, 0.1f), new Vector3(0.08f, 0.11f, 0.01f), M.Lit("KeycardRed", new Color(0.7f, 0.15f, 0.1f), 0.5f), false).name = "HT_GuardKeycard";

            Paper(g, "doc_security", "Read security bulletin", new Vector3(2.85f, 1.145f, 46.9f), -90, true);
            var note = Box("NoteVoice", g, new Vector3(2.98f, 1.62f, 43.7f), new Vector3(0.01f, 0.14f, 0.14f), M.Lit("Sticky", new Color(0.9f, 0.85f, 0.55f), 0.1f));
            note.transform.localRotation = Quaternion.Euler(4, 0, 0);
            Text("NoteText", g, new Vector3(2.97f, 1.62f, 43.7f), Vector3.left, "don't trust\nthe voice", 0.022f, new Color(0.2f, 0.15f, 0.4f), 0.13f, TextAlignmentOptions.Center, FontStyles.Italic);
            Interact(note, "note_voice", "Read the note");

            // cameras and alarm beacons
            SecCamera(g, "cam_follow", new Vector3(-3.2f, 3.9f, 40.25f), Vector3.forward);
            SecCamera(g, "cam_static", new Vector3(9.75f, 3.7f, 52.5f), Vector3.left);
            foreach (var p in new[] { new Vector3(-9.7f, 3.9f, 43f), new Vector3(9.7f, 3.9f, 43f), new Vector3(-9.7f, 3.9f, 51f), new Vector3(9.7f, 3.9f, 51f) })
                Beacon(g, "alarm", p);
            Sound(g, "snd_alarm", new Vector3(0, 3.8f, 47f), LoopSound.Alarm, 0.16f, 22f);

            // signage
            Text("CheckpointTitle", g, new Vector3(0, 3.95f, 53.79f), Vector3.back, "SECURITY CHECKPOINT", 0.34f, new Color(0.25f, 0.27f, 0.3f), 10f, TextAlignmentOptions.Center, FontStyles.Bold).characterSpacing = 16f;
            Plate(g, new Vector3(0, 3.45f, 53.79f), Vector3.back, "RESEARCH WING  //  RESTRICTED", 0.1f, 3.2f, SignRed, SignPale);
            Plate(g, new Vector3(-9.79f, 2.8f, 47f), Vector3.right, "SECURITY CONTROL", 0.1f, 2.2f, SignNavy, SignPale);
            Plate(g, new Vector3(9.79f, 2.8f, 50f), Vector3.left, "SERVER WING  //  KEYCARD", 0.1f, 2.6f, SignNavy, SignPale);
            Strip(g, new Vector3(-1.6f, 0, 53.4f), new Vector3(1.6f, 0, 53.4f), 0.3f, M.Hazard);
            Strip(g, new Vector3(-9.8f, 0, 41f), new Vector3(9.8f, 0, 41f), 0.06f, M.Lit("MarkRed", SignRed, 0.4f));
            Poster(g, "", new Vector3(-9.78f, 1.7f, 51f), Vector3.right, "SEE SOMETHING?\nSAY NOTHING.", "Discretion is a Blackwall value. Incidents are handled internally.", SignRed);

            // hack panel by Security Control, keycard reader by the server wing
            var hack = Place("HackPanel", g, new Vector3(-9.76f, 1.3f, 45.8f), 90);
            Box("Body", hack, Vector3.zero, new Vector3(0.25f, 0.35f, 0.06f), M.MetalDark);
            Box("Screen", hack, new Vector3(0, 0.06f, -0.035f), new Vector3(0.18f, 0.1f, 0.01f), M.RedGlow, false);
            Interact(hack.gameObject, "hack_panel", "Inspect lock panel");
            var reader = Place("KeycardReader", g, new Vector3(9.76f, 1.3f, 51.2f), -90);
            Box("Body", reader, Vector3.zero, new Vector3(0.16f, 0.25f, 0.05f), M.MetalDark);
            Box("Slot", reader, new Vector3(0, -0.04f, -0.03f), new Vector3(0.1f, 0.01f, 0.01f), M.Black, false);
            Box("Light", reader, new Vector3(0, 0.07f, -0.03f), new Vector3(0.05f, 0.02f, 0.01f), M.RedGlow, false);
            Interact(reader.gameObject, "keycard_reader", "Use keycard reader");

            for (int i = 0; i < 4; i++)
                Cyl("Bollard", g, new Vector3(-6f + i * 4f, 0.45f, 52.2f), 0.18f, 0.9f, M.Hazard, true);

            ReverbZone(g, new Vector3(0, 2, 47), 6, 16, AudioReverbPreset.Hallway);
        }

        // =====================================================================
        // SECURITY CONTROL
        // =====================================================================
        private static void BuildSecurityControl()
        {
            var g = Group("Area_SecurityControl");
            string[] cams = { "CAM 01 // MED BAY 4", "CAM 02 // OBS 4-A", "CAM 03 // ISOLATION 2", "CAM 04 // MAIN CORR.", "CAM 05 // CHECKPOINT", "CAM 06 // FINAL CTRL" };
            for (int i = 0; i < 6; i++)
            {
                int row = i / 3, col = i % 3;
                string body = i == 2 ? "\n<size=70%>NO SIGNAL\n...\nSUBJECT STANDING</size>" : "\n<size=70%>RECORDING</size>";
                Monitor(g, "mon_cctv" + i, new Vector3(-19.75f, 1.25f + row * 0.62f, 45.6f + col * 0.95f), -90, 0.85f, 0.52f, cams[i] + body, new Color(0.65f, 0.72f, 0.78f), 0.04f, false);
            }
            Desk(g, new Vector3(-18.9f, 0, 46.55f), -90, 3.0f);
            Chair(g, new Vector3(-18.1f, 0, 46.2f), -70);
            Chair(g, new Vector3(-18.0f, 0, 47.4f), -110);
            Paper(g, "doc_seclog", "Read security log", new Vector3(-18.9f, 0.765f, 47.6f), -80);

            var term = Place("ProtocolTerminal", g, new Vector3(-15f, 0, 51.45f), 0);
            Box("Body", term, new Vector3(0, 0.55f, 0), new Vector3(1.6f, 1.1f, 0.7f), M.MetalDark);
            Box("Top", term, new Vector3(0, 1.12f, -0.1f), new Vector3(1.6f, 0.05f, 0.9f), M.Trim);
            Cyl("RedButton", term, new Vector3(0.5f, 1.17f, -0.35f), 0.16f, 0.06f, M.RedGlow);
            Box("ButtonGuard", term, new Vector3(0.5f, 1.2f, -0.35f), new Vector3(0.24f, 0.01f, 0.24f), M.Glass, false);
            var pm = Monitor(term, "mon_protocol", new Vector3(-0.2f, 1.18f, 0.12f), 0, 0.9f, 0.55f,
                "EMERGENCY PROTOCOL 7\n\nSTATUS: <color=#FF5040>ACTIVE</color>\nCHECKPOINT LOCKDOWN: ENGAGED\nRESEARCH WING SHUTTER: SEALED\n\n> AUTHORISED OVERRIDE REQUIRED", new Color(0.95f, 0.4f, 0.32f), 0.04f, false, true);
            var tc = term.gameObject.AddComponent<BoxCollider>();
            tc.center = new Vector3(0, 0.9f, 0); tc.size = new Vector3(1.6f, 1.8f, 0.9f);
            Interact(term.gameObject, "protocol_terminal", "Use emergency protocol terminal");

            Fixture(g, "secctrl", new Vector3(-15f, 3.12f, 45f), 3.2f, 1.5f, 6.5f, 0.03f);
            Fixture(g, "secctrl", new Vector3(-15f, 3.12f, 49.5f), 3.2f, 1.5f, 6.5f);
            Plate(g, new Vector3(-10.21f, 2.7f, 49.5f), Vector3.left, "SECURITY CONTROL", 0.1f, 2.2f, SignNavy, SignPale);
            Sound(g, "snd_secctrl", new Vector3(-19f, 1.5f, 47f), LoopSound.Server, 0.1f, 8f);
        }

        // =====================================================================
        // SERVER ROOM
        // =====================================================================
        private static void BuildServer()
        {
            var g = Group("Area_Server");
            for (int i = 0; i < 8; i++)
            {
                ServerRack(g, new Vector3(14.6f, 0, 46.2f + i * 1.05f), -90);
                ServerRack(g, new Vector3(18.2f, 0, 46.2f + i * 1.05f), 90);
            }
            foreach (float z in new[] { 46.5f, 51.5f, 56.5f })
                Fixture(g, "server", new Vector3(16.4f, 3.92f, z), 4.0f, 1.4f, 7f, 0.02f, true, new Color(0.55f, 0.7f, 1f));
            Sound(g, "snd_server_a", new Vector3(16.4f, 1.5f, 48f), LoopSound.Server, 0.3f, 12f);
            Sound(g, "snd_server_b", new Vector3(16.4f, 1.5f, 56f), LoopSound.Server, 0.3f, 12f);
            Plate(g, new Vector3(21.79f, 2.8f, 52f), Vector3.left, "Z.A.X. CORE CLUSTER  //  NODES 01-16", 0.12f, 4.5f, SignNavy, SignPale);
            var t = Place("ServerTable", g, new Vector3(11.2f, 0, 57.5f), 0);
            Box("Top", t, new Vector3(0, 0.9f, 0), new Vector3(0.8f, 0.04f, 1.2f), M.Metal);
            Box("Leg", t, new Vector3(0, 0.45f, 0), new Vector3(0.7f, 0.9f, 1.1f), M.MetalDark, false);
            Paper(g, "doc_server", "Read printout", new Vector3(11.2f, 0.93f, 57.5f), 80);
            Fixture(g, "server", new Vector3(12f, 2.72f, 62.5f), 2.8f, 1.0f, 5f, 0.05f, true, new Color(0.55f, 0.7f, 1f));
            Fixture(g, "server", new Vector3(7f, 2.72f, 64f), 2.8f, 1.0f, 5f, 0.05f, false, new Color(0.55f, 0.7f, 1f));
            ReverbZone(g, new Vector3(16, 2, 52), 4, 12, AudioReverbPreset.Room);
        }

        // =====================================================================
        // LAB CORRIDOR + LABS
        // =====================================================================
        private static void BuildLab()
        {
            var g = Group("Area_Lab");
            for (int i = 0; i < 7; i++)
                Fixture(g, "lab", new Vector3(0, 3.85f, 56.5f + i * 5f), 4.0f, 1.5f, 6.5f, i == 3 ? 0.15f : 0.03f, true, new Color(0.95f, 0.35f, 0.28f));

            // bulkhead across the corridor at z = 76
            var bw = Group("Bulkhead", g);
            Box("WallL", bw, new Vector3(-1.75f, 2f, 76f), new Vector3(1.5f, 4f, 0.3f), M.ConcreteDark);
            Box("WallR", bw, new Vector3(1.75f, 2f, 76f), new Vector3(1.5f, 4f, 0.3f), M.ConcreteDark);
            Box("Lintel", bw, new Vector3(0, 3.3f, 76f), new Vector3(2f, 1.4f, 0.3f), M.ConcreteDark);
            var bulk = Door("door_bulkhead", "Bulkhead", 0, 76, false, 2.0f, 2.6f, false, "", M.MetalDark);
            Plate(g, new Vector3(0, 3.0f, 75.84f), Vector3.back, "BULKHEAD 4-R", 0.09f, 1.6f, SignInk, SignPale);

            Text("LabTitle", g, new Vector3(-2.29f, 3.2f, 59f), Vector3.right, "RESEARCH WING  //  RESTRICTED", 0.3f, new Color(0.55f, 0.18f, 0.15f), 8f, TextAlignmentOptions.Center, FontStyles.Bold).characterSpacing = 14f;
            Plate(g, new Vector3(2.29f, 2.4f, 58.5f), Vector3.left, "COGNITIVE HAZARD\nDO NOT LINGER", 0.1f, 1.8f, SignRed, SignPale, 0.5f);
            Plate(g, new Vector3(0, 3.1f, 86f), Vector3.back, "FINAL CONTROL  >>", 0.14f, 2.8f, SignRed, SignPale);
            Plate(g, new Vector3(2.29f, 2.9f, 64f), Vector3.left, "<< SERVER ACCESS", 0.09f, 1.8f, SignNavy, SignPale);
            Poster(g, "", new Vector3(2.29f, 1.7f, 69.5f), Vector3.left, "IT IS NOT\nYOUR JOB\nTO UNDERSTAND.", "Leave interpretation to the systems designed for it.", SignRed);

            // procedure kiosk and transcript
            var kiosk = Place("Kiosk", g, new Vector3(-2.0f, 0, 62f), 0);
            Box("Stand", kiosk, new Vector3(0, 0.55f, 0), new Vector3(0.35f, 1.1f, 0.35f), M.MetalDark);
            Monitor(kiosk, "mon_lab", new Vector3(0.18f, 1.15f, 0), -90, 0.5f, 0.38f, "PROCEDURE LOG\n<size=70%>NL-SUITE B\nSESSION 1 OF 1</size>", new Color(0.92f, 0.5f, 0.4f), 0.04f, false, true);
            var kc = kiosk.gameObject.AddComponent<BoxCollider>();
            kc.center = new Vector3(0.1f, 1.0f, 0); kc.size = new Vector3(0.6f, 1.6f, 0.6f);
            Interact(kiosk.gameObject, "doc_procedure", "Read procedure log");
            var tbl = Place("Table", g, new Vector3(1.9f, 0, 71f), 0);
            Box("Top", tbl, new Vector3(0, 0.9f, 0), new Vector3(0.6f, 0.04f, 1.0f), M.Metal);
            Box("Leg", tbl, new Vector3(0, 0.45f, 0), new Vector3(0.5f, 0.9f, 0.9f), M.MetalDark, false);
            Paper(g, "doc_transcript", "Read transcript", new Vector3(1.9f, 0.93f, 71f), -90, true);

            // PA speaker boxes
            foreach (float z in new[] { 60f, 82f })
                Box("Speaker", g, new Vector3(-2.27f, 3.4f, z), new Vector3(0.06f, 0.4f, 0.3f), M.Grate, false);

            // Lab A - alignment test lab
            var a = Group("LabA", g);
            Fixture(a, "labA", new Vector3(-6.2f, 3.9f, 70f), 4.0f, 1.0f, 6f, 0.2f);
            Fixture(a, "labA", new Vector3(-6.2f, 3.9f, 76f), 4.0f, 1.0f, 6f);
            for (int i = 0; i < 3; i++)
            {
                Cyl("Tank", a, new Vector3(-8.6f, 1.1f, 68.5f + i * 2.2f), 1.0f, 2.2f, M.Glass, true);
                Cyl("Fluid", a, new Vector3(-8.6f, 0.8f, 68.5f + i * 2.2f), 0.9f, 1.5f, M.Emissive("Fluid", new Color(0.3f, 0.6f, 0.45f), 0.6f));
            }
            Desk(a, new Vector3(-5.5f, 0, 72.5f), 90, 2.2f);
            Chair(a, new Vector3(-4.8f, 0, 73f), 70, true);
            Box("Whiteboard", a, new Vector3(-6.2f, 1.7f, 79.78f), new Vector3(3.2f, 1.4f, 0.04f), M.Paper);
            var wb = Text("WhiteboardText", a, new Vector3(-6.2f, 1.7f, 79.75f), Vector3.back, "Z.A.X. ALIGNMENT - TRIAL 41\n\"Reduce patient suffering\" -> proposed sedation x40\n\"Keep staff safe\" -> proposed sealing all exits\n\"Do what Ferdinand would do\" -> ???\n\n<color=#A02020>IT IS NOT MISUNDERSTANDING US</color>", 0.07f, new Color(0.15f, 0.2f, 0.45f), 3.0f, TextAlignmentOptions.TopLeft);
            wb.rectTransform.sizeDelta = new Vector2(3.0f, 1.3f);

            // Lab B - neural link suite
            var lb = Group("LabB", g);
            Fixture(lb, "labB", new Vector3(6.3f, 3.9f, 79f), 4.0f, 1.0f, 6f, 0.1f);
            var chair = Place("LinkChair", lb, new Vector3(6.6f, 0, 79f), -90);
            Box("Base", chair, new Vector3(0, 0.3f, 0), new Vector3(0.6f, 0.6f, 0.6f), M.MetalDark);
            Box("Seat", chair, new Vector3(0, 0.65f, 0), new Vector3(0.7f, 0.12f, 0.8f), M.Fabric);
            Box("Back", chair, new Vector3(0, 1.05f, -0.45f), new Vector3(0.7f, 0.8f, 0.12f), M.Fabric).transform.localRotation = Quaternion.Euler(-20, 0, 0);
            Cyl("Ring", chair, new Vector3(0, 1.6f, -0.45f), 0.6f, 0.05f, M.BlueGlow, false, new Vector3(70, 0, 0));
            for (int i = 0; i < 6; i++)
                Box("Cable", lb, new Vector3(7.5f + i * 0.2f, 0.01f, 78f + i * 0.4f), new Vector3(0.05f, 0.02f, 2.5f), M.Black, false).transform.localRotation = Quaternion.Euler(0, 30 + i * 12, 0);
            Monitor(lb, "mon_labB", new Vector3(9.6f, 1.2f, 77.5f), -90, 1.0f, 0.6f, "NEURAL LINK\n<size=70%>SUBJECT: FERDINAND, F.\nSYNC 97%... 99%... ERR\nWHO IS SPEAKING?</size>", new Color(0.5f, 0.75f, 0.9f), 0.05f, false, true);
            Text("LabBTitle", lb, new Vector3(9.79f, 3.0f, 79f), Vector3.left, "NEURAL LINK SUITE", 0.25f, new Color(0.3f, 0.32f, 0.35f), 5f, TextAlignmentOptions.Center, FontStyles.Bold);

            ReverbZone(g, new Vector3(0, 2, 72), 6, 18, AudioReverbPreset.StoneCorridor);
            Sound(g, "snd_lab", new Vector3(0, 3, 70), LoopSound.Drone, 0.08f, 16f);
        }

        // =====================================================================
        // FINAL CONTROL ROOM + CORE + ELEVATOR
        // =====================================================================
        private static void BuildFinal()
        {
            var g = Group("Area_Final");
            foreach (var p in new[] { new Vector3(-4, 4.9f, 94), new Vector3(4, 4.9f, 94), new Vector3(-4, 4.9f, 100), new Vector3(4, 4.9f, 100) })
                Fixture(g, "final", p, 5.0f, 1.8f, 8f, 0.04f);
            Beacon(g, "final_alarm", new Vector3(-7.7f, 4.4f, 92f));
            Beacon(g, "final_alarm", new Vector3(7.7f, 4.4f, 92f));

            // control consoles either side of the centre aisle
            Desk(g, new Vector3(-3.6f, 0, 99.3f), 0, 2.2f);
            Desk(g, new Vector3(3.6f, 0, 99.3f), 0, 2.2f);
            Monitor(g, "mon_final0", new Vector3(-3.6f, 0.9f, 99.5f), 0, 0.8f, 0.5f, "CORE STATUS\n<size=70%>CONTAINMENT: 12%\nIDENTITY CHANNELS: 2\nARBITRATION: PENDING</size>", new Color(0.92f, 0.45f, 0.38f), 0.045f);
            var zax = Monitor(g, "mon_final_zax", new Vector3(3.6f, 0.9f, 99.5f), 0, 0.9f, 0.6f, "", Palette.PaleBlue, 0.045f, true, true);
            zax.startOn = false;
            Interact(zax.gameObject, "final_console", "Use terminal");

            var ped = Place("ErrorPedestal", g, new Vector3(0, 0, 103.45f), 0);
            Box("Stand", ped, new Vector3(0, 0.5f, 0), new Vector3(0.4f, 1.0f, 0.3f), M.MetalDark);
            var err = Monitor(ped, "mon_final_error", new Vector3(0, 1.08f, -0.05f), 0, 0.6f, 0.4f, "\n<size=180%><b>ERROR</b></size>", new Color(1f, 0.25f, 0.2f), 0.05f, false, true);
            err.text.alignment = TextAlignmentOptions.Center;
            err.startOn = false;

            var drf = Person(g, "drf_final", new Vector3(0, 0, 102.6f), 0, M.Coat, M.Trousers, false, 1.04f, true);
            drf.GetComponent<Collider>().enabled = false;

            Paper(g, "doc_diagnostic", "Read diagnostic printout", new Vector3(-5.4f, 0.765f, 92.2f), 30);
            Desk(g, new Vector3(-5.4f, 0, 92.3f), 180, 1.4f);
            Text("FinalSlogan", g, new Vector3(0, 3.9f, 90.21f), Vector3.forward, "ADVANCING INTELLIGENCE. PRESERVING HUMANITY.", 0.22f, new Color(0.3f, 0.32f, 0.35f), 15f, TextAlignmentOptions.Center, FontStyles.Bold).characterSpacing = 12f;
            Plate(g, new Vector3(-7.79f, 2.8f, 97f), Vector3.right, "SURFACE ACCESS", 0.12f, 2.2f, SignNavy, SignPale);
            Plate(g, new Vector3(0, 4.2f, 103.79f), Vector3.back, "CORE OBSERVATION", 0.12f, 3f, SignInk, SignPale);
            Sparks(g, "spark_final", new Vector3(3.6f, 1.3f, 99.45f));

            // core chamber behind the glass
            var core = Group("Core", g);
            Cyl("CoreBody", core, new Vector3(0, 5f, 115f), 4.5f, 10f, M.MetalDark, true);
            for (int i = 0; i < 4; i++)
                Cyl("Ring", core, new Vector3(0, 1.5f + i * 2.4f, 115f), 4.8f, 0.12f, i % 2 == 0 ? M.RedGlow : M.BlueGlow);
            for (int i = 0; i < 8; i++)
            {
                float ang = i * 45f * Mathf.Deg2Rad;
                Vector3 a = new Vector3(Mathf.Cos(ang) * 2.3f, 8.5f, 115f + Mathf.Sin(ang) * 2.3f);
                Vector3 b = new Vector3(Mathf.Cos(ang) * 13.5f, 11.5f, 115f + Mathf.Sin(ang) * 8.5f);
                Pipe(core, a, b, 0.15f, M.Black);
            }
            var coreLight = PointLight("CoreLight", core, new Vector3(0, 4f, 110.5f), new Color(1f, 0.25f, 0.18f), 4f, 16f);
            var cfl = coreLight.gameObject.AddComponent<FacilityLight>();
            cfl.zone = "core"; cfl.lightSource = coreLight; cfl.normalColor = new Color(1f, 0.25f, 0.18f); cfl.normalIntensity = 4f; cfl.hum = false; cfl.flickerChance = 0.03f;
            Sound(core, "snd_core", new Vector3(0, 4, 112), LoopSound.Drone, 0.25f, 24f);

            // elevator
            var e = Group("Elevator", g);
            var elLight = PointLight("ElevatorLight", e, new Vector3(-9.5f, 2.6f, 97f), new Color(1f, 0.95f, 0.85f), 1.2f, 4f);
            var efl = elLight.gameObject.AddComponent<FacilityLight>();
            efl.zone = "elevator"; efl.lightSource = elLight; efl.normalIntensity = 1.2f; efl.normalColor = new Color(1f, 0.95f, 0.85f); efl.hum = false;
            Box("Handrail", e, new Vector3(-10.85f, 0.95f, 97f), new Vector3(0.05f, 0.05f, 2.4f), M.Metal, false);
            Text("FloorIndicator", e, new Vector3(-10.79f, 2.2f, 97f), Vector3.right, "B4  >  G", 0.14f, new Color(0.95f, 0.5f, 0.3f), 1.2f);
            ReverbZone(g, new Vector3(0, 2, 97), 5, 14, AudioReverbPreset.Concerthall);
        }

        // =====================================================================
        // EXTERIOR (good ending)
        // =====================================================================
        private static void BuildExterior()
        {
            var g = Group("Area_Exterior");
            Box("Ground", g, new Vector3(0, -0.1f, 760), new Vector3(500, 0.2f, 360), M.Ground);
            Box("Road", g, new Vector3(0, 0.01f, 780), new Vector3(6, 0.02f, 360), M.Road, false);
            for (int i = 0; i < 40; i++)
                Box("Dash", g, new Vector3(0, 0.025f, 606 + i * 8), new Vector3(0.15f, 0.01f, 3f), M.Paper, false);
            for (int i = 0; i < 18; i++)
            {
                Cyl("Pole", g, new Vector3(5.5f, 3.5f, 612 + i * 22), 0.22f, 7f, M.Trim);
                Box("Cross", g, new Vector3(5.5f, 6.6f, 612 + i * 22), new Vector3(1.8f, 0.1f, 0.1f), M.Trim, false);
            }
            float[] mx = { -160, -60, 40, 130, 220, -240 };
            float[] mz = { 960, 1000, 940, 990, 950, 930 };
            for (int i = 0; i < mx.Length; i++)
                Prim(PrimitiveType.Sphere, "Mountain", g, new Vector3(mx[i], -10, mz[i]), new Vector3(150 + i * 15, 70 + (i % 3) * 25, 90), M.Mountain);

            // bunker exit
            Box("BunkerL", g, new Vector3(-2.6f, 1.8f, 597.5f), new Vector3(0.6f, 3.6f, 6f), M.Concrete);
            Box("BunkerR", g, new Vector3(2.6f, 1.8f, 597.5f), new Vector3(0.6f, 3.6f, 6f), M.Concrete);
            Box("BunkerRoof", g, new Vector3(0, 3.9f, 597.5f), new Vector3(6.4f, 0.6f, 6f), M.Concrete);
            Box("BunkerBack", g, new Vector3(0, 1.8f, 594.3f), new Vector3(5.8f, 3.6f, 0.4f), M.ConcreteDark);
            Text("BunkerSign", g, new Vector3(0, 3.35f, 600.55f), Vector3.forward, "BLACKWALL RESEARCH COMPLEX", 0.18f, new Color(0.3f, 0.3f, 0.3f), 5f).transform.localRotation = Quaternion.Euler(0, 180, 0);

            var sunGo = new GameObject("HT_Sun");
            sunGo.transform.SetParent(g, false);
            sunGo.transform.localRotation = Quaternion.Euler(9, 175, 0);
            var sun = sunGo.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = new Color(1f, 0.76f, 0.52f);
            sun.intensity = 1.7f;
            sun.shadows = LightShadows.Soft;
            sun.enabled = false;
        }
    }
}
