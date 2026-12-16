using UnityEngine;

namespace FireRescue
{
    public sealed class ComputerImpact : MonoBehaviour
    {
        Transform display;
        Vector3 basePoint, start;
        Quaternion upright;
        Mesh sparks,fractures;
        GameObject crackedGlass;
        Material glow;
        GameObject flash;
        AudioClip crack;
        const int Count=38;
        readonly Vector3[] vertices=new Vector3[Count*4];
        bool struck;
        internal Vector3 Contact {get;private set;}

        internal void Bind(Transform screen)
        {
            Contact=transform.position+Vector3.up*.36f;
            if (!screen) return;
            var renderer=System.Array.Find(screen.GetComponentsInChildren<MeshRenderer>(),r=>r.enabled);
            if (!renderer) return;
            display=renderer.transform;
            var bounds=renderer.bounds;
            start=display.position;
            upright=display.rotation;
            basePoint=bounds.center-Vector3.up*bounds.extents.y;
            Contact=bounds.center+new Vector3(-bounds.size.x*.18f,bounds.size.y*.17f,-bounds.extents.z);
            BuildCracks(display.GetComponent<MeshFilter>().sharedMesh);
        }

        void BuildCracks(Mesh model)
        {
            // Find the panel face under the strike, then keep the fracture attached as it tips.
            var points=model.vertices;
            var faces=model.triangles;
            var normal=Vector3.zero;
            Vector3 center=Contact;
            float nearest=float.MaxValue;
            for(int i=0;i<faces.Length;i+=3)
            {
                var a=display.TransformPoint(points[faces[i]]);
                var b=display.TransformPoint(points[faces[i+1]]);
                var c=display.TransformPoint(points[faces[i+2]]);
                var n=Vector3.Cross(b-a,c-a);
                if(Mathf.Abs(n.z)<.008f) continue;
                var p=Contact+Vector3.forward*(Vector3.Dot(n,a-Contact)/n.z);
                if(p.z>=nearest || Vector3.Dot(Vector3.Cross(b-a,p-a),n)<0 ||
                    Vector3.Dot(Vector3.Cross(c-b,p-b),n)<0 || Vector3.Dot(Vector3.Cross(a-c,p-c),n)<0) continue;
                nearest=p.z;
                normal=n.z>0 ? -n.normalized : n.normalized;
                center=p;
            }
            if(normal==Vector3.zero) return;
            var u=Vector3.Cross(normal,Vector3.up).normalized;
            var v=Vector3.Cross(u,normal);
            var lines=new Vector3[6*3*4];
            var indices=new int[6*3*6];
            int q=0,k=0;
            for(int i=0;i<6;i++)
            {
                var from=center+normal*.004f;
                for(int j=0;j<3;j++)
                {
                    float angle=i*1.047f+.24f+(j==1?-.52f:.14f);
                    var dir=u*Mathf.Cos(angle)+v*Mathf.Sin(angle);
                    var to=from+dir*(i%2==0?.036f:.025f);
                    var thickness=Vector3.Cross(dir,normal)*(.006f-j*.0018f);
                    lines[q]=display.InverseTransformPoint(from-thickness);
                    lines[q+1]=display.InverseTransformPoint(from+thickness);
                    lines[q+2]=display.InverseTransformPoint(to+thickness*.65f);
                    lines[q+3]=display.InverseTransformPoint(to-thickness*.65f);
                    indices[k++]=q; indices[k++]=q+1; indices[k++]=q+2;
                    indices[k++]=q; indices[k++]=q+2; indices[k++]=q+3;
                    q+=4;
                    from=to;
                }
            }
            crackedGlass=new GameObject("Cracked display");
            crackedGlass.transform.SetParent(display,false);
            fractures=new Mesh {name="Screen cracks",vertices=lines,triangles=indices};
            crackedGlass.AddComponent<MeshFilter>().sharedMesh=fractures;
            glow=new Material(Shader.Find("Sprites/Default"));
            crackedGlass.AddComponent<MeshRenderer>().sharedMaterial=glow;
            crackedGlass.SetActive(false);
        }

        internal void Animate(float time)
        {
            if(time<0) return;
            if(display)
            {
                if(crackedGlass && !crackedGlass.activeSelf) crackedGlass.SetActive(true);
                float tip=Mathf.SmoothStep(0,1,time/.16f);
                float bounce=Mathf.Sin(time*32)*Mathf.Exp(-time*6);
                var tilt=Quaternion.Euler(26*tip+11*bounce,9*tip,-8*tip);
                display.SetPositionAndRotation(basePoint+tilt*(start-basePoint)+Vector3.up*(.058f*tip),
                    tilt*upright);
            }
            if(time>.76f)
            {
                if(flash) flash.SetActive(false);
                return;
            }
            if(!struck)
            {
                struck=true;
                crack=OpeningStory.CreateHit(true);
                var sound=gameObject.AddComponent<AudioSource>();
                sound.playOnAwake=false;
                sound.PlayOneShot(crack,.38f);
                GameplayAudio.ComputerBurst();
                flash=new GameObject("Monitor short circuit");
                flash.transform.position=Contact;
                sparks=new Mesh {name="Electrical burst"};
                var colors=new Color32[vertices.Length];
                var tris=new int[Count*6];
                for(int i=0;i<Count;i++)
                {
                    int v=4*i;
                    colors[v]=colors[v+2]=new Color32(255,255,248,255);
                    colors[v+1]=colors[v+3]=i%3==0?new Color32(255,198,42,255):new Color32(68,201,255,255);
                    int j=6*i;
                    tris[j]=v; tris[j+1]=tris[j+3]=v+1; tris[j+2]=tris[j+4]=v+2; tris[j+5]=v+3;
                }
                sparks.vertices=vertices;
                sparks.colors32=colors;
                sparks.triangles=tris;
                flash.AddComponent<MeshFilter>().sharedMesh=sparks;
                if(!glow) glow=new Material(Shader.Find("Sprites/Default"));
                flash.AddComponent<MeshRenderer>().sharedMaterial=glow;
            }
            var camera=Camera.main.transform;
            for(int i=0;i<Count;i++)
            {
                float seed=Mathf.Repeat(i*.75488f,1);
                float t=Mathf.Clamp01((time-(i%3)*.054f)/(.28f+.36f*seed));
                float angle=i*2.4f;
                var axis=camera.right*Mathf.Cos(angle)+camera.up*Mathf.Sin(angle);
                var side=Vector3.Cross(camera.forward,axis);
                var p=axis*(t*(1.9f-t)*(.3f+seed*.58f))+Vector3.up*(.42f*t-.78f*t*t)-camera.forward*.065f;
                float length=time<(i%3)*.054f ? 0 : (1-t)*(.08f+seed*.14f);
                vertices[4*i]=p-axis*length;
                vertices[4*i+1]=p+side*length*.16f;
                vertices[4*i+2]=p+axis*length;
                vertices[4*i+3]=p-side*length*.16f;
            }
            sparks.vertices=vertices;
            sparks.RecalculateBounds();
        }

        void OnDestroy()
        {
            if(flash) Destroy(flash);
            if(glow) Destroy(glow);
            if(sparks) Destroy(sparks);
            if(crackedGlass) Destroy(crackedGlass);
            if(fractures) Destroy(fractures);
            if(crack) Destroy(crack);
        }
    }
}
