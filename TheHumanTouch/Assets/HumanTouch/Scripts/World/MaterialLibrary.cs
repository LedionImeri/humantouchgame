using System.Collections.Generic;
using UnityEngine;

namespace HumanTouch
{
    /// <summary>
    /// Creates and caches every material, procedural texture and box mesh used by the facility.
    /// The editor builder saves these as assets so the scene keeps its references in builds.
    /// </summary>
    public class MaterialLibrary
    {
        public readonly Dictionary<string, Material> Materials = new Dictionary<string, Material>();
        public readonly Dictionary<string, Texture2D> Textures = new Dictionary<string, Texture2D>();
        public readonly Dictionary<string, Mesh> Meshes = new Dictionary<string, Mesh>();

        private readonly Shader lit;
        private readonly Shader particles;

        public MaterialLibrary()
        {
            lit = Shader.Find("Universal Render Pipeline/Lit");
            if (lit == null) lit = Shader.Find("Standard");
            particles = Shader.Find("Universal Render Pipeline/Particles/Unlit");
            if (particles == null) particles = lit;
        }

        // ---------------- Materials ----------------

        public Material Lit(string key, Color color, float smoothness = 0.35f, float metallic = 0f, Texture2D tex = null, float tileMeters = 1f)
        {
            if (Materials.TryGetValue(key, out var m)) return m;
            m = new Material(lit) { name = "HT_" + key };
            m.SetColor("_BaseColor", color);
            if (m.HasProperty("_Color")) m.SetColor("_Color", color);
            m.SetFloat("_Smoothness", smoothness);
            m.SetFloat("_Metallic", metallic);
            if (tex != null)
            {
                m.SetTexture("_BaseMap", tex);
                m.SetTextureScale("_BaseMap", Vector2.one / Mathf.Max(0.01f, tileMeters));
            }
            m.enableInstancing = true;
            Materials[key] = m;
            return m;
        }

        public Material Emissive(string key, Color color, float intensity)
        {
            if (Materials.TryGetValue(key, out var m)) return m;
            m = Lit(key, color * 0.6f, 0.6f);
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor", color * intensity);
            m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
            return m;
        }

        public Material Transparent(string key, Color color, float smoothness = 0.92f)
        {
            if (Materials.TryGetValue(key, out var m)) return m;
            m = new Material(lit) { name = "HT_" + key };
            m.SetColor("_BaseColor", color);
            m.SetFloat("_Smoothness", smoothness);
            m.SetFloat("_Metallic", 0f);
            m.SetFloat("_Surface", 1f);
            m.SetFloat("_Blend", 0f);
            m.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
            m.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            m.SetFloat("_SrcBlendAlpha", (float)UnityEngine.Rendering.BlendMode.One);
            m.SetFloat("_DstBlendAlpha", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            m.SetFloat("_ZWrite", 0f);
            m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            m.SetOverrideTag("RenderType", "Transparent");
            m.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
            Materials[key] = m;
            return m;
        }

        public Material Additive(string key, Color color)
        {
            if (Materials.TryGetValue(key, out var m)) return m;
            m = new Material(particles) { name = "HT_" + key };
            m.SetColor("_BaseColor", color);
            if (m.HasProperty("_Surface"))
            {
                m.SetFloat("_Surface", 1f);
                m.SetFloat("_Blend", 2f);
                m.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
                m.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.One);
                m.SetFloat("_ZWrite", 0f);
                m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                m.EnableKeyword("_BLENDMODE_ADD");
            }
            m.SetOverrideTag("RenderType", "Transparent");
            m.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
            Materials[key] = m;
            return m;
        }

