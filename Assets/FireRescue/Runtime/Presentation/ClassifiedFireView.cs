using UnityEngine;
using UnityEngine.Rendering;

namespace FireRescue
{
    // One palette and a small set of tongues per object. Collision and intensity live on ObjectFire.
    public sealed class ClassifiedFireView : MonoBehaviour
    {
        static readonly int Palette = Shader.PropertyToID("_FirePalette");
        static readonly int Bend = Shader.PropertyToID("_FireBend");
        [SerializeField] ObjectFire fire;
        [SerializeField] Vector3[] feet;
        [SerializeField] float flameHeight = .68f;
        Mesh mesh;
        Material flameMaterial, sparkMaterial;
        Texture2D sparkShape;
        MeshRenderer[] tongues;
        WaterSteamView steam;
        ParticleSystem sparks;
        MaterialPropertyBlock properties;
        float sparkCredit;
        uint sparkId;
        int originalCount;
        internal float SurfaceSpread { get; set; }

        public int SmokePuffs => steam ? steam.EmittedCount : 0;
        public void Initialize(ObjectFire target, Vector3[] bases, float height)
        {
            fire = target;
            feet = bases;
            flameHeight = height;
        }

        void Awake()
        {
            flameMaterial = FireSurface.CreateMaterial();
            flameMaterial.SetFloat(Palette, (int)fire.Kind + 1f);
            flameMaterial.SetFloat("_ColorBlocks", 1f);
            flameMaterial.SetFloat("_PaintedDetail", 1f);
            mesh = FireSurface.CreateTongueMesh();
            properties = new MaterialPropertyBlock();
            originalCount = feet.Length;
            tongues = new MeshRenderer[feet.Length];
            CreateTongues(0);

            var particles = new GameObject("Fire reaction particles");
            particles.transform.SetParent(transform, false);
            if (fire.Kind == FireKind.Electrical) ConfigureSparks(particles);
            else steam = particles.AddComponent<WaterSteamView>();
        }

        internal void AddSurfaceFront(Vector3[] points)
        {
            if (feet.Length != originalCount) return;
            System.Array.Resize(ref feet, originalCount + points.Length);
            points.CopyTo(feet, originalCount);
            System.Array.Resize(ref tongues, feet.Length);
            CreateTongues(originalCount);
        }

        void CreateTongues(int start)
        {
            for (int i = start; i < feet.Length; i++)
            {
                var tongue = new GameObject("Object fire tongue");
                tongue.transform.SetParent(transform, false);
                tongue.transform.localPosition = feet[i];
                tongue.AddComponent<MeshFilter>().sharedMesh = mesh;
                var renderer = tongue.AddComponent<MeshRenderer>();
                renderer.sharedMaterial = flameMaterial;
                renderer.shadowCastingMode = ShadowCastingMode.Off;
                renderer.receiveShadows = false;
                tongues[i] = renderer;
            }

        }

        void OnEnable()
        {
            fire.OilContactedByWater += Smoke;
            fire.CooledByWater += Steam;
        }

        void OnDisable()
        {
            fire.OilContactedByWater -= Smoke;
            fire.CooledByWater -= Steam;
        }

        void Smoke(float amount) => steam.AddVapor(fire.LastImpactPoint, amount, true);
        void Steam(float amount) => steam.AddVapor(fire.LastImpactPoint, amount);

        void LateUpdate()
        {
            float scale = Mathf.Sqrt(Mathf.Clamp(fire.Intensity, 0f, 4.2f) / 2.4f);
            bool lit = fire.IsBurning;
            for (int i = 0; i < tongues.Length; i++)
            {
                var tongue = tongues[i];
                float growth = i < originalCount ? 1f :
                    Mathf.SmoothStep(0, 1, SurfaceSpread * (tongues.Length - originalCount) - (i - originalCount));
                tongue.enabled = lit && growth > .01f;
                if (!tongue.enabled) continue;
                float height = flameHeight * scale * growth * Mathf.Lerp(.68f, 1.12f, (i * .618f) % 1f);
                tongue.transform.localScale = new Vector3(height * .38f, height, height);
                properties.SetFloat(FireSurface.Clock, Time.time);
                properties.SetFloat(FireSurface.Phase, 3f + i * 2.44f);
                properties.SetFloat(FireSurface.CoreBoost, Mathf.Clamp01(scale));
                properties.SetVector(Bend, fire.Airflow * (height * .76f));
                tongue.SetPropertyBlock(properties);
            }
            if (lit && sparks)
            {
                sparkCredit += Time.deltaTime * Mathf.Lerp(4f, 15f, Mathf.Clamp01(scale));
                int count = Mathf.Min(3, Mathf.FloorToInt(sparkCredit));
                sparkCredit -= count;
                for (int i = 0; i < count; i++) EmitSpark();
            }
        }

        void ConfigureSparks(GameObject root)
        {
            sparks = root.AddComponent<ParticleSystem>();
            sparks.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = sparks.main;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = 28;
            main.gravityModifier = .15f;
            var emission = sparks.emission;
            emission.enabled = false;
            var shape = sparks.shape;
            shape.enabled = false;
            sparkShape=new Texture2D(32,32,TextureFormat.RGBA32,true) { wrapMode=TextureWrapMode.Clamp };
            for(int y=0;y<32;y++)
            for(int x=0;x<32;x++)
            {
                float d=Mathf.Abs(x-15.5f)*2.8f+Mathf.Abs(y-15.5f);
                sparkShape.SetPixel(x,y,new Color(1,1,1,Mathf.Clamp01((16-d)*.55f)));
            }
            sparkShape.Apply(true,true);
            sparkMaterial = new Material(Shader.Find("Sprites/Default")) { name = "White electrical sparks", mainTexture=sparkShape, renderQueue = 3023 };
            var renderer = root.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial = sparkMaterial;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            sparks.Play();
        }

        internal void BurstSparks()
        {
            if (!sparks) return;
            for (int i = 0; i < 22; i++)
            {
                float angle = i * (Mathf.PI * 2f / 22f);
                Vector3 direction = new Vector3(Mathf.Cos(angle),Mathf.Sin(angle),0);
                sparks.Emit(new ParticleSystem.EmitParams
                {
                    position = transform.position + Vector3.up * .29f,
                    velocity = direction * (1.45f + (i%3)*.72f) + Vector3.up * .9f,
                    startSize = i%2 == 0 ? .16f : .082f,
                    startLifetime = .27f + (i%3) * .08f,
                    startColor = i%2 == 0 ? Color.white : new Color(.22f,.85f,1)
                }, 1);
            }
        }

        void EmitSpark()
        {
            uint id = sparkId++;
            float x = SprayEmitter.SampleVariation(id, 133) - .5f;
            float z = SprayEmitter.SampleVariation(id, 65) - .5f;
            sparks.Emit(new ParticleSystem.EmitParams
            {
                position = transform.TransformPoint(feet[id % (uint)feet.Length]) + Vector3.up * .18f,
                velocity = new Vector3(x * 1.25f, 1.5f + z * .8f, z) + fire.Airflow * 1.45f,
                rotation=x*86, startSize = Mathf.Lerp(.034f,.064f,x + .5f), startColor = Color.white,
                startLifetime = Mathf.Lerp(.16f,.41f,z + .5f), randomSeed = id + 1
            }, 1);
        }

        void OnDestroy()
        {
            if (mesh) Destroy(mesh);
            if (flameMaterial) Destroy(flameMaterial);
            if (sparkMaterial) Destroy(sparkMaterial);
            if (sparkShape) Destroy(sparkShape);
        }
    }
}
