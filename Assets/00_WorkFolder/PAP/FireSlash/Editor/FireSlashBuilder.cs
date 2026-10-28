using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace UISeize.FireVfx.Editor
{
    public static class FireSlashBuilder
    {
        const string Root = "Assets/00_WorkFolder/PAP/FireSlash";
        [MenuItem("Tools/Fire Slash/Rebuild Prefabs")]
        public static void Build()
        {
            Directory.CreateDirectory(Root + "/Textures"); Directory.CreateDirectory(Root + "/Materials");
            Directory.CreateDirectory(Root + "/Prefabs"); Directory.CreateDirectory(Root + "/Demo");
            AssetDatabase.Refresh();
            Texture2D slash = Texture("FireCrescent", false), ember = Texture("Ember", true);
            var shader = Shader.Find("UISeize/FireSlashWorld");
            if (!shader) throw new System.Exception("FireSlashWorld shader missing");
            var slashMat = Material("FireCrescent", slash, shader);
            var emberMat = Material("Ember", ember, shader);
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
            var prior = SceneManager.GetActiveScene();
            var root = new GameObject("FireSlash_World"); SceneManager.MoveGameObjectToScene(root, scene);
            root.AddComponent<FireSlashPlayer>();
            Ribbon(root, "01_HotBlade", slashMat, 5.3f, .34f, 0, new Color(1, .9f, .65f), -85);
            Ribbon(root, "02_FireWake", slashMat, 5f, .48f, .045f, new Color(1, .32f, .045f), -65);
            Ribbon(root, "03_OuterFlame", slashMat, 5.6f, .38f, .025f, new Color(1, .48f, .08f), -105);
            var embers = System(root, "04_Embers", emberMat, .8f, .09f, new Color(1,.55f,.09f), 52);
            var main = embers.main; main.startLifetime = new ParticleSystem.MinMaxCurve(.25f,.75f);
            main.startSize = new ParticleSystem.MinMaxCurve(.035f,.105f); main.startSpeed = new ParticleSystem.MinMaxCurve(1f,4f);
            main.gravityModifier = .18f;
            var shape = embers.shape; shape.enabled = true; shape.shapeType = ParticleSystemShapeType.Circle;
            shape.radius = 1.85f; shape.radiusThickness = .3f; shape.arc = 145; shape.rotation = new Vector3(0,0,-70);
            var sparkRenderer = embers.GetComponent<ParticleSystemRenderer>(); sparkRenderer.renderMode = ParticleSystemRenderMode.Stretch;
            sparkRenderer.lengthScale = 1.7f; sparkRenderer.velocityScale = .08f;
            var flash = System(root, "05_Ignition", emberMat, .14f, 1.9f, new Color(1,.48f,.08f,.65f), 1);
            flash.transform.localPosition = new Vector3(1.7f,0,0);
            PrefabUtility.SaveAsPrefabAsset(root, Root + "/Prefabs/FireSlash_World.prefab");
            root.GetComponent<FireSlashPlayer>().loop = true;
            var camObj = new GameObject("Camera"); SceneManager.MoveGameObjectToScene(camObj, scene);
            var cam = camObj.AddComponent<Camera>(); cam.transform.position = new Vector3(.6f,0,-10);
            cam.orthographic = true; cam.orthographicSize = 3.7f; cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(.018f,.025f,.045f);
            EditorSceneManager.SaveScene(scene, Root + "/Demo/FireSlashDemo.unity");
            // Save a deterministic particle simulation for a real Unity-rendered preview.
            foreach (var ps in root.GetComponentsInChildren<ParticleSystem>()) { ps.useAutoRandomSeed = false; ps.randomSeed = 123; ps.Simulate(.14f, false, true, true); }
            var rt = new RenderTexture(960,720,24); cam.targetTexture = rt; cam.Render();
            var previousRT = RenderTexture.active; RenderTexture.active = rt;
            var screenshot = new Texture2D(960,720,TextureFormat.RGB24,false);
            screenshot.ReadPixels(new Rect(0,0,960,720),0,0); screenshot.Apply();
            File.WriteAllBytes(Root + "/Demo/Preview.png", screenshot.EncodeToPNG());
            RenderTexture.active = previousRT; cam.targetTexture = null; rt.Release(); Object.DestroyImmediate(rt); Object.DestroyImmediate(screenshot);
            Validate(Root + "/Prefabs/FireSlash_World.prefab");
            EditorSceneManager.CloseScene(scene,true);
            if (prior.IsValid() && prior.isLoaded) SceneManager.SetActiveScene(prior);
            AssetDatabase.SaveAssets(); AssetDatabase.Refresh();
            Debug.Log("FIRE_SLASH_BUILD_OK: world prefab, materials, textures, demo and preview created.");
        }
        static void Validate(string path)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (!prefab || !prefab.GetComponent<FireSlashPlayer>()) throw new System.Exception("Invalid prefab: " + path);
            var systems = prefab.GetComponentsInChildren<ParticleSystem>();
            if (systems.Length != 5) throw new System.Exception("Expected five particle layers");
            foreach (var ps in systems) if (!ps.GetComponent<ParticleSystemRenderer>().sharedMaterial) throw new System.Exception("Missing material");
        }
        static ParticleSystem System(GameObject root, string name, Material mat, float life, float sizeValue, Color tint, short count)
        {
            var obj = new GameObject(name); obj.transform.SetParent(root.transform,false);
            var ps = obj.AddComponent<ParticleSystem>(); ps.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = ps.main; main.duration = 1; main.loop = false; main.playOnAwake = false;
            main.startLifetime = life; main.startSpeed = 0; main.startSize = sizeValue; main.startColor = tint;
            main.maxParticles = 128; main.simulationSpace = ParticleSystemSimulationSpace.Local;
            var emission = ps.emission; emission.rateOverTime = 0; emission.SetBursts(new[] { new ParticleSystem.Burst(0,count) });
            var shape = ps.shape; shape.enabled = false;
            var color = ps.colorOverLifetime; color.enabled = true; var g = new Gradient();
            g.SetKeys(new[] { new GradientColorKey(Color.white,0), new GradientColorKey(new Color(1,.45f,.1f),1) },
                new[] { new GradientAlphaKey(0,0),new GradientAlphaKey(1,.08f),new GradientAlphaKey(.8f,.3f),new GradientAlphaKey(0,1) }); color.color = g;
            var size = ps.sizeOverLifetime; size.enabled = true; size.size = new ParticleSystem.MinMaxCurve(1,AnimationCurve.Linear(0,.82f,1,1.15f));
            var renderer = ps.GetComponent<ParticleSystemRenderer>(); renderer.sharedMaterial = mat;
            renderer.sortingOrder = 30; renderer.alignment = ParticleSystemRenderSpace.Local;
            return ps;
        }
        static void Ribbon(GameObject root, string name, Material mat, float size, float life, float delay, Color color, float angle)
        {
            var ps = System(root,name,mat,life,size,color,1); var main = ps.main;
            main.startDelay = delay; main.startRotation = angle*Mathf.Deg2Rad;
            var rotation = ps.rotationOverLifetime; rotation.enabled = true; rotation.z = new ParticleSystem.MinMaxCurve(140f * Mathf.Deg2Rad / life, AnimationCurve.Linear(0, 2, 1, 0));
        }
        static Material Material(string name, Texture2D tex, Shader shader)
        {
            string path = Root + "/Materials/"+name+".mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (!mat) { mat = new Material(shader); AssetDatabase.CreateAsset(mat,path); }
            mat.shader = shader; mat.mainTexture = tex; EditorUtility.SetDirty(mat); return mat;
        }
        static Texture2D Texture(string name, bool spark)
        {
            const int n = 512; var tex = new Texture2D(n,n,TextureFormat.RGBA32,false);
            var pixels = new Color[n*n];
            for (int y=0;y<n;y++) for (int x=0;x<n;x++)
            {
                float px=(x+.5f)/n*2-1, py=(y+.5f)/n*2-1;
                float r=Mathf.Sqrt(px*px+py*py), a=Mathf.Atan2(py,px);
                Color c;
                if(spark) { float alpha=Mathf.Pow(Mathf.Clamp01(1-r),3); c=new Color(1,.85f,.5f,alpha); }
                else
                {
                    float u=(a+1.35f)/2.7f;
                    float taper=u>0&&u<1 ? Mathf.Pow(Mathf.Sin(u*Mathf.PI),.65f) : 0;
                    float noise=Mathf.PerlinNoise(a*7+20,r*18+5);
                    float center=.72f+.025f*Mathf.Sin(a*8);
                    float thick=.155f*taper;
                    float d=center-r;
                    float body=Mathf.Clamp01(1-Mathf.Abs(d)/Mathf.Max(.001f,thick));
                    float core=Mathf.Exp(-Mathf.Pow(d/Mathf.Max(.002f,.014f*taper),2));
                    float flame=Mathf.Clamp01(1-Mathf.Abs(d-.06f)/Mathf.Max(.001f,thick*1.6f)) * Mathf.Clamp01((noise-.35f)*2.5f);
                    float alpha=Mathf.Clamp01(body*.8f+core+flame*.65f)*Mathf.Clamp01(taper*8);
                    c=Color.Lerp(new Color(1,.09f,.004f),new Color(1,.62f,.06f),body);
                    c=Color.Lerp(c,new Color(1,.96f,.72f),core); c.a=alpha;
                }
                pixels[y*n+x]=c;
            }
            tex.SetPixels(pixels); tex.Apply(); string path=Root+"/Textures/"+name+".png";
            File.WriteAllBytes(path,tex.EncodeToPNG()); Object.DestroyImmediate(tex); AssetDatabase.ImportAsset(path);
            var importer=(TextureImporter)AssetImporter.GetAtPath(path); importer.alphaIsTransparency=true;
            importer.wrapMode=TextureWrapMode.Clamp; importer.mipmapEnabled=false; importer.textureCompression=TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport(); return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }
    }
}