        // Shorthand palette materials
        public Material WallWhite => Lit("WallWhite", new Color(0.86f, 0.86f, 0.83f), 0.25f, 0, Tex("panel"), 1.2f);
        public Material WallDark => Lit("WallDark", new Color(0.36f, 0.4f, 0.46f), 0.25f, 0, Tex("panel"), 1.2f);
        public Material WallNavy => Lit("WallNavy", new Color(0.13f, 0.17f, 0.25f), 0.3f, 0, Tex("panel"), 1.2f);
        public Material Concrete => Lit("Concrete", new Color(0.58f, 0.58f, 0.56f), 0.12f, 0, Tex("concrete"), 3f);
        public Material ConcreteDark => Lit("ConcreteDark", new Color(0.32f, 0.32f, 0.33f), 0.12f, 0, Tex("concrete"), 3f);
        public Material Floor => Lit("Floor", new Color(0.55f, 0.56f, 0.57f), 0.45f, 0, Tex("tile"), 1.2f);
        public Material FloorDark => Lit("FloorDark", new Color(0.26f, 0.27f, 0.29f), 0.5f, 0, Tex("tile"), 1.2f);
        public Material Ceiling => Lit("Ceiling", new Color(0.82f, 0.82f, 0.8f), 0.1f, 0, Tex("ceiling"), 1.2f);
        public Material Grate => Lit("Grate", new Color(0.4f, 0.42f, 0.44f), 0.5f, 0.6f, Tex("grate"), 0.6f);
        public Material Metal => Lit("Metal", new Color(0.55f, 0.57f, 0.6f), 0.6f, 0.75f);
        public Material MetalDark => Lit("MetalDark", new Color(0.18f, 0.19f, 0.2f), 0.5f, 0.6f);
        public Material Trim => Lit("Trim", new Color(0.22f, 0.23f, 0.24f), 0.4f);
        public Material Furniture => Lit("Furniture", new Color(0.62f, 0.63f, 0.64f), 0.3f);
        public Material Desk => Lit("Desk", new Color(0.78f, 0.78f, 0.76f), 0.35f);
        public Material Fabric => Lit("Fabric", new Color(0.82f, 0.85f, 0.88f), 0.05f);
        public Material Curtain => Lit("Curtain", new Color(0.55f, 0.7f, 0.76f), 0.05f);
        public Material DoorMat => Lit("Door", new Color(0.7f, 0.72f, 0.74f), 0.4f, 0.3f, Tex("doorpanel"), 1f);
        public Material DoorFrame => Lit("DoorFrame", new Color(0.2f, 0.21f, 0.22f), 0.4f, 0.4f);
        public Material Glass => Transparent("Glass", new Color(0.62f, 0.78f, 0.85f, 0.18f));
        public Material ScreenMat => Emissive("Screen", new Color(0.55f, 0.8f, 0.9f), 1f);
        public Material Tube => Emissive("Tube", new Color(0.95f, 0.97f, 1f), 3f);
        public Material Hazard => Lit("Hazard", new Color(0.75f, 0.62f, 0.3f), 0.3f, 0, Tex("hazard"), 1f);
        public Material Red => Lit("Red", new Color(0.55f, 0.08f, 0.07f), 0.3f);
        public Material RedGlow => Emissive("RedGlow", new Color(1f, 0.12f, 0.08f), 3f);
        public Material BlueGlow => Emissive("BlueGlow", new Color(0.4f, 0.75f, 1f), 2.5f);
        public Material GreenGlow => Emissive("GreenGlow", new Color(0.35f, 0.9f, 0.5f), 2f);
        public Material Indicator => Emissive("Indicator", new Color(0.9f, 0.15f, 0.1f), 2f);
        public Material Skin => Lit("Skin", new Color(0.78f, 0.74f, 0.7f), 0.3f);
        public Material Coat => Lit("Coat", new Color(0.9f, 0.9f, 0.88f), 0.15f);
        public Material Uniform => Lit("Uniform", new Color(0.18f, 0.22f, 0.28f), 0.2f);
        public Material Trousers => Lit("Trousers", new Color(0.15f, 0.15f, 0.16f), 0.2f);
        public Material Black => Lit("Black", new Color(0.02f, 0.02f, 0.02f), 0.1f);
        public Material Paper => Lit("Paper", new Color(0.92f, 0.91f, 0.86f), 0.1f);
        public Material Cardboard => Lit("Cardboard", new Color(0.55f, 0.47f, 0.36f), 0.1f);
        public Material Server => Lit("Server", new Color(0.09f, 0.1f, 0.12f), 0.5f, 0.4f, Tex("server"), 0.6f);
        public Material Ground => Lit("Ground", new Color(0.62f, 0.55f, 0.42f), 0.05f, 0, Tex("concrete"), 8f);
        public Material Road => Lit("Road", new Color(0.2f, 0.2f, 0.21f), 0.2f);
        public Material Mountain => Lit("Mountain", new Color(0.45f, 0.42f, 0.42f), 0.05f);
        public Material GlitchFaceMat => Emissive("GlitchFace", Color.white, 0.8f);
        public Material Sparks => Additive("Sparks", new Color(1f, 0.85f, 0.5f, 1f));
        public Material Photo
        {
            get
            {
                if (Materials.TryGetValue("Photo", out var m)) return m;
                m = Lit("Photo", Color.white, 0.4f, 0, Tex("photo"), 1f);
                m.SetTextureScale("_BaseMap", Vector2.one);
                return m;
            }
        }

