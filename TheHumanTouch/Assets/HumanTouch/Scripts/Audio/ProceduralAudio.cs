using System;
using System.Collections.Generic;
using UnityEngine;

namespace HumanTouch
{
    /// <summary>
    /// Synthesizes every sound in the game at runtime, so the project needs no audio files.
    /// Clips are generated lazily and cached.
    /// </summary>
    public static class ProceduralAudio
    {
        public const int Rate = 44100;
        private static readonly Dictionary<string, AudioClip> cache = new Dictionary<string, AudioClip>();
        private static System.Random rng = new System.Random(1337);

        private static float Noise() => (float)(rng.NextDouble() * 2.0 - 1.0);
        private static float Sin(double t, double f) => (float)Math.Sin(2.0 * Math.PI * f * t);
        private static float Square(double t, double f) => Math.Sin(2.0 * Math.PI * f * t) >= 0 ? 1f : -1f;

        private static AudioClip Make(string name, float seconds, Func<int, double, float> gen, bool normalize = true, float peak = 0.85f)
        {
            if (cache.TryGetValue(name, out var c) && c != null) return c;
            int n = Mathf.Max(1, (int)(seconds * Rate));
            var data = new float[n];
            for (int i = 0; i < n; i++) data[i] = gen(i, (double)i / Rate);
            if (normalize)
            {
                float m = 0.0001f;
                for (int i = 0; i < n; i++) m = Mathf.Max(m, Mathf.Abs(data[i]));
                float k = peak / m;
                for (int i = 0; i < n; i++) data[i] *= k;
            }
            var clip = AudioClip.Create("HT_" + name, n, 1, Rate, false);
            clip.SetData(data, 0);
            cache[name] = clip;
            return clip;
        }

        /// <summary>Makes a loop seamless by crossfading the tail into the head.</summary>
        private static AudioClip MakeLoop(string name, float seconds, Func<int, double, float> gen, float peak = 0.8f)
        {
            if (cache.TryGetValue(name, out var c) && c != null) return c;
            int n = (int)(seconds * Rate);
            int fade = Rate / 4;
            var raw = new float[n + fade];
            for (int i = 0; i < raw.Length; i++) raw[i] = gen(i, (double)i / Rate);
            var data = new float[n];
            for (int i = 0; i < n; i++) data[i] = raw[i];
            for (int i = 0; i < fade; i++)
            {
                float a = (float)i / fade;
                data[i] = raw[i] * a + raw[n + i] * (1f - a);
            }
            float m = 0.0001f;
            for (int i = 0; i < n; i++) m = Mathf.Max(m, Mathf.Abs(data[i]));
            for (int i = 0; i < n; i++) data[i] *= peak / m;
            var clip = AudioClip.Create("HT_" + name, n, 1, Rate, false);
            clip.SetData(data, 0);
            cache[name] = clip;
            return clip;
        }

        private static float Env(double t, double attack, double decay) =>
            (float)(t < attack ? t / attack : Math.Exp(-(t - attack) / decay));

        // ---------------- Loops ----------------

        public static AudioClip Hum => MakeLoop("hum", 2f, (i, t) =>
            Sin(t, 120) * 0.5f + Sin(t, 240) * 0.25f + Sin(t, 360) * 0.12f + Square(t, 120) * 0.04f + Noise() * 0.02f, 0.6f);

        private static float lpState;
        public static AudioClip VentAmbience => MakeLoop("vent", 6f, (i, t) =>
        {
            float n = Noise();
            lpState += (n - lpState) * 0.02f;
            float rumble = Sin(t, 38) * 0.3f + Sin(t, 57) * 0.15f;
            float sway = 0.8f + 0.2f * Sin(t, 0.33);
            return (lpState * 3.5f + rumble * 0.4f) * sway;
        }, 0.7f);

        private static float lpServer;
        public static AudioClip ServerHum => MakeLoop("server", 4f, (i, t) =>
        {
            float n = Noise();
            lpServer += (n - lpServer) * 0.08f;
            return Sin(t, 60) * 0.25f + Sin(t, 180) * 0.12f + Sin(t, 1250) * 0.015f + lpServer * 0.9f;
        }, 0.6f);

