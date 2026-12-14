using TMPro;
using UnityEngine;

namespace HumanTouch
{
    public static partial class FacilityBuilder
    {
        // =====================================================================
        // Reusable props (all primitives, rotated by yaw around their base)
        // =====================================================================

        private static Transform Place(string name, Transform parent, Vector3 pos, float yaw)
        {
            var g = Group(name, parent);
            g.localPosition = pos;
            g.localRotation = Quaternion.Euler(0, yaw, 0);
            return g;
        }

        private static Transform Desk(Transform parent, Vector3 pos, float yaw, float width = 1.6f, float depth = 0.75f)
        {
            var g = Place("Desk", parent, pos, yaw);
            Box("Top", g, new Vector3(0, 0.74f, 0), new Vector3(width, 0.04f, depth), M.Desk);
            Box("Modesty", g, new Vector3(0, 0.45f, depth * 0.45f), new Vector3(width - 0.1f, 0.5f, 0.03f), M.Furniture, false);
            foreach (var sx in new[] { -1f, 1f })
                Box("Leg", g, new Vector3(sx * (width * 0.5f - 0.04f), 0.36f, 0), new Vector3(0.05f, 0.72f, depth - 0.05f), M.MetalDark, false);
            return g;
        }

        private static Transform Chair(Transform parent, Vector3 pos, float yaw, bool tipped = false)
        {
            var g = Place("Chair", parent, pos, yaw);
            Box("Seat", g, new Vector3(0, 0.46f, 0), new Vector3(0.46f, 0.06f, 0.46f), M.Trim);
            Box("Back", g, new Vector3(0, 0.78f, -0.21f), new Vector3(0.44f, 0.5f, 0.05f), M.Trim, false);
            Cyl("Post", g, new Vector3(0, 0.22f, 0), 0.05f, 0.44f, M.Metal);
            Box("Base", g, new Vector3(0, 0.03f, 0), new Vector3(0.5f, 0.04f, 0.06f), M.MetalDark, false);
            Box("Base2", g, new Vector3(0, 0.03f, 0), new Vector3(0.06f, 0.04f, 0.5f), M.MetalDark, false);
            if (tipped) g.localRotation *= Quaternion.Euler(0, 0, 85);
            return g;
        }

        private static MonitorScreen Monitor(Transform parent, string id, Vector3 pos, float yaw, float w, float h, string text, Color color, float textSize = 0.05f, bool stand = true, bool glow = false)
        {
            var g = Place("Monitor_" + id, parent, pos, yaw);
            Box("Bezel", g, new Vector3(0, h * 0.5f, 0.03f), new Vector3(w + 0.06f, h + 0.06f, 0.06f), M.MetalDark);
            var scr = Box("Screen", g, new Vector3(0, h * 0.5f, -0.002f), new Vector3(w, h, 0.01f), M.ScreenMat, false);
            if (stand)
            {
                Box("Neck", g, new Vector3(0, -0.06f, 0.06f), new Vector3(0.06f, 0.14f, 0.04f), M.MetalDark, false);
                Box("Foot", g, new Vector3(0, -0.13f, 0.06f), new Vector3(0.3f, 0.02f, 0.18f), M.MetalDark, false);
            }
            var t = Text("Text", g, new Vector3(0, h * 0.5f, -0.012f), Vector3.back, text, textSize, color, w * 0.92f, TextAlignmentOptions.TopLeft);
            t.rectTransform.sizeDelta = new Vector2(w * 0.92f, h * 0.88f);
            t.overflowMode = TextOverflowModes.Truncate;
            var ms = g.gameObject.AddComponent<MonitorScreen>();
            ms.id = id;
            ms.screen = scr.GetComponent<Renderer>();
            ms.text = t;
            ms.color = color;
            if (glow) ms.glow = PointLight("Glow", g, new Vector3(0, h * 0.5f, -0.5f), color, 0.8f, 3.5f);
            return ms;
        }