        // ---------------- Procedural textures ----------------

        public Texture2D Tex(string key)
        {
            if (Textures.TryGetValue(key, out var t)) return t;
            switch (key)
            {
                case "panel": t = Gen(128, (x, y) => PanelPx(x, y, 128)); break;
                case "tile": t = Gen(128, (x, y) => TilePx(x, y, 128)); break;
                case "ceiling": t = Gen(128, (x, y) => CeilingPx(x, y, 128)); break;
                case "concrete": t = Gen(256, (x, y) => ConcretePx(x, y)); break;
                case "grate": t = Gen(64, (x, y) => ((x % 16) < 3 || (y % 16) < 3) ? new Color(0.9f, 0.9f, 0.9f) : new Color(0.25f, 0.25f, 0.25f)); break;
                case "hazard": t = Gen(64, (x, y) => (((x + y) / 16) % 2 == 0) ? new Color(1f, 0.92f, 0.65f) : new Color(0.12f, 0.12f, 0.12f)); break;
                case "doorpanel": t = Gen(128, (x, y) => DoorPx(x, y, 128)); break;
                case "server": t = Gen(128, (x, y) => ServerPx(x, y, 128)); break;
                case "photo": t = Gen(128, (x, y) => PhotoPx(x, y, 128), false); break;
                default: t = Gen(4, (x, y) => Color.white); break;
            }
            t.name = "HT_Tex_" + key;
            Textures[key] = t;
            return t;
        }

        private static Texture2D Gen(int size, System.Func<int, int, Color> f, bool repeat = true)
        {
            var t = new Texture2D(size, size, TextureFormat.RGBA32, true);
            var px = new Color[size * size];
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                    px[y * size + x] = f(x, y);
            t.SetPixels(px);
            t.wrapMode = repeat ? TextureWrapMode.Repeat : TextureWrapMode.Clamp;
            t.filterMode = FilterMode.Trilinear;
            t.anisoLevel = 4;
            t.Apply(true);
            return t;
        }

        private static float Hash(int x, int y)
        {
            unchecked
            {
                int h = x * 374761393 + y * 668265263;
                h = (h ^ (h >> 13)) * 1274126177;
                return ((h ^ (h >> 16)) & 0xFFFF) / 65535f;
            }
        }

        private static float ValueNoise(float x, float y)
        {
            int xi = Mathf.FloorToInt(x), yi = Mathf.FloorToInt(y);
            float fx = x - xi, fy = y - yi;
            fx = fx * fx * (3 - 2 * fx); fy = fy * fy * (3 - 2 * fy);
            float a = Hash(xi, yi), b = Hash(xi + 1, yi), c = Hash(xi, yi + 1), d = Hash(xi + 1, yi + 1);
            return Mathf.Lerp(Mathf.Lerp(a, b, fx), Mathf.Lerp(c, d, fx), fy);
        }

        private static Color PanelPx(int x, int y, int s)
        {
            float n = 0.96f + Hash(x, y) * 0.04f;
            bool seam = x < 2 || y < 2;
            bool shadow = x == 2 || y == 2;
            float v = seam ? 0.62f : (shadow ? 0.85f : 1f);
            return new Color(v * n, v * n, v * n);
        }

        private static Color TilePx(int x, int y, int s)
        {
            int half = s / 2;
            bool grout = (x % half) < 2 || (y % half) < 2;
            float n = 0.93f + Hash(x / 3, y / 3) * 0.07f;
            float tileTone = 0.95f + Hash(x / half, y / half) * 0.05f;
            float v = grout ? 0.55f : n * tileTone;
            return new Color(v, v, v);
        }

        private static Color CeilingPx(int x, int y, int s)
        {
            bool grid = x < 3 || y < 3;
            float dots = Hash(x, y) > 0.93f ? 0.82f : 1f;
            float v = grid ? 0.6f : dots;
            return new Color(v, v, v);
        }

        private static Color ConcretePx(int x, int y)
        {
            float n = ValueNoise(x / 32f, y / 32f) * 0.5f + ValueNoise(x / 8f, y / 8f) * 0.3f + Hash(x, y) * 0.2f;
            float v = 0.75f + n * 0.3f;
            if (Hash(x / 2, y / 2) > 0.995f) v *= 0.6f;
            return new Color(v, v, v * 0.98f);
        }

