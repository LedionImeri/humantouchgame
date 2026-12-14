using UnityEngine;

namespace HumanTouch
{
    public enum LoopSound { None, Hum, Vent, Server, Alarm, Flatline, Drone, Elevator }

    /// <summary>
    /// Placed by the facility builder. Creates its procedural looping AudioSource at runtime
    /// (procedural clips can't be serialized into the scene).
    /// </summary>
    public class SoundEmitter : RegisteredBehaviour<SoundEmitter>
    {
        public LoopSound sound = LoopSound.Hum;
        [Range(0f, 1f)] public float volume = 0.3f;
        public float maxDistance = 10f;
        public bool playOnStart = true;
        public bool spatial = true;
        public SoundCategory category = SoundCategory.Ambience;

        private AudioSource source;

        public static AudioClip ClipFor(LoopSound s)
        {
            switch (s)
            {
                case LoopSound.Hum: return ProceduralAudio.Hum;
                case LoopSound.Vent: return ProceduralAudio.VentAmbience;
                case LoopSound.Server: return ProceduralAudio.ServerHum;
                case LoopSound.Alarm: return ProceduralAudio.Alarm;
                case LoopSound.Flatline: return ProceduralAudio.Flatline;
                case LoopSound.Drone: return ProceduralAudio.Drone;
                case LoopSound.Elevator: return ProceduralAudio.ElevatorHum;
                default: return null;
            }
        }

        private void Start()
        {
            if (playOnStart) Play();
        }

        public void Play()
        {
            if (source == null)
                source = AudioManager.CreateLoop(transform, ClipFor(sound), volume, maxDistance, category, spatial);
            else if (!source.isPlaying) source.Play();
        }

        public void Stop()
        {
            if (source != null) source.Stop();
        }

        public void SetVolume(float v)
        {
            volume = v;
            if (source != null) AudioManager.SetLoopVolume(source, v);
        }

        public bool IsPlaying => source != null && source.isPlaying;
    }
}
