using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(ParticleSystem))]
public sealed class ThunderDrawDown : MonoBehaviour
{
    [Min(0.01f)] public float drawDuration = 0.12f;
    static readonly int RevealId = Shader.PropertyToID("_Reveal");
    ParticleSystem clock;
    ParticleSystemRenderer[] bolts;
    float[] delays;
    MaterialPropertyBlock block;

    void Awake()
    {
        clock = GetComponent<ParticleSystem>();
        var all = GetComponentsInChildren<ParticleSystemRenderer>(true);
        var selected = new System.Collections.Generic.List<ParticleSystemRenderer>();
        var starts = new System.Collections.Generic.List<float>();
        foreach (var renderer in all)
        {
            if (!renderer.sharedMaterial || !renderer.sharedMaterial.HasProperty(RevealId)) continue;
            selected.Add(renderer);
            starts.Add(renderer.GetComponent<ParticleSystem>().main.startDelay.constant);
        }
        bolts = selected.ToArray(); delays = starts.ToArray();
        block = new MaterialPropertyBlock();
    }
    void OnEnable() { if (bolts != null) Apply(0); }
    void LateUpdate()
    {
        // Use particle time so pooling, Stop/Play, simulationSpeed and pause stay in sync.
        if (clock && clock.isPlaying) Apply(clock.time);
    }
    void Apply(float time)
    {
        for (int i = 0; i < bolts.Length; i++)
        {
            bolts[i].GetPropertyBlock(block);
            block.SetFloat(RevealId, Mathf.Clamp01((time - delays[i]) / Mathf.Max(.01f, drawDuration)));
            bolts[i].SetPropertyBlock(block);
        }
    }
    void OnDisable() { if (bolts != null) Apply(0); }
}