        private static Color DoorPx(int x, int y, int s)
        {
            bool border = x < 6 || x > s - 7 || y < 6 || y > s - 7;
            bool window = x > s * 0.3f && x < s * 0.7f && y > s * 0.62f && y < s * 0.85f;
            float n = 0.95f + Hash(x, y) * 0.05f;
            float v = border ? 0.7f : (window ? 0.35f : n);
            return new Color(v, v, v);
        }

        private static Color ServerPx(int x, int y, int s)
        {
            int row = y / 16;
            bool slotEdge = (y % 16) < 2;
            bool led = (y % 16) == 8 && (x % 24) > 18 && (x % 24) < 22;
            if (led) return Hash(x / 24, row) > 0.4f ? new Color(0.4f, 0.8f, 1f) : new Color(0.3f, 1f, 0.5f);
            float v = slotEdge ? 0.25f : 0.55f + Hash(x / 8, row) * 0.1f;
            return new Color(v, v, v);
        }

        private static Color PhotoPx(int x, int y, int s)
        {
            float fx = x / (float)s, fy = y / (float)s;
            if (fx < 0.05f || fx > 0.95f || fy < 0.05f || fy > 0.95f) return new Color(0.95f, 0.94f, 0.9f);
            // warm sunset background
            Color bg = Color.Lerp(new Color(0.85f, 0.6f, 0.42f), new Color(0.98f, 0.85f, 0.62f), fy);
            if (fy < 0.3f) bg = new Color(0.45f, 0.5f, 0.35f);
            // three figures: two adults, one child
            float[] cx = { 0.32f, 0.5f, 0.68f };
            float[] hgt = { 0.72f, 0.52f, 0.7f };
            for (int i = 0; i < 3; i++)
            {
                float dx = fx - cx[i];
                float headY = hgt[i];
                float r = i == 1 ? 0.05f : 0.065f;
                if (dx * dx + (fy - headY) * (fy - headY) < r * r) return new Color(0.35f, 0.25f, 0.2f);
                if (Mathf.Abs(dx) < r * 1.4f && fy < headY - r && fy > 0.12f) return new Color(0.22f, 0.24f, 0.3f);
            }
            return bg;
        }

        // ---------------- Box mesh with metre-scaled UVs ----------------

        public Mesh BoxMesh(Vector3 size)
        {
            string key = size.x.ToString("F2") + "_" + size.y.ToString("F2") + "_" + size.z.ToString("F2");
            if (Meshes.TryGetValue(key, out var mesh) && mesh != null) return mesh;
            mesh = new Mesh { name = "HT_Box_" + key };
            Vector3 h = size * 0.5f;
            var verts = new List<Vector3>(24);
            var norms = new List<Vector3>(24);
            var uvs = new List<Vector2>(24);
            var tris = new List<int>(36);
            void Face(Vector3 n, Vector3 r, Vector3 u, float hn, float hr, float hu)
            {
                int i0 = verts.Count;
                Vector3 c = n * hn;
                Vector3[] q = { c - r * hr - u * hu, c - r * hr + u * hu, c + r * hr + u * hu, c + r * hr - u * hu };
                foreach (var v in q)
                {
                    verts.Add(v);
                    norms.Add(n);
                    uvs.Add(new Vector2(Vector3.Dot(v, r) + hr, Vector3.Dot(v, u) + hu));
                }
                tris.Add(i0); tris.Add(i0 + 1); tris.Add(i0 + 2);
                tris.Add(i0); tris.Add(i0 + 2); tris.Add(i0 + 3);
            }
            Face(Vector3.right, Vector3.forward, Vector3.up, h.x, h.z, h.y);
            Face(Vector3.left, Vector3.back, Vector3.up, h.x, h.z, h.y);
            Face(Vector3.forward, Vector3.left, Vector3.up, h.z, h.x, h.y);
            Face(Vector3.back, Vector3.right, Vector3.up, h.z, h.x, h.y);
            Face(Vector3.up, Vector3.right, Vector3.forward, h.y, h.x, h.z);
            Face(Vector3.down, Vector3.right, Vector3.back, h.y, h.x, h.z);
            mesh.SetVertices(verts);
            mesh.SetNormals(norms);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateBounds();
            mesh.RecalculateTangents();
            Meshes[key] = mesh;
            return mesh;
        }
    }
}