        private static void Bed(Transform parent, Vector3 pos, float yaw, bool patient, string monitorId, bool rumpled = false)
        {
            var g = Place("Bed", parent, pos, yaw);
            // bed runs along local +Z (head at -Z)
            Box("Frame", g, new Vector3(0, 0.45f, 0), new Vector3(0.95f, 0.12f, 2.05f), M.Metal);
            Box("Mattress", g, new Vector3(0, 0.58f, 0), new Vector3(0.88f, 0.14f, 1.95f), M.Fabric, false);
            Box("Pillow", g, new Vector3(0, 0.7f, -0.78f), new Vector3(0.6f, 0.1f, 0.32f), M.Fabric, false);
            Box("HeadBoard", g, new Vector3(0, 0.75f, -1.02f), new Vector3(0.95f, 0.6f, 0.05f), M.MetalDark, false);
            Box("FootBoard", g, new Vector3(0, 0.66f, 1.02f), new Vector3(0.95f, 0.42f, 0.05f), M.MetalDark, false);
            Box("RailL", g, new Vector3(-0.49f, 0.72f, 0.1f), new Vector3(0.03f, 0.18f, 1.2f), M.Metal, false);
            Box("RailR", g, new Vector3(0.49f, 0.72f, 0.1f), new Vector3(0.03f, 0.18f, 1.2f), M.Metal, false);
            foreach (var sx in new[] { -0.42f, 0.42f })
                foreach (var sz in new[] { -0.95f, 0.95f })
                    Cyl("Leg", g, new Vector3(sx, 0.2f, sz), 0.05f, 0.4f, M.Metal);
            if (patient)
            {
                Box("Body", g, new Vector3(0, 0.72f, 0.2f), new Vector3(0.55f, 0.16f, 1.45f), M.Curtain, false);
                Sph("Head", g, new Vector3(0, 0.82f, -0.7f), 0.24f, M.Skin);
                Box("Mask", g, new Vector3(0, 0.84f, -0.6f), new Vector3(0.1f, 0.06f, 0.06f), M.Glass, false);
            }
            else if (rumpled)
            {
                var sheet = Box("Sheet", g, new Vector3(0.12f, 0.69f, 0.45f), new Vector3(0.7f, 0.06f, 1.1f), M.Curtain, false);
                sheet.transform.localRotation = Quaternion.Euler(0, 12, 4);
            }
            // life support unit beside the bed head
            var ls = Place("LifeSupport", g, new Vector3(0.85f, 0, -0.75f), 0);
            Box("Cabinet", ls, new Vector3(0, 0.55f, 0), new Vector3(0.42f, 1.1f, 0.42f), M.Furniture);
            Cyl("IVPole", ls, new Vector3(-0.1f, 1.4f, 0.3f), 0.025f, 1.0f, M.Metal);
            Box("IVBag", ls, new Vector3(-0.1f, 1.8f, 0.3f), new Vector3(0.12f, 0.2f, 0.04f), M.Glass, false);
            if (!string.IsNullOrEmpty(monitorId))
            {
                var mon = Place("Vitals", ls, new Vector3(0, 1.3f, 0), 180 + 0);
                Box("Bezel", mon, new Vector3(0, 0, 0.02f), new Vector3(0.36f, 0.28f, 0.05f), M.MetalDark);
                var scr = Box("Screen", mon, new Vector3(0, 0, -0.008f), new Vector3(0.32f, 0.24f, 0.01f), M.Emissive("VitalsScreen", new Color(0.1f, 0.35f, 0.2f), 1f), false);
                var t = Text("Text", mon, new Vector3(0, 0.03f, -0.015f), Vector3.back, "HR 064", 0.05f, new Color(0.5f, 0.95f, 0.6f), 0.3f, TextAlignmentOptions.Center);
                t.rectTransform.sizeDelta = new Vector2(0.3f, 0.16f);
                var blip = Box("Blip", mon, new Vector3(0, -0.03f, -0.015f), new Vector3(0.012f, 0.012f, 0.004f), M.GreenGlow, false);
                var pm = mon.gameObject.AddComponent<PatientMonitor>();
                pm.id = monitorId;
                pm.text = t;
                pm.screen = scr.GetComponent<Renderer>();
                pm.blip = blip.transform;
                if (!patient) pm.mode = PatientMonitor.Mode.Off;
            }
        }

