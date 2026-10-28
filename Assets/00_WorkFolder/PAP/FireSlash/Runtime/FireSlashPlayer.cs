using UnityEngine;
namespace UISeize.FireVfx
{
    public sealed class FireSlashPlayer : MonoBehaviour
    {
        public bool playOnEnable = true;
        public bool loop;
        [Min(.5f)] public float interval = 1.5f;
        float elapsed;
        ParticleSystem[] systems;
        void Awake() { systems = GetComponentsInChildren<ParticleSystem>(true); }
        void OnEnable() { if (playOnEnable) Play(); }
        [ContextMenu("Play Fire Slash")]
        public void Play()
        {
            if (systems == null) systems = GetComponentsInChildren<ParticleSystem>(true);
            elapsed = 0;
            foreach (var ps in systems) { ps.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear); ps.Play(false); }
        }
        void Update() { if (loop && (elapsed += Time.deltaTime) >= Mathf.Max(.5f, interval)) Play(); }
        void OnDisable() { if (systems != null) foreach (var ps in systems) if (ps) ps.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear); }
    }
}
