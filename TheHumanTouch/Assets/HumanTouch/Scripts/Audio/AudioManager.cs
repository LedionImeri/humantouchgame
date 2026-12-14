using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace HumanTouch
{
    public enum SoundCategory { Sfx, Music, Ambience, Voice, UI }

    /// <summary>
    /// Central audio: pooled one-shots (spatial or 2D), managed loops, music crossfades and ducking.
    /// All clips are procedural (see <see cref="ProceduralAudio"/>).
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        private static readonly List<ManagedAudio> managed = new List<ManagedAudio>();
        private readonly List<AudioSource> pool = new List<AudioSource>();
        private AudioSource musicA, musicB, ui;
        private bool musicOnA = true;
        private float musicTarget = 0f;
        private Coroutine musicFade;
        private float duck = 1f;

        public static void Register(ManagedAudio m) { if (!managed.Contains(m)) managed.Add(m); }
        public static void Unregister(ManagedAudio m) => managed.Remove(m);

        public static float CategoryVolume(SoundCategory c)
        {
            float d = Instance != null ? Instance.duck : 1f;
            switch (c)
            {
                case SoundCategory.Music: return GameSettings.Music;
                case SoundCategory.UI: return GameSettings.Sfx;
                case SoundCategory.Voice: return GameSettings.Sfx;
                default: return GameSettings.Sfx * d;
            }
        }

        public static AudioManager Ensure()
        {
            if (Instance != null) return Instance;
            var go = new GameObject("HT_AudioManager");
            return go.AddComponent<AudioManager>();
        }

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            musicA = MakeChild2D("MusicA", SoundCategory.Music);
            musicB = MakeChild2D("MusicB", SoundCategory.Music);
            musicA.loop = musicB.loop = true;
            ui = MakeChild2D("UI", SoundCategory.UI);
            ui.ignoreListenerPause = true;
            for (int i = 0; i < 24; i++) pool.Add(MakePooled(i));
        }

        private void OnDestroy() { if (Instance == this) Instance = null; }

        private AudioSource MakeChild2D(string n, SoundCategory c)
        {
            var go = new GameObject(n);
            go.transform.SetParent(transform, false);
            var s = go.AddComponent<AudioSource>();
            s.playOnAwake = false;
            s.spatialBlend = 0f;
            return s;
        }

        private AudioSource MakePooled(int i)
        {
            var go = new GameObject("OneShot" + i);
            go.transform.SetParent(transform, false);
            var s = go.AddComponent<AudioSource>();
            s.playOnAwake = false;
            s.rolloffMode = AudioRolloffMode.Linear;
            s.dopplerLevel = 0f;
            return s;
        }

        private AudioSource FreeSource()
        {
            foreach (var s in pool) if (!s.isPlaying) return s;
            var n = MakePooled(pool.Count);
            pool.Add(n);
            return n;
        }

        /// <summary>Plays a spatial one-shot at a world position.</summary>
        public AudioSource PlayAt(AudioClip clip, Vector3 pos, float volume = 1f, float pitch = 1f, float maxDistance = 20f, SoundCategory cat = SoundCategory.Sfx)
        {
            if (clip == null) return null;
            var s = FreeSource();
            s.transform.position = pos;
            s.clip = clip;
            s.spatialBlend = 1f;
            s.minDistance = 1f;
            s.maxDistance = Mathf.Max(2f, maxDistance);
            s.pitch = pitch;
            s.volume = volume * CategoryVolume(cat);
            s.loop = false;
            s.ignoreListenerPause = false;
            s.Play();
            return s;
        }

        /// <summary>Plays a non-spatial one-shot.</summary>
        public AudioSource Play2D(AudioClip clip, float volume = 1f, float pitch = 1f, SoundCategory cat = SoundCategory.Sfx)
        {
            if (clip == null) return null;
            if (cat == SoundCategory.UI)
            {
                ui.pitch = pitch;
                ui.PlayOneShot(clip, volume * CategoryVolume(cat));
                return ui;
            }
            var s = FreeSource();
            s.clip = clip;
            s.spatialBlend = 0f;
            s.pitch = pitch;
            s.volume = volume * CategoryVolume(cat);
            s.loop = false;
            s.ignoreListenerPause = false;
            s.Play();
            return s;
        }

        public void UI(AudioClip clip, float vol = 1f) => Play2D(clip, vol, 1f, SoundCategory.UI);

        /// <summary>Creates a persistent looping source attached to a transform.</summary>
        public static AudioSource CreateLoop(Transform parent, AudioClip clip, float volume, float maxDistance = 12f, SoundCategory cat = SoundCategory.Ambience, bool spatial = true)
        {
            var go = new GameObject("Loop_" + (clip != null ? clip.name : "none"));
            go.transform.SetParent(parent, false);
            var s = go.AddComponent<AudioSource>();
            s.clip = clip;
            s.loop = true;
            s.playOnAwake = false;
            s.spatialBlend = spatial ? 1f : 0f;
            s.rolloffMode = AudioRolloffMode.Linear;
            s.minDistance = 1f;
            s.maxDistance = maxDistance;
            s.dopplerLevel = 0f;
            var m = go.AddComponent<ManagedAudio>();
            m.category = cat;
            m.baseVolume = volume;
            m.Apply();
            if (clip != null) { s.time = Random.Range(0f, clip.length * 0.9f); s.Play(); }
            return s;
        }

        public static void SetLoopVolume(AudioSource s, float baseVolume)
        {
            if (s == null) return;
            var m = s.GetComponent<ManagedAudio>();
            if (m != null) { m.baseVolume = baseVolume; m.Apply(); }
            else s.volume = baseVolume;
        }

        public void RefreshVolumes()
        {
            for (int i = managed.Count - 1; i >= 0; i--)
            {
                if (managed[i] == null) { managed.RemoveAt(i); continue; }
                managed[i].Apply();
            }
            ApplyMusicVolumes(musicOnA ? 1f : 0f);
        }

        /// <summary>Ducks world SFX/ambience (0..1) - used for cinematic silence.</summary>
        public void SetDuck(float value)
        {
            duck = Mathf.Clamp01(value);
            RefreshVolumes();
        }

        public IEnumerator DuckTo(float target, float seconds)
        {
            float start = duck;
            for (float t = 0; t < seconds; t += Time.unscaledDeltaTime)
            {
                SetDuck(Mathf.Lerp(start, target, t / seconds));
                yield return null;
            }
            SetDuck(target);
        }

        // ---------------- Music ----------------

        public void PlayMusic(AudioClip clip, float volume = 0.5f, float fade = 3f)
        {
            var cur = musicOnA ? musicA : musicB;
            musicTarget = volume;
            if (cur.clip == clip && cur.isPlaying)
            {
                if (musicFade != null) StopCoroutine(musicFade);
                musicFade = StartCoroutine(FadeSource(cur, volume, fade, false));
                return;
            }
            var next = musicOnA ? musicB : musicA;
            musicOnA = !musicOnA;
            next.clip = clip;
            next.volume = 0f;
            next.Play();
            if (musicFade != null) StopCoroutine(musicFade);
            StartCoroutine(FadeSource(cur, 0f, fade, true));
            musicFade = StartCoroutine(FadeSource(next, volume, fade, false));
        }

        public void StopMusic(float fade = 2f)
        {
            musicTarget = 0f;
            if (musicFade != null) StopCoroutine(musicFade);
            musicFade = StartCoroutine(FadeSource(musicOnA ? musicA : musicB, 0f, fade, true));
        }

        private void ApplyMusicVolumes(float unused)
        {
            var cur = musicOnA ? musicA : musicB;
            if (cur.isPlaying) cur.volume = musicTarget * GameSettings.Music;
        }

        /// <summary>Fades a music source to a base volume (scaled by the music setting).</summary>
        private IEnumerator FadeSource(AudioSource s, float targetBase, float seconds, bool stopAtEnd)
        {
            float start = s.volume;
            float end = targetBase * GameSettings.Music;
            for (float t = 0; t < seconds; t += Time.unscaledDeltaTime)
            {
                s.volume = Mathf.Lerp(start, end, t / seconds);
                yield return null;
            }
            s.volume = end;
            if (stopAtEnd && end <= 0.0001f) s.Stop();
        }
    }
}