        public static AudioClip Flatline => MakeLoop("flatline", 2f, (i, t) => Sin(t, 980) * 0.5f, 0.35f);

        public static AudioClip Alarm => MakeLoop("alarm", 1.6f, (i, t) =>
        {
            double f = (t % 1.6) < 0.8 ? 640 : 860;
            float s = Square(t, f) * 0.35f + Sin(t, f) * 0.5f;
            return s;
        }, 0.5f);

        private static float lpDrone;
        public static AudioClip Drone => MakeLoop("drone", 12f, (i, t) =>
        {
            float n = Noise();
            lpDrone += (n - lpDrone) * 0.004f;
            float a = Sin(t, 55) * (0.5f + 0.5f * Sin(t, 0.07));
            float b = Sin(t, 55.4) * 0.4f;
            float c = Sin(t, 82.4) * (0.25f + 0.25f * Sin(t, 0.05 + 0.02));
            float d = Sin(t, 164.8) * 0.06f * (0.5f + 0.5f * Sin(t, 0.11));
            return a + b + c + d + lpDrone * 4f;
        }, 0.7f);

        public static AudioClip WarmPad => MakeLoop("warmpad", 12f, (i, t) =>
        {
            // A major add9, slow swells
            double[] f = { 110, 138.6, 164.8, 220, 246.9, 277.2 };
            float s = 0;
            for (int k = 0; k < f.Length; k++)
                s += Sin(t, f[k] * (1 + 0.0015 * Math.Sin(t * 0.3 + k))) * (0.35f + 0.25f * Sin(t, 0.06 + k * 0.013));
            return s;
        }, 0.6f);

        public static AudioClip ElevatorHum => MakeLoop("elevator", 3f, (i, t) =>
            Sin(t, 70) * 0.5f + Sin(t, 140) * 0.2f + Noise() * 0.05f, 0.6f);

        // ---------------- One shots ----------------

        public static AudioClip HeartBeep => Make("beep", 0.14f, (i, t) => Sin(t, 1000) * Env(t, 0.004, 0.05));

        public static AudioClip Footstep(int variant, bool metal)
        {
            string key = (metal ? "stepm" : "step") + variant;
            return Make(key, metal ? 0.35f : 0.18f, (i, t) =>
            {
                float thump = Sin(t, 70 + variant * 9) * Env(t, 0.002, 0.03);
                float scuff = Noise() * Env(t, 0.001, 0.012 + variant * 0.003) * 0.6f;
                float ring = metal ? (Sin(t, 410 + variant * 37) * 0.3f + Sin(t, 760 + variant * 51) * 0.2f) * Env(t, 0.001, 0.09) : 0f;
                return thump + scuff + ring;
            }, true, metal ? 0.6f : 0.5f);
        }

        public static AudioClip DoorOpen => Make("door", 1.1f, (i, t) =>
        {
            double sweep = 90 + 50 * t;
            float servo = (Square(t, sweep) * 0.12f + Sin(t, sweep * 2) * 0.2f) * (float)Math.Min(1, t * 8) * (float)Math.Max(0, 1 - t / 1.1);
            float whoosh = Noise() * 0.3f * (float)(Math.Sin(Math.PI * Math.Min(1, t / 0.9)));
            float clunk = Sin(t, 60) * Env(Math.Max(0, t - 0.95), 0.002, 0.05) * (t > 0.95 ? 1 : 0);
            return servo + whoosh + clunk;
        });

        public static AudioClip DoorSlam => Make("slam", 1.2f, (i, t) =>
            Sin(t, 48) * Env(t, 0.002, 0.25) + Noise() * Env(t, 0.001, 0.06) + Sin(t, 210) * Env(t, 0.001, 0.15) * 0.3f);

        public static AudioClip Denied => Make("denied", 0.35f, (i, t) => (Square(t, 180) * 0.4f + Sin(t, 360) * 0.2f) * (t < 0.3 ? 1 : 0));

