using UnityEngine;

namespace HumanTouch
{
    /// <summary>Remembers a source's base volume and category so settings can rescale it.</summary>
    public class ManagedAudio : MonoBehaviour
    {
        public SoundCategory category = SoundCategory.Sfx;
        public float baseVolume = 1f;
        [System.NonSerialized] public AudioSource source;

        private void Awake()
        {
            source = GetComponent<AudioSource>();
            AudioManager.Register(this);
            Apply();
        }

        private void OnDestroy() => AudioManager.Unregister(this);

        public void Apply()
        {
            if (source == null) source = GetComponent<AudioSource>();
            if (source != null) source.volume = baseVolume * AudioManager.CategoryVolume(category);
        }
    }
}