        private static void Shelf(Transform parent, Vector3 pos, float yaw, float width = 1.8f, bool boxes = true)
        {
            var g = Place("Shelf", parent, pos, yaw);
            foreach (var sx in new[] { -1f, 1f })
                Box("Upright", g, new Vector3(sx * width * 0.5f, 1.0f, 0), new Vector3(0.05f, 2.0f, 0.5f), M.MetalDark);
            for (int i = 0; i < 4; i++)
            {
                float y = 0.15f + i * 0.58f;
                Box("Board", g, new Vector3(0, y, 0), new Vector3(width, 0.03f, 0.5f), M.Metal);
                if (!boxes) continue;
                for (int k = 0; k < 3; k++)
                {
                    if (Hash01(pos.x * 7 + i * 3 + k, pos.z) < 0.35f) continue;
                    float bw = 0.3f + Hash01(i, k + pos.x) * 0.2f;
                    Box("Crate", g, new Vector3(-width * 0.33f + k * width * 0.33f, y + 0.15f, 0), new Vector3(bw, 0.27f, 0.38f), M.Cardboard, false);
                }
            }
        }

        private static float Hash01(float a, float b)
        {
            float v = Mathf.Sin(a * 12.9898f + b * 78.233f) * 43758.5453f;
            return v - Mathf.Floor(v);
        }

        private static void ServerRack(Transform parent, Vector3 pos, float yaw)
        {
            var g = Place("Rack", parent, pos, yaw);
            Box("Body", g, new Vector3(0, 1.1f, 0), new Vector3(0.7f, 2.2f, 1.0f), M.MetalDark);
            Box("Front", g, new Vector3(0, 1.1f, -0.505f), new Vector3(0.62f, 2.0f, 0.01f), M.Server, false);
            for (int i = 0; i < 6; i++)
            {
                var led = Box("LED", g, new Vector3(0.22f, 0.35f + i * 0.3f, -0.515f), new Vector3(0.03f, 0.015f, 0.005f), i % 3 == 0 ? M.GreenGlow : M.BlueGlow, false);
                if (i % 2 == 0) led.AddComponent<Blinker>().rate = 0.5f + Hash01(pos.x + i, pos.z) * 3f;
            }
        }

        private static GameObject Paper(Transform parent, string id, string prompt, Vector3 pos, float yaw, bool clipboard = false)
        {
            var g = Place("Doc_" + id, parent, pos, yaw);
            GameObject main;
            if (clipboard)
            {
                main = Box("Board", g, new Vector3(0, 0.01f, 0), new Vector3(0.26f, 0.015f, 0.34f), M.Cardboard);
                Box("Sheet", g, new Vector3(0, 0.02f, -0.01f), new Vector3(0.22f, 0.005f, 0.28f), M.Paper, false);
                Box("Clip", g, new Vector3(0, 0.025f, 0.15f), new Vector3(0.09f, 0.02f, 0.03f), M.Metal, false);
            }
            else
            {
                main = Box("Sheet", g, new Vector3(0, 0.003f, 0), new Vector3(0.22f, 0.006f, 0.3f), M.Paper);
                Box("Sheet2", g, new Vector3(0.03f, 0.008f, 0.02f), new Vector3(0.22f, 0.004f, 0.3f), M.Paper, false).transform.localRotation = Quaternion.Euler(0, 9, 0);
            }
            // generous interaction collider
            var col = g.gameObject.AddComponent<BoxCollider>();
            col.size = new Vector3(0.4f, 0.12f, 0.45f);
            col.center = new Vector3(0, 0.05f, 0);
            col.isTrigger = true;
            Interact(g.gameObject, id, prompt);
            return g.gameObject;
        }