        public static AudioClip Spark => Make("spark", 0.6f, (i, t) =>
        {
            float crackle = rng.NextDouble() < 0.06 * Math.Exp(-t * 5) ? Noise() * 1.5f : 0f;
            return crackle + Noise() * Env(t, 0.001, 0.05) * 0.8f + Sin(t, 120) * Env(t, 0.001, 0.2) * 0.2f;
        });

        public static AudioClip Glitch => Make("glitch", 0.7f, (i, t) =>
        {
            int seg = (int)(t * 22);
            double f = 200 + (seg * 7919 % 13) * 120;
            float s = (seg % 3 == 0) ? Square(t, f) : Noise();
            // crude bitcrush
            s = Mathf.Round(s * 4f) / 4f;
            return s * 0.5f * (float)(1 - t / 0.7);
        });

        public static AudioClip Blip(string voice)
        {
            switch (voice)
            {
                case "zax": return Make("blip_zax", 0.045f, (i, t) => Square(t, 880) * 0.3f * Env(t, 0.002, 0.02));
                case "drf": return Make("blip_drf", 0.07f, (i, t) => (Sin(t, 150) + Sin(t, 300) * 0.3f) * Env(t, 0.004, 0.03));
                case "guard": return Make("blip_guard", 0.06f, (i, t) => (Sin(t, 260) + Sin(t, 520) * 0.2f) * Env(t, 0.003, 0.025));
                case "pa": return Make("blip_pa", 0.05f, (i, t) => (Square(t, 520) * 0.2f + Noise() * 0.15f) * Env(t, 0.002, 0.02));
                default: return Make("blip_player", 0.05f, (i, t) => Sin(t, 480) * Env(t, 0.003, 0.02));
            }
        }

        public static AudioClip Typewriter => Make("type", 0.05f, (i, t) => Noise() * Env(t, 0.0005, 0.006) + Sin(t, 2400) * Env(t, 0.0005, 0.004) * 0.3f, true, 0.4f);

        public static AudioClip UIClick => Make("click", 0.06f, (i, t) => Sin(t, 1400) * Env(t, 0.001, 0.012), true, 0.4f);
        public static AudioClip UIHover => Make("hover", 0.04f, (i, t) => Sin(t, 2200) * Env(t, 0.001, 0.006), true, 0.2f);

        public static AudioClip Chime => Make("chime", 0.8f, (i, t) =>
            Sin(t, 880) * Env(t, 0.003, 0.25) + (t > 0.12 ? Sin(t, 1318.5) * Env(t - 0.12, 0.003, 0.3) : 0f));

        public static AudioClip ErrorBuzz => Make("error", 0.45f, (i, t) => (Square(t, 110) * 0.5f + Noise() * 0.3f) * (float)Math.Max(0, 1 - t / 0.45));

        public static AudioClip Success => Make("success", 1.4f, (i, t) =>
        {
            double[] notes = { 523.3, 659.3, 784, 1046.5 };
            float s = 0;
            for (int k = 0; k < notes.Length; k++)
            {
                double st = k * 0.11;
                if (t > st) s += Sin(t, notes[k]) * Env(t - st, 0.004, 0.35);
            }
            return s;
        });

        public static AudioClip SimonTone(int index)
        {
            double[] f = { 329.6, 440, 554.4, 659.3 };
            int k = Mathf.Clamp(index, 0, 3);
            return Make("simon" + k, 0.4f, (i, t) => (Sin(t, f[k]) + Sin(t, f[k] * 2) * 0.15f) * Env(t, 0.005, 0.18));
        }

        public static AudioClip Impact => Make("impact", 1.6f, (i, t) =>
            Sin(t, 42) * Env(t, 0.002, 0.35) + Noise() * Env(t, 0.001, 0.08) * 0.7f + Sin(t, 95) * Env(t, 0.002, 0.2) * 0.5f);

        public static AudioClip Stab => Make("stab", 1.2f, (i, t) =>
        {
            float slice = Noise() * Env(t, 0.0005, 0.03);
            float thud = Sin(t, 55) * Env(t, 0.003, 0.3);
            float ring = Sin(t, 3000) * Env(t, 0.001, 0.4) * 0.08f;
            return slice + thud + ring;
        });

