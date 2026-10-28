using UnityEngine;

// Visual projectile only: connect your game's damage/pooling system via Launch and Despawn.
[DisallowMultipleComponent]
public sealed class PhoenixFeatherProjectile : MonoBehaviour
{
    public Material featherMaterial;
    public Material sparkMaterial;
    [Min(0)] public float speed = 9f;
    [Min(.05f)] public float lifetime = 2.5f;
    [Min(.05f)] public float featherLength = 1.8f;
    public bool moveAutomatically = true;
    public bool destroyOnExpiry = true;
    public bool useUnscaledTime;
    Transform visual;
    Mesh mesh;
    ParticleSystem embers;
    ParticleSystem wake;
    MaterialPropertyBlock block;
    MeshRenderer body;
    float age;
    static readonly int TintId = Shader.PropertyToID("_Tint");

    void Awake()
    {
        if (!featherMaterial || !sparkMaterial) { enabled = false; return; }
        block = new MaterialPropertyBlock();
        var obj = new GameObject("Burning Feather"); obj.layer = gameObject.layer;
        visual = obj.transform; visual.SetParent(transform, false);
        mesh = new Mesh { name = "Phoenix feather quad" };
        mesh.vertices = new[] {new Vector3(-.5f,-.25f,0),new Vector3(.5f,-.25f,0),new Vector3(.5f,.25f,0),new Vector3(-.5f,.25f,0)};
        mesh.uv = new[] {new Vector2(0,0),new Vector2(1,0),new Vector2(1,1),new Vector2(0,1)};
        mesh.colors = new[] {Color.white,Color.white,Color.white,Color.white};
        mesh.triangles = new[] {0,1,2,0,2,3}; mesh.RecalculateBounds();
        obj.AddComponent<MeshFilter>().sharedMesh = mesh;
        body = obj.AddComponent<MeshRenderer>(); body.sharedMaterial = featherMaterial; body.sortingOrder = 40;
        body.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; body.receiveShadows = false;
        embers = MakeTrail("Phoenix embers", 35, .045f, .4f);
        wake = MakeTrail("Flame wake", 50, .19f, .17f);
    }
    ParticleSystem MakeTrail(string label, float rate, float size, float life)
    {
        var obj = new GameObject(label); obj.layer = gameObject.layer; obj.transform.SetParent(transform,false);
        var ps = obj.AddComponent<ParticleSystem>(); ps.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
        var m=ps.main; m.loop=true; m.playOnAwake=false; m.simulationSpace=ParticleSystemSimulationSpace.World;
        m.startLifetime=new ParticleSystem.MinMaxCurve(life*.6f,life); m.startSize=new ParticleSystem.MinMaxCurve(size*.5f,size);
        m.startSpeed=new ParticleSystem.MinMaxCurve(.08f,.45f); m.maxParticles=128; m.startColor=new Color(1,.65f,.15f,1); m.useUnscaledTime=useUnscaledTime;
        var emission=ps.emission; emission.rateOverTime=rate;
        var shape=ps.shape; shape.shapeType=ParticleSystemShapeType.Sphere; shape.radius=.055f;
        var color=ps.colorOverLifetime; color.enabled=true; var g=new Gradient();
        g.SetKeys(new[]{new GradientColorKey(new Color(1,.9f,.4f),0),new GradientColorKey(new Color(1,.16f,.015f),1)},new[]{new GradientAlphaKey(.8f,0),new GradientAlphaKey(0,1)});color.color=g;
        var s=ps.sizeOverLifetime;s.enabled=true;s.size=new ParticleSystem.MinMaxCurve(1,AnimationCurve.Linear(0,1,1,0));
        var r=ps.GetComponent<ParticleSystemRenderer>();r.sharedMaterial=sparkMaterial;r.sortingOrder=39;
        return ps;
    }
    void OnEnable()
    {
        age=0;
        if(embers) { embers.Clear(); embers.Play(); }
        if(wake) { wake.Clear(); wake.Play(); }
    }
    /// <summary>Position at the muzzle before enabling/launching. XY direction, +X by default.</summary>
    public void Launch(Vector2 direction, float unitsPerSecond = 9f)
    {
        if(direction.sqrMagnitude>.0001f) transform.rotation=Quaternion.Euler(0,0,Mathf.Atan2(direction.y,direction.x)*Mathf.Rad2Deg);
        speed=Mathf.Max(0,unitsPerSecond); age=0;
        if(!gameObject.activeSelf) gameObject.SetActive(true);
        if(embers) { embers.Clear(); embers.Play(); }
        if(wake) { wake.Clear(); wake.Play(); }
    }
    void Update()
    {
        float dt=useUnscaledTime?Time.unscaledDeltaTime:Time.deltaTime; age+=dt;
        if(moveAutomatically) transform.position+=transform.right*(speed*dt);
        if(visual)
        {
            visual.localScale=Vector3.one*featherLength;
            visual.localRotation=Quaternion.Euler(0,0,Mathf.Sin(age*24)*3);
            float fade=Mathf.Clamp01((lifetime-age)/.18f);
            block.SetColor(TintId,new Color(1,1,1,fade));body.SetPropertyBlock(block);
            embers.transform.localPosition=new Vector3(-featherLength*.35f,0,0);
            wake.transform.localPosition=new Vector3(-featherLength*.3f,0,0);
        }
        if(age>=lifetime) Despawn();
    }
    public void Despawn() { if(destroyOnExpiry) Destroy(gameObject); else gameObject.SetActive(false); }
    void OnDisable()
    {
        if(embers) embers.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
        if(wake) wake.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
    }
    void OnDestroy() { if(mesh) Destroy(mesh); }
}