        private static void Plate(Transform parent, Vector3 pos, Vector3 normal, string text, float textH, float width, Color bg, Color fg, float plateH = 0f)
        {
            float ph = plateH > 0 ? plateH : textH * 2.2f;
            var g = Group("Sign", parent);
            g.localPosition = pos;
            g.localRotation = Quaternion.LookRotation(-normal, Vector3.up);
            Box("Plate", g, new Vector3(0, 0, 0.015f), new Vector3(width, ph, 0.03f), M.Lit("Sign_" + ColorUtility.ToHtmlStringRGB(bg), bg, 0.3f), false);
            var t = Text("Text", g, new Vector3(0, 0, -0.005f), Vector3.back, text, textH, fg, width * 0.92f);
            t.transform.localRotation = Quaternion.identity;
            t.rectTransform.sizeDelta = new Vector2(width * 0.92f, ph);
            t.characterSpacing = 8f;
        }

        private static void Poster(Transform parent, string id, Vector3 pos, Vector3 normal, string title, string body, Color accent)
        {
            var g = Group("Poster", parent);
            g.localPosition = pos;
            g.localRotation = Quaternion.LookRotation(-normal, Vector3.up);
            var b = Box("Board", g, new Vector3(0, 0, 0.01f), new Vector3(0.9f, 1.25f, 0.02f), M.Paper, true);
            Box("Band", g, new Vector3(0, 0.48f, -0.002f), new Vector3(0.9f, 0.18f, 0.01f), M.Lit("Accent_" + ColorUtility.ToHtmlStringRGB(accent), accent, 0.3f), false);
            var tt = Text("Title", g, new Vector3(0, 0.15f, -0.006f), Vector3.back, title, 0.075f, Palette.Ink, 0.8f, TextAlignmentOptions.Center, FontStyles.Bold);
            tt.transform.localRotation = Quaternion.identity;
            var bt = Text("Body", g, new Vector3(0, -0.3f, -0.006f), Vector3.back, body, 0.035f, new Color(0.25f, 0.25f, 0.27f), 0.78f, TextAlignmentOptions.Center);
            bt.transform.localRotation = Quaternion.identity;
            var lg = Text("Logo", g, new Vector3(0, 0.48f, -0.008f), Vector3.back, "BLACKWALL LABORATORIES", 0.04f, Palette.OffWhite, 0.85f, TextAlignmentOptions.Center, FontStyles.Bold);
            lg.transform.localRotation = Quaternion.identity;
            lg.characterSpacing = 10f;
            if (!string.IsNullOrEmpty(id)) Interact(g.gameObject, id, "Read poster");
        }

        private static void Pipe(Transform parent, Vector3 a, Vector3 b, float d, Material mat)
        {
            Vector3 mid = (a + b) * 0.5f;
            float len = Vector3.Distance(a, b);
            var go = Cyl("Pipe", parent, mid, d, len, mat);
            go.transform.localRotation = Quaternion.FromToRotation(Vector3.up, (b - a).normalized);
        }

        private static void CableTray(Transform parent, Vector3 a, Vector3 b, float y)
        {
            Vector3 mid = (a + b) * 0.5f; mid.y = y;
            bool alongX = Mathf.Abs(b.x - a.x) > Mathf.Abs(b.z - a.z);
            float len = alongX ? Mathf.Abs(b.x - a.x) : Mathf.Abs(b.z - a.z);
            Box("Tray", parent, mid, alongX ? new Vector3(len, 0.05f, 0.4f) : new Vector3(0.4f, 0.05f, len), M.Grate, false);
            Box("Cables", parent, mid + Vector3.up * 0.05f, alongX ? new Vector3(len, 0.06f, 0.3f) : new Vector3(0.3f, 0.06f, len), M.Black, false);
        }

        private static void Duct(Transform parent, Vector3 a, Vector3 b, float y, float w = 0.7f)
        {
            Vector3 mid = (a + b) * 0.5f; mid.y = y;
            bool alongX = Mathf.Abs(b.x - a.x) > Mathf.Abs(b.z - a.z);
            float len = alongX ? Mathf.Abs(b.x - a.x) : Mathf.Abs(b.z - a.z);
            Box("Duct", parent, mid, alongX ? new Vector3(len, 0.5f, w) : new Vector3(w, 0.5f, len), M.Metal, false);
        }