        public static AudioClip Tinnitus => Make("tinnitus", 4f, (i, t) => Sin(t, 6200) * (float)Math.Exp(-t * 0.8) * 0.4f, true, 0.3f);

        public static AudioClip Heartbeat => MakeLoop("heartbeat", 1.1f, (i, t) =>
        {
            double a = t % 1.1;
            float b1 = Sin(a, 55) * Env(a, 0.005, 0.06);
            float b2 = a > 0.28 ? Sin(a - 0.28, 50) * Env(a - 0.28, 0.005, 0.07) * 0.7f : 0f;
            return b1 + b2;
        }, 0.8f);

        public static AudioClip Creak => Make("creak", 1.8f, (i, t) =>
        {
            double f = 90 + 40 * Math.Sin(t * 3.1) + 15 * Math.Sin(t * 11);
            return (Square(t, f) * 0.3f + Noise() * 0.1f) * (float)Math.Sin(Math.PI * t / 1.8) * 0.6f;
        });

        public static AudioClip DistantClank => Make("clank", 3f, (i, t) =>
        {
            float hit = (Sin(t, 180) + Sin(t, 433) * 0.6f + Sin(t, 911) * 0.3f) * Env(t, 0.002, 0.6);
            float echo = t > 0.4 ? (Sin(t - 0.4, 180) + Sin(t - 0.4, 433) * 0.5f) * Env(t - 0.4, 0.01, 0.8) * 0.35f : 0f;
            return hit + echo;
        });

        public static AudioClip Stinger => Make("stinger", 3.5f, (i, t) =>
        {
            float rise = (float)(t / 3.5);
            return (Noise() * 0.3f + Sin(t, 40 + 160 * rise * rise) * 0.6f + Sin(t, 41 + 161 * rise * rise) * 0.4f) * rise * (t > 3.3 ? (float)((3.5 - t) / 0.2) : 1f);
        });

        public static AudioClip Ding => Make("ding", 1.5f, (i, t) => Sin(t, 1174.7) * Env(t, 0.002, 0.5) + Sin(t, 1760) * Env(t, 0.002, 0.3) * 0.4f);

        public static AudioClip PowerDown => Make("powerdown", 2f, (i, t) =>
        {
            double f = 200 * Math.Exp(-t * 1.8) + 30;
            return (Sin(t, f) * 0.6f + Square(t, f) * 0.15f) * (float)Math.Max(0, 1 - t / 2);
        });

        public static AudioClip PowerUp => Make("powerup", 1.5f, (i, t) =>
        {
            double f = 40 + 260 * (t / 1.5);
            return (Sin(t, f) * 0.6f + Sin(t, f * 2) * 0.2f) * (float)Math.Min(1, t * 3) * (float)Math.Max(0, 1 - Math.Pow(t / 1.5, 4));
        });

        public static AudioClip Clunk => Make("clunk", 0.5f, (i, t) => Sin(t, 65) * Env(t, 0.002, 0.08) + Noise() * Env(t, 0.001, 0.02) * 0.6f);

        public static AudioClip Pickup => Make("pickup", 0.35f, (i, t) => (Sin(t, 600) * 0.5f + Sin(t, 900) * 0.4f) * Env(t, 0.003, 0.1) + Noise() * Env(t, 0.001, 0.01) * 0.2f);

        public static AudioClip Ratchet => Make("ratchet", 1.6f, (i, t) =>
        {
            double ph = (t * 9) % 1.0;
            return (Noise() * 0.6f + Sin(t, 800) * 0.3f) * Env(ph, 0.001, 0.02) + Sin(t, 90) * Env(Math.Max(0, t - 1.4), 0.002, 0.06) * (t > 1.4 ? 1 : 0);
        });

        public static AudioClip MetalFall => Make("metalfall", 1.4f, (i, t) =>
            (Sin(t, 320) + Sin(t, 707) * 0.6f + Sin(t, 1290) * 0.3f) * Env(t, 0.001, 0.3) +
            (t > 0.35 ? (Sin(t, 330) + Sin(t, 690) * 0.5f) * Env(t - 0.35, 0.001, 0.25) * 0.6f : 0f) +
            Noise() * Env(t, 0.001, 0.03));
    }
}
