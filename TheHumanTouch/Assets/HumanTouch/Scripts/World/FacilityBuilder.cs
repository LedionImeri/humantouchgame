using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace HumanTouch
{
    /// <summary>
    /// Builds the entire Blackwall Research Complex from code: rooms, doors, lights, props,
    /// characters, triggers, the player and the exterior used by the good ending.
    /// Used by the editor scene builder (which saves the result) and as a runtime fallback.
    /// </summary>
    public static partial class FacilityBuilder
    {
        public const string RootName = "HT_Facility";
        private const float T = 0.2f; // wall thickness

        private static MaterialLibrary M;
        private static Transform R;
        private static readonly List<Portal> portals = new List<Portal>();

        /// <summary>An opening between two rooms. axisX = wall plane is x = const.</summary>
        private struct Portal
        {
            public float x, z, width, bottom, top;
            public bool axisX;
        }

        public static MaterialLibrary LastLibrary => M;

        public static GameObject Build(MaterialLibrary lib)
        {
            var old = GameObject.Find(RootName);
            if (old != null) Object.DestroyImmediate(old);

            M = lib ?? new MaterialLibrary();
            portals.Clear();
            var rootGo = new GameObject(RootName);
            R = rootGo.transform;
            // At runtime, build inactive so component Awake() runs only after every field is assigned.
            bool runtime = Application.isPlaying;
            if (runtime) rootGo.SetActive(false);

            DefinePortals();
            BuildRooms();
            BuildDoors();
            BuildMedbay();
            BuildObservation();
            BuildStorage();
            BuildPower();
            BuildCorridor();
            BuildVent();
            BuildCheckpoint();
            BuildSecurityControl();
            BuildServer();
            BuildLab();
            BuildFinal();
            BuildExterior();
            BuildSpawnsAndTriggers();
            BuildPlayerAndCameras();
            if (runtime) rootGo.SetActive(true);
            return rootGo;
        }

        // =====================================================================
        // Primitive helpers
        // =====================================================================

        private static Transform Group(string name, Transform parent = null)
        {
            var g = new GameObject(name).transform;
            g.SetParent(parent != null ? parent : R, false);
            return g;
        }

        /// <summary>Box with metre-based UVs. Position is the centre.</summary>
        public static GameObject Box(string name, Transform parent, Vector3 center, Vector3 size, Material mat, bool collider = true)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = center;
            go.AddComponent<MeshFilter>().sharedMesh = M.BoxMesh(size);
            var mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterial = mat;
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            if (collider) go.AddComponent<BoxCollider>().size = size;
            return go;
        }

        private static GameObject Prim(PrimitiveType type, string name, Transform parent, Vector3 pos, Vector3 scale, Material mat, bool collider = false, Vector3? euler = null)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale = scale;
            if (euler.HasValue) go.transform.localRotation = Quaternion.Euler(euler.Value);
            var mr = go.GetComponent<MeshRenderer>();
            mr.sharedMaterial = mat;
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            if (!collider)
            {
                var c = go.GetComponent<Collider>();
                if (c != null) Object.DestroyImmediate(c);
            }
            return go;
        }

        private static GameObject Cyl(string name, Transform parent, Vector3 pos, float diameter, float height, Material mat, bool collider = false, Vector3? euler = null) =>
            Prim(PrimitiveType.Cylinder, name, parent, pos, new Vector3(diameter, height * 0.5f, diameter), mat, collider, euler);

        private static GameObject Sph(string name, Transform parent, Vector3 pos, float diameter, Material mat) =>
            Prim(PrimitiveType.Sphere, name, parent, pos, Vector3.one * diameter, mat);

        /// <summary>World-space TextMeshPro sign. Normal points out of the wall (toward the reader).</summary>
        public static TextMeshPro Text(string name, Transform parent, Vector3 pos, Vector3 normal, string text, float heightMeters, Color color, float width = 4f, TextAlignmentOptions align = TextAlignmentOptions.Center, FontStyles style = FontStyles.Normal)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localRotation = Quaternion.LookRotation(-normal, Vector3.up);
            var t = go.AddComponent<TextMeshPro>();
            t.text = text;
            t.fontSize = heightMeters * 10f;
            t.color = color;
            t.alignment = align;
            t.fontStyle = style;
            t.textWrappingMode = TextWrappingModes.Normal;
            t.rectTransform.sizeDelta = new Vector2(width, heightMeters * 3f);
            return t;
        }

        private static Light PointLight(string name, Transform parent, Vector3 pos, Color color, float intensity, float range)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            var l = go.AddComponent<Light>();
            l.type = LightType.Point;
            l.color = color;
            l.intensity = intensity;
            l.range = range;
            l.shadows = LightShadows.None;
            l.renderMode = LightRenderMode.Auto;
            return l;
        }

        /// <summary>Fluorescent ceiling fixture with realtime light and hum.</summary>
        private static FacilityLight Fixture(Transform parent, string zone, Vector3 pos, float ceilingY, float intensity = 2.2f, float range = 7f, float flicker = 0f, bool alongZ = true, Color? color = null)
        {
            var g = Group("Fixture_" + zone, parent);
            g.localPosition = pos;
            float len = 1.3f;
            Vector3 housing = alongZ ? new Vector3(0.32f, 0.07f, len) : new Vector3(len, 0.07f, 0.32f);
            Vector3 tube = alongZ ? new Vector3(0.18f, 0.03f, len - 0.1f) : new Vector3(len - 0.1f, 0.03f, 0.18f);
            Box("Housing", g, Vector3.zero, housing, M.MetalDark, false);
            var t = Box("Tube", g, new Vector3(0, -0.045f, 0), tube, M.Tube, false);
            if (ceilingY - pos.y > 0.3f)
            {
                Box("CableA", g, new Vector3(0, (ceilingY - pos.y) * 0.5f, alongZ ? len * 0.4f : 0), new Vector3(0.015f, ceilingY - pos.y, 0.015f), M.Black, false);
                Box("CableB", g, new Vector3(alongZ ? 0 : len * 0.4f, (ceilingY - pos.y) * 0.5f, alongZ ? -len * 0.4f : 0), new Vector3(0.015f, ceilingY - pos.y, 0.015f), M.Black, false);
            }
            var c = color ?? new Color(0.9f, 0.94f, 1f);
            var l = PointLight("Light", g, new Vector3(0, -0.25f, 0), c, intensity, range);
            var fl = g.gameObject.AddComponent<FacilityLight>();
            fl.zone = zone;
            fl.lightSource = l;
            fl.emissive = t.GetComponent<Renderer>();
            fl.normalColor = c;
            fl.normalIntensity = intensity;
            fl.flickerChance = flicker;
            return fl;
        }

        private static SoundEmitter Sound(Transform parent, string id, Vector3 pos, LoopSound s, float vol, float maxDist, bool play = true)
        {
            var go = new GameObject("Sound_" + s);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            var e = go.AddComponent<SoundEmitter>();
            e.id = id;
            e.sound = s;
            e.volume = vol;
            e.maxDistance = maxDist;
            e.playOnStart = play;
            return e;
        }

        private static Interactable Interact(GameObject go, string id, string prompt)
        {
            var i = go.AddComponent<Interactable>();
            i.id = id;
            i.prompt = prompt;
            return i;
        }

        private static void ReverbZone(Transform parent, Vector3 pos, float min, float max, AudioReverbPreset preset)
        {
            var go = new GameObject("Reverb_" + preset);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            var z = go.AddComponent<AudioReverbZone>();
            z.minDistance = min;
            z.maxDistance = max;
            z.reverbPreset = preset;
        }

        // =====================================================================
        // Rooms & portals
        // =====================================================================

        private static void P(float x, float z, bool axisX, float width, float top, float bottom = 0f)
        {
            portals.Add(new Portal { x = x, z = z, axisX = axisX, width = width, top = top, bottom = bottom });
        }

        /// <summary>Builds floor, ceiling and four walls (inside the bounds) with gaps for portals.</summary>
        private static Transform Room(string name, float x0, float x1, float z0, float z1, float h, Material wall, Material floor, Material ceil, bool trim = true)
        {
            var g = Group("Room_" + name);
            float cx = (x0 + x1) * 0.5f, cz = (z0 + z1) * 0.5f, w = x1 - x0, d = z1 - z0;
            Box("Floor", g, new Vector3(cx, -0.1f, cz), new Vector3(w, 0.2f, d), floor);
            Box("Ceiling", g, new Vector3(cx, h + 0.1f, cz), new Vector3(w, 0.2f, d), ceil);
            Wall(g, true, x0 + T * 0.5f, z0, z1, h, wall, x0, trim, 1);
            Wall(g, true, x1 - T * 0.5f, z0, z1, h, wall, x1, trim, -1);
            Wall(g, false, z0 + T * 0.5f, x0, x1, h, wall, z0, trim, 1);
            Wall(g, false, z1 - T * 0.5f, x0, x1, h, wall, z1, trim, -1);
            return g;
        }

        /// <summary>
        /// One wall. axisX: wall plane at x = c (runs along z from a to b). planeCoord is the room
        /// boundary used to match portals; inward is +1/-1 toward the room interior.
        /// </summary>
        private static void Wall(Transform g, bool axisX, float c, float a, float b, float h, Material mat, float planeCoord, bool trim, int inward)
        {
            var gaps = new List<Portal>();
            foreach (var p in portals)
            {
                if (p.axisX != axisX) continue;
                float pc = axisX ? p.x : p.z;
                float along = axisX ? p.z : p.x;
                if (Mathf.Abs(pc - planeCoord) < 0.05f && along > a && along < b) gaps.Add(p);
            }
            gaps.Sort((p1, p2) => (axisX ? p1.z : p1.x).CompareTo(axisX ? p2.z : p2.x));

            float cursor = a;
            foreach (var p in gaps)
            {
                float along = axisX ? p.z : p.x;
                float g0 = along - p.width * 0.5f, g1 = along + p.width * 0.5f;
                Segment(g, axisX, c, cursor, g0, 0, h, mat, trim, inward);
                if (p.top < h) Segment(g, axisX, c, g0, g1, p.top, h, mat, false, inward);
                if (p.bottom > 0.01f) Segment(g, axisX, c, g0, g1, 0, p.bottom, mat, trim, inward);
                cursor = g1;
            }
            Segment(g, axisX, c, cursor, b, 0, h, mat, trim, inward);
        }

        private static void Segment(Transform g, bool axisX, float c, float a, float b, float y0, float y1, Material mat, bool trim, int inward)
        {
            float len = b - a;
            if (len < 0.01f || y1 - y0 < 0.01f) return;
            float mid = (a + b) * 0.5f;
            Vector3 center = axisX ? new Vector3(c, (y0 + y1) * 0.5f, mid) : new Vector3(mid, (y0 + y1) * 0.5f, c);
            Vector3 size = axisX ? new Vector3(T, y1 - y0, len) : new Vector3(len, y1 - y0, T);
            Box("Wall", g, center, size, mat);
            if (trim && y0 < 0.01f)
            {
                float off = inward * (T * 0.5f + 0.015f);
                Vector3 tc = axisX ? new Vector3(c + off, 0.07f, mid) : new Vector3(mid, 0.07f, c + off);
                Vector3 ts = axisX ? new Vector3(0.03f, 0.14f, len) : new Vector3(len, 0.14f, 0.03f);
                Box("Baseboard", g, tc, ts, M.Trim, false);
            }
        }

        /// <summary>Dark frame around a portal, on both faces.</summary>
        private static void Frame(Transform g, float x, float z, bool axisX, float width, float top, float bottom = 0f, float depth = 0.48f)
        {
            float f = 0.09f;
            Vector3 c = new Vector3(x, 0, z);
            Vector3 along = axisX ? Vector3.forward : Vector3.right;
            Vector3 thick = axisX ? new Vector3(depth, 0, 0) : new Vector3(0, 0, depth);
            Vector3 jambSize = axisX ? new Vector3(depth, top - bottom, f) : new Vector3(f, top - bottom, depth);
            Box("JambL", g, c - along * (width * 0.5f + f * 0.5f) + Vector3.up * ((top + bottom) * 0.5f), jambSize, M.DoorFrame, false);
            Box("JambR", g, c + along * (width * 0.5f + f * 0.5f) + Vector3.up * ((top + bottom) * 0.5f), jambSize, M.DoorFrame, false);
            Vector3 headSize = axisX ? new Vector3(depth, f, width + f * 2) : new Vector3(width + f * 2, f, depth);
            Box("Header", g, c + Vector3.up * (top + f * 0.5f), headSize, M.DoorFrame, false);
            if (bottom > 0.01f) Box("Sill", g, c + Vector3.up * (bottom - f * 0.5f), headSize, M.DoorFrame, false);
        }

        /// <summary>Sliding door in a portal. Leaf slides sideways into the wall.</summary>
        private static DoorController Door(string id, string displayName, float x, float z, bool axisX, float width, float height, bool locked, string reason, Material leafMat = null, bool slideUp = false)
        {
            var g = Group("Door_" + (string.IsNullOrEmpty(id) ? displayName : id));
            g.localPosition = new Vector3(x, 0, z);
            Frame(g, 0, 0, axisX, width, height);
            Vector3 leafSize = axisX ? new Vector3(0.1f, height, width) : new Vector3(width, height, 0.1f);
            var leaf = Box("Leaf", g, new Vector3(0, height * 0.5f, 0), leafSize, leafMat ?? M.DoorMat);
            // indicator strip on both faces
            Vector3 indSize = axisX ? new Vector3(0.13f, 0.06f, width * 0.5f) : new Vector3(width * 0.5f, 0.06f, 0.13f);
            var ind = Box("Indicator", g, new Vector3(0, height + 0.18f, 0), indSize, M.Indicator, false);
            var d = g.gameObject.AddComponent<DoorController>();
            d.id = id;
            d.leaf = leaf.transform;
            d.displayName = displayName;
            d.locked = locked;
            d.lockedReason = reason;
            d.indicator = ind.GetComponent<Renderer>();
            d.openOffset = slideUp ? new Vector3(0, height - 0.15f, 0) : (axisX ? new Vector3(0, 0, width * 0.98f) : new Vector3(width * 0.98f, 0, 0));
            return d;
        }
    }
}
