using UnityEngine;

namespace FireRescue
{
    // One mesh for the entire burst. The petal edges turn independently of their flight.
    public sealed class RoseFinale : MonoBehaviour
    {
        const int Count = 800;
        struct Flight
        {
            public Vector3 crest, landing;
            public float delay, rise, duration, phase, turn, radius;
            public Color tint;
        }
        readonly Flight[] flights=new Flight[Count];
        Vector3 source;
        internal int Landed { get; private set; }
        static readonly Vector2[] Petal = {
            new(0,0), new(0,-1), new(-.64f,-.36f), new(-.86f,.32f),
            new(-.61f,.82f), new(-.17f,.89f), new(.08f,.67f), new(.48f,.87f),
            new(.84f,.55f), new(.78f,-.1f), new(.47f,-.66f)
        };
        readonly Vector3[] positions = new Vector3[Count*Petal.Length];
        readonly Color32[] colors = new Color32[Count*Petal.Length];
        Mesh petals;
        Material ink;
        Transform burst, title;
        float age;
        internal bool Finished => Landed==Count;
        Camera view;

        internal void Play(Camera camera,Transform resident,Font font)
        {
            GameplayAudio.PetalBurst();
            view=camera;
            source=resident.position+Vector3.up*1.1f;
            resident.gameObject.SetActive(false);
            burst=new GameObject("Rose petals").transform;
            var random=new System.Random(613);
            float Sample()=>(float)random.NextDouble();
            var ground=new Plane(Vector3.up,new Vector3(0,.112f,0));
            for (int i=0;i<Count;i++)
            {
                // Distribute the burst across the actual camera frustum. The landing
                // ray ends on the floor plane, so walls and furniture occlude it.
                float x=Sample(), y=Sample();
                Ray ray=view.ViewportPointToRay(new Vector3(x,y,0));
                ground.Raycast(ray,out float distance);
                Vector3 landing=ray.GetPoint(distance);
                float lift=.08f+Sample()*.45f;
                var peak=view.ViewportToWorldPoint(new Vector3(x+.09f*(Sample()-.5f),
                    Mathf.Min(1.12f,y+lift),distance*.42f));
                flights[i]=new Flight {
                    crest=peak, landing=landing, delay=.14f*Sample(), rise=.44f+.48f*Sample(),
                    duration=1.65f+2.3f*Sample(), phase=6.28f*Sample(), turn=Sample()*9-4.5f,
                    radius=.062f+Sample()*.088f,
                    tint=Color.Lerp(new Color32(177,4,44,255),new Color32(255,132,152,255),Sample())
                };
            }
            petals=new Mesh {name="Rose petals"};
            petals.MarkDynamic();
            petals.vertices=positions;
            int[] faces=new int[Count*(Petal.Length-1)*3];
            int k=0;
            for(int i=0;i<Count;i++)
            for(int j=1;j<Petal.Length;j++)
            {
                int root=i*Petal.Length;
                faces[k++]=root;
                faces[k++]=root+j;
                faces[k++]=root+(j==Petal.Length-1 ? 1 : j+1);
            }
            petals.triangles=faces;
            burst.gameObject.AddComponent<MeshFilter>().sharedMesh=petals;
            ink=new Material(Shader.Find("Sprites/Default"));
            var renderer=burst.gameObject.AddComponent<MeshRenderer>();
            renderer.sharedMaterial=ink;
            renderer.sortingOrder=110;
            title=new GameObject("Closing line").transform;
            title.rotation=view.transform.rotation;
            for(int i=0;i<5;i++)
            {
                var text=new GameObject("Lettering").AddComponent<TextMesh>();
                text.transform.SetParent(title,false);
                text.transform.localPosition=i==4 ? Vector3.zero :
                    new Vector3(i==0?-.16f:i==1?.16f:0,i==2?-.16f:i==3?.16f:0,.01f);
                text.font=font;
                text.fontSize=40;
                text.fontStyle=FontStyle.Bold;
                text.anchor=TextAnchor.MiddleCenter;
                text.color=i==4 ? new Color32(255,251,231,255) : new Color32(95,24,47,255);
                text.text="恭喜你完成本作所有內容!";
                var letters=text.GetComponent<MeshRenderer>();
                letters.sharedMaterial=font.material;
                letters.sortingOrder=120+i;
            }
            title.gameObject.SetActive(false);
        }

        void LateUpdate()
        {
            age+=Time.captureDeltaTime>0 ? Time.captureDeltaTime : Time.unscaledDeltaTime;
            float reveal=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.85f,1.26f,age));
            if (reveal > 0 && !title.gameObject.activeSelf) GameplayAudio.Victory();
            title.gameObject.SetActive(reveal>0);
            title.position=view.ViewportToWorldPoint(new(.5f,.61f+.03f*reveal,view.nearClipPlane+1));
            title.localScale=Vector3.one*(view.orthographicSize*.026f*(.78f+.22f*reveal));
            Landed=0;
            for(int i=0;i<Count;i++)
            {
                var f=flights[i];
                float t=Mathf.Clamp(age-f.delay,0,f.rise+f.duration);
                float rise=Mathf.Clamp01(t/f.rise);
                float fall=Mathf.Clamp01((age-f.delay-f.rise)/f.duration);
                if (fall>=1) Landed++;
                float settle=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.7f,1,fall));
                float glide=Mathf.Sin(fall*Mathf.PI);
                Vector3 center=Vector3.Lerp(source,f.crest,rise*(2-rise));
                center=Vector3.Lerp(center,f.landing,fall*fall*(2-fall));
                center+=glide*(view.transform.right*(.68f*Mathf.Sin(t*4+f.phase))
                    +view.transform.up*(.21f*Mathf.Cos(t*5+f.phase)));
                float spin=f.phase+t*f.turn;
                float size=f.radius*rise*(1+1.65f*(1-fall));
                Vector3 vertical=Vector3.Lerp(view.transform.up,Vector3.forward,settle).normalized;
                Vector3 right=(Vector3.right*Mathf.Cos(spin)+vertical*Mathf.Sin(spin))*size;
                Vector3 up=(vertical*Mathf.Cos(spin)-Vector3.right*Mathf.Sin(spin))*size;
                float fold=Mathf.Lerp(Mathf.Cos(5*t+f.phase),1,settle);
                var tint=f.tint;
                for(int j=0;j<Petal.Length;j++)
                {
                    Vector2 p=Petal[j];
                    int index=i*Petal.Length+j;
                    positions[index]=center+right*(p.x*fold+.21f*p.y*p.y)+up*p.y;
                    colors[index]=p.y>0 ? Color.Lerp(tint,Color.white,.34f*p.y) :
                        Color.Lerp(tint,new Color32(117,0,31,255),-.72f*p.y);
                }
            }
            petals.vertices=positions;
            petals.colors32=colors;
            petals.RecalculateBounds();
            if(Finished) enabled=false;
        }

        void OnDestroy()
        {
            if(burst) Destroy(burst.gameObject);
            if(title) Destroy(title.gameObject);
            if(petals) Destroy(petals);
            if(ink) Destroy(ink);
        }
    }
}