        private static SecurityCamera SecCamera(Transform parent, string id, Vector3 pos, Vector3 wallNormal)
        {
            var g = Group("SecurityCamera_" + id, parent);
            g.localPosition = pos;
            g.localRotation = Quaternion.LookRotation(wallNormal);
            Box("Mount", g, new Vector3(0, 0, -0.05f), new Vector3(0.12f, 0.12f, 0.1f), M.MetalDark, false);
            var head = Group("Head", g);
            head.localPosition = new Vector3(0, -0.08f, 0.1f);
            head.localRotation = Quaternion.Euler(25, 0, 0);
            Box("Body", head, new Vector3(0, 0, 0.12f), new Vector3(0.14f, 0.12f, 0.32f), M.Furniture, false);
            Box("Lens", head, new Vector3(0, 0, 0.29f), new Vector3(0.08f, 0.08f, 0.02f), M.Black, false);
            var led = Box("LED", head, new Vector3(0.05f, 0.05f, 0.28f), new Vector3(0.02f, 0.02f, 0.01f), M.RedGlow, false);
            var cam = g.gameObject.AddComponent<SecurityCamera>();
            cam.id = id;
            cam.head = head;
            cam.led = led.GetComponent<Renderer>();
            return cam;
        }

        private static FacilityLight Beacon(Transform parent, string zone, Vector3 pos)
        {
            var g = Group("Beacon", parent);
            g.localPosition = pos;
            Box("Base", g, Vector3.zero, new Vector3(0.18f, 0.06f, 0.18f), M.MetalDark, false);
            var dome = Box("Dome", g, new Vector3(0, 0.09f, 0), new Vector3(0.14f, 0.12f, 0.14f), M.RedGlow, false);
            var spin = Group("Spin", g);
            spin.localPosition = new Vector3(0, 0.05f, 0);
            var lgo = new GameObject("Light");
            lgo.transform.SetParent(spin, false);
            lgo.transform.localRotation = Quaternion.Euler(70, 0, 0);
            var l = lgo.AddComponent<Light>();
            l.type = LightType.Spot;
            l.spotAngle = 70;
            l.range = 9f;
            l.intensity = 6f;
            l.color = new Color(1f, 0.1f, 0.06f);
            l.shadows = LightShadows.None;
            spin.gameObject.AddComponent<Spinner>().speed = 240f;
            var fl = g.gameObject.AddComponent<FacilityLight>();
            fl.zone = zone;
            fl.lightSource = l;
            fl.emissive = dome.GetComponent<Renderer>();
            fl.normalColor = new Color(1f, 0.1f, 0.06f);
            fl.normalIntensity = 6f;
            fl.hum = false;
            return fl;
        }

