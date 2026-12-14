using System.Collections;
using UnityEngine;

namespace HumanTouch
{
    /// <summary>Electrical spark burst: particles + crackle + brief light flash.</summary>
    public class SparkEmitter : RegisteredBehaviour<SparkEmitter>
    {
        public ParticleSystem particles;
        public Light flash;
        [Tooltip("Random idle sparks per minute (0 = only on demand).")]
        public float idleRate = 0f;

        private float nextIdle;

        private void Start()
        {
            if (flash != null) flash.enabled = false;
            nextIdle = Time.time + Random.Range(5f, 15f);
        }

        public void Burst(int count = 40, float volume = 0.8f)
        {
            if (particles != null) particles.Emit(count);
            AudioManager.Instance?.PlayAt(ProceduralAudio.Spark, transform.position, volume, Random.Range(0.9f, 1.15f), 16f);
            if (flash != null && isActiveAndEnabled) StartCoroutine(Flash());
        }

        private IEnumerator Flash()
        {
            flash.enabled = true;
            for (int i = 0; i < 3; i++)
            {
                flash.intensity = Random.Range(1.5f, 4f);
                yield return new WaitForSeconds(0.04f);
            }
            flash.enabled = false;
        }

        private void Update()
        {
            if (idleRate <= 0f) return;
            if (Time.time >= nextIdle)
            {
                nextIdle = Time.time + 60f / idleRate * Random.Range(0.5f, 1.5f);
                Burst(Random.Range(8, 20), 0.4f);
            }
        }
    }
}
