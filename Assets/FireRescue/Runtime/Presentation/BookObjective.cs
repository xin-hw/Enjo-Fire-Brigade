using UnityEngine;

namespace FireRescue
{
    public sealed class BookObjective : MonoBehaviour
    {
        FirstReviewMission mission;
        Camera view;
        Transform label;
        Font font;
        TextMesh[] layers;
        SpriteRenderer badge;
        Sprite pending, delivered;
        float flipAge;
        RoseFinale finale;
        bool complete;
        internal const string Goal = "把書交給油膩男子";
        internal void Bind(Camera camera, FirstReviewMission state)
        {
            mission = state;
            view = camera;
            font = Font.CreateDynamicFontFromOSFont("Microsoft JhengHei",40);
            label = new GameObject("Resident request").transform;
            label.SetParent(transform,false);
            layers = new TextMesh[5];
            for (int i=0;i<layers.Length;i++)
            {
                var t = new GameObject("Lettering").AddComponent<TextMesh>();
                t.transform.SetParent(label,false);
                t.transform.localPosition = i == 4 ? Vector3.zero :
                    new Vector3(i==0 ? -.29f : i==1 ? .29f : 0,i==2 ? -.29f : i==3 ? .29f : 0,.01f);
                t.font = font;
                t.fontSize = 40;
                t.fontStyle = FontStyle.Bold;
                t.anchor = TextAnchor.MiddleCenter;
                t.color = i==4 ? Color.white : new Color(.16f,.11f,.09f);
                t.text = Goal;
                t.transform.localPosition += Vector3.right * 3.3f;
                var renderer = t.GetComponent<MeshRenderer>();
                renderer.sharedMaterial = font.material;
                renderer.sortingOrder = 100+i;
                layers[i]=t;
            }
            badge = new GameObject("Book request badge").AddComponent<SpriteRenderer>();
            badge.transform.SetParent(label,false);
            badge.transform.localPosition = Vector3.left * (layers[4].GetComponent<Renderer>().localBounds.extents.x + .65f);
            badge.sortingOrder = 105;
            pending = MakeBadge(false);
            delivered = MakeBadge(true);
            badge.sprite = pending;
            label.gameObject.SetActive(false);
        }

        // Draw in a 24-unit square, with mipmaps for small game windows.
        static Sprite MakeBadge(bool done)
        {
            const int size = 96;
            var texture = new Texture2D(size,size,TextureFormat.RGBA32,true);
            Color32 ink = new Color32(66,36,30,255);
            Color32 paper = new Color32(255,245,211,255);
            Color32 cover = done ? new Color32(20,145,89,255) : new Color32(214,55,45,255);
            for (int j=0;j<size;j++)
            for (int i=0;i<size;i++)
            {
                float x=(i+.5f)*24/size, y=(j+.5f)*24/size;
                float dx=Mathf.Max(0,Mathf.Abs(x-12)-6);
                float dy=Mathf.Max(0,Mathf.Abs(y-12)-7);
                float r=Mathf.Sqrt(dx*dx+dy*dy);
                Color32 c = r>2.4f ? ink : cover;
                c.a=(byte)(255*Mathf.Clamp01((3.92f-r)*4));
                if (r<=2.4f)
                {
                    if (done)
                    {
                        var point = new Vector2(x,y);
                        var joint = new Vector2(10,8);
                        if (OnStroke(point,joint,new Vector2(6.8f,11.6f)) ||
                            OnStroke(point,joint,new Vector2(17.3f,16.4f))) c=Color.white;
                    }
                    else
                    {
                        if (x<7) c=new Color32(156,34,38,255);
                        if (y<7 && x>5) c=y<5.8f ? paper : ink;
                        if (x>12 && x<16 && y>13+Mathf.Abs(x-14)*-.7f)
                            c=new Color32(255,208,75,255);
                    }
                }
                texture.SetPixel(i,j,c);
            }
            texture.Apply(true,true);
            return Sprite.Create(texture,new Rect(0,0,size,size),Vector2.one*.5f,16,0,SpriteMeshType.FullRect);
        }

        static bool OnStroke(Vector2 p,Vector2 a,Vector2 b)
        {
            Vector2 v=b-a;
            return (p-a-v*Mathf.Clamp01(Vector2.Dot(p-a,v)/v.sqrMagnitude)).sqrMagnitude<2.25f;
        }
        void LateUpdate()
        {
            if (!view || !mission || !label) return;
            var story = mission.BookRescue;
            bool visible = story && !story.InIntro;
            label.gameObject.SetActive(visible);
            if (!visible) return;
            if (finale)
            {
                label.gameObject.SetActive(false);
                return;
            }
            if (mission.Request.IsFulfilled != complete)
            {
                complete = mission.Request.IsFulfilled;
                flipAge = 0;
                layers[4].color = complete ? new Color(.55f,1,.65f) : Color.white;
            }
            if (complete) flipAge += Time.captureDeltaTime>0 ? Time.captureDeltaTime : Time.unscaledDeltaTime;
            float turn = complete ? Mathf.Clamp01(flipAge/.24f) : 1;
            if (complete && flipAge >= .45f && mission.CurrentStatus==FirstReviewMission.Status.Won)
            {
                label.gameObject.SetActive(false);
                finale = gameObject.AddComponent<RoseFinale>();
                finale.Play(view,story.Man,font);
                return;
            }
            badge.sprite = complete && turn>=.5f ? delivered : pending;
            badge.transform.localScale = new Vector3(Mathf.Abs(Mathf.Cos(turn*Mathf.PI)),1+.14f*Mathf.Sin(turn*Mathf.PI),1);
            Vector3 p = view.WorldToViewportPoint(story.Man.position);
            p.y = Mathf.Min(.975f,p.y+.157f);
            p.x = Mathf.Clamp(p.x,.11f,.89f);
            p.z = view.nearClipPlane+1;
            label.SetPositionAndRotation(view.ViewportToWorldPoint(p),view.transform.rotation);
            label.localScale = Vector3.one * (view.orthographicSize * .0125f);
        }
        void OnDestroy()
        {
            if (pending) { Destroy(pending.texture); Destroy(pending); }
            if (delivered) { Destroy(delivered.texture); Destroy(delivered); }
            if(font) Destroy(font);
            if(label) Destroy(label.gameObject);
        }
    }
}