        /// <summary>Primitive humanoid with animation pivots.</summary>
        private static Mannequin Person(Transform parent, string id, Vector3 pos, float yaw, Material torsoMat, Material legMat, bool seated, float scale = 1f, bool withGlitchFace = false)
        {
            var root = Place("Person_" + id, parent, pos, yaw);
            root.localScale = Vector3.one * scale;
            var hips = Group("Hips", root);
            hips.localPosition = new Vector3(0, seated ? 0.5f : 0.95f, 0);

            var torso = Group("Torso", hips);
            Prim(PrimitiveType.Capsule, "Chest", torso, new Vector3(0, 0.32f, 0), new Vector3(0.42f, 0.34f, 0.26f), torsoMat);
            var head = Group("Head", torso);
            head.localPosition = new Vector3(0, 0.66f, 0);
            Cyl("Neck", head, new Vector3(0, -0.03f, 0), 0.1f, 0.1f, M.Skin);
            Sph("Skull", head, new Vector3(0, 0.13f, 0), 0.24f, M.Skin);

            Transform Arm(string side, float x, out Transform elbow)
            {
                var sh = Group("Shoulder" + side, torso);
                sh.localPosition = new Vector3(x, 0.55f, 0);
                Cyl("Upper", sh, new Vector3(0, -0.15f, 0), 0.1f, 0.3f, torsoMat);
                elbow = Group("Elbow" + side, sh);
                elbow.localPosition = new Vector3(0, -0.3f, 0);
                Cyl("Fore", elbow, new Vector3(0, -0.13f, 0), 0.085f, 0.26f, torsoMat);
                Sph("Hand", elbow, new Vector3(0, -0.29f, 0), 0.09f, M.Skin);
                return sh;
            }
            Transform Leg(string side, float x, out Transform knee)
            {
                var th = Group("Thigh" + side, hips);
                th.localPosition = new Vector3(x, 0, 0);
                Cyl("Thigh", th, new Vector3(0, -0.23f, 0), 0.14f, 0.46f, legMat);
                knee = Group("Knee" + side, th);
                knee.localPosition = new Vector3(0, -0.46f, 0);
                Cyl("Shin", knee, new Vector3(0, -0.22f, 0), 0.12f, 0.44f, legMat);
                Box("Shoe", knee, new Vector3(0, -0.46f, 0.05f), new Vector3(0.11f, 0.06f, 0.24f), M.Black, false);
                return th;
            }

            var m = root.gameObject.AddComponent<Mannequin>();
            m.id = id;
            m.hips = hips;
            m.torso = torso;
            m.head = head;
            m.shoulderL = Arm("L", -0.25f, out m.elbowL);
            m.shoulderR = Arm("R", 0.25f, out m.elbowR);
            m.thighL = Leg("L", -0.11f, out m.kneeL);
            m.thighR = Leg("R", 0.11f, out m.kneeR);
            m.pose = seated ? MannequinPose.SeatedCalm : MannequinPose.Standing;

            // interaction collider
            var col = root.gameObject.AddComponent<CapsuleCollider>();
            col.center = new Vector3(0, seated ? 0.75f : 0.9f, 0);
            col.height = seated ? 1.4f : 1.8f;
            col.radius = 0.35f;

            if (withGlitchFace)
            {
                var face = Prim(PrimitiveType.Quad, "GlitchFace", head, new Vector3(0, 0.13f, 0.123f), new Vector3(0.2f, 0.24f, 1f), M.GlitchFaceMat, false, new Vector3(0, 180, 0));
                var eyeL = Sph("EyeL", head, new Vector3(-0.045f, 0.16f, 0.128f), 0.025f, M.RedGlow);
                var eyeR = Sph("EyeR", head, new Vector3(0.045f, 0.16f, 0.128f), 0.025f, M.RedGlow);
                var glow = PointLight("EyeGlow", head, new Vector3(0, 0.16f, 0.3f), new Color(1f, 0.1f, 0.05f), 1f, 2.5f);
                var gf = head.gameObject.AddComponent<GlitchFace>();
                gf.face = face.GetComponent<Renderer>();
                gf.eyeL = eyeL.GetComponent<Renderer>();
                gf.eyeR = eyeR.GetComponent<Renderer>();
                gf.eyeGlow = glow;
                m.glitchFace = gf;
            }
            return m;
        }

        private static SparkEmitter Sparks(Transform parent, string id, Vector3 pos, float idleRate = 0f)
        {
            var go = new GameObject("Sparks_" + id);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            var ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = ps.main;
            main.playOnAwake = false;
            main.loop = false;
            main.duration = 1f;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.25f, 0.7f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(1.5f, 4.5f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.012f, 0.03f);
            main.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 0.95f, 0.7f), new Color(1f, 0.6f, 0.25f));
            main.gravityModifier = 1.2f;
            main.maxParticles = 200;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            var em = ps.emission;
            em.enabled = false;
            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.05f;
            var col = ps.collision;
            col.enabled = true;
            col.type = ParticleSystemCollisionType.World;
            col.bounce = 0.35f;
            col.dampen = 0.3f;
            var r = go.GetComponent<ParticleSystemRenderer>();
            r.sharedMaterial = M.Sparks;
            r.renderMode = ParticleSystemRenderMode.Stretch;
            r.lengthScale = 3f;
            r.velocityScale = 0.03f;
            var l = PointLight("Flash", go.transform, Vector3.zero, new Color(1f, 0.85f, 0.6f), 3f, 4f);
            l.enabled = false;
            var s = go.AddComponent<SparkEmitter>();
            s.id = id;
            s.particles = ps;
            s.flash = l;
            s.idleRate = idleRate;
            return s;
        }
    }
}
