using UnityEngine;

namespace FireRescue
{
    // Coordinates are relative to the 1920 x 1080 street inside the layered PSD.
    sealed class TitleArtwork : System.IDisposable
    {
        readonly Texture2D street, truck, opening, jet, arc, hydrant, hose, logo;
        readonly RenderTexture canvas;
        float start = -1;
        int lastFrame = -1;
        static readonly Vector2 Port = new(596,817);

        public TitleArtwork()
        {
            Texture2D Read(string name) => FireRescueMainMenu.LoadArt("Title/"+name+".png");
            street=Read("Street"); truck=LoadTruck(); opening=Read("Opening");
            jet=Read("Jet"); arc=Read("Arc"); hydrant=Read("Hydrant");
            hose=Read("Hose"); logo=Read("Logo");
            if (street && truck && opening && jet && arc && hydrant && hose && logo)
                canvas=new RenderTexture(1920,1080,0) { name="Animated fire engine" };
        }

        static Texture2D LoadTruck()
        {
            // Two gaps above the ladder contain the white PSD print margin.
            // Key only those gaps, keeping the white paint and highlights intact.
            string file=System.IO.Path.Combine(Application.streamingAssetsPath,"Title/Truck.png");
            if (!System.IO.File.Exists(file)) return null;
            var art=new Texture2D(2,2,TextureFormat.RGBA32,true){ wrapMode=TextureWrapMode.Clamp };
            if (!art.LoadImage(System.IO.File.ReadAllBytes(file)))
            {
                Object.Destroy(art);
                return null;
            }
            if (art.width==1059 && art.height==1073)
            {
                for (int x=510;x<850;x++)
                for (int y=29;y<74;y++)
                {
                    var pixel=art.GetPixel(x,art.height-1-y);
                    if (pixel.a<.01f) continue;
                    if (pixel.b<.78f || pixel.r<.8f) break;
                    pixel.a*=1-Mathf.InverseLerp(.78f,.97f,pixel.b);
                    art.SetPixel(x,art.height-1-y,pixel);
                }
            }
            art.Apply(true,true);
            return art;
        }

        public void Resize(int width, int height)
        {
            if (!canvas || (canvas.width == width && canvas.height == height)) return;
            canvas.Release();
            canvas.width = width;
            canvas.height = height;
            lastFrame = -1;
        }

        public Texture Frame(Texture fallback)
        {
            if (!canvas) return fallback;
            if (start < 0) start=Time.unscaledTime;
            if (lastFrame==Time.frameCount && canvas.IsCreated()) return canvas;
            lastFrame=Time.frameCount;
            float t=Time.unscaledTime-start;
            float beat=t*Mathf.PI*2*110/60;
            float brake=Spring(t,.76f);
            float idle=Mathf.Sin(beat*.5f);
            var previous=RenderTexture.active;
            RenderTexture.active=canvas;
            GL.PushMatrix();
            try
            {
                GL.LoadPixelMatrix(0,1920,1080,0);
                Graphics.DrawTexture(new Rect(0,0,1920,1080),street);
                float drive=.58f+.42f*brake;
                Layer(truck,537,-29,new Vector2(1070,978),drive,drive,
                    (brake-1)*7+.44f*idle, new Vector2((1-brake)*260,4*Mathf.Sin(beat)));
                Layer(hose,1200,4,new Vector2(1920,496),1,1,
                    1.45f*Mathf.Sin(beat*.5f-.7f)+13*(1-Spring(t-.24f,.75f)),Vector2.zero);
                Graphics.DrawTexture(new Rect(504,776,183,80),opening);
                float rise=Spring(t-.32f,.48f);
                float splash=Spring(t-.44f,.56f);
                Layer(jet,309,275,Port,Mathf.Sqrt(rise),rise*(1+.045f*idle),2*Mathf.Sin(beat*.5f+.7f),Vector2.zero);
                Layer(arc,608,384,Port,splash*(1+.026f*idle),splash*(1+.043f*Mathf.Sin(beat*.5f-1)),0,Vector2.zero);
                Droplet(t-.62f,new Vector2(524,354),new Vector2(-235,-368),.77f,25);
                Droplet(t-.72f,new Vector2(500,368),new Vector2(-167,-303),.67f,16);
                Droplet(t-.85f,new Vector2(885,584),new Vector2(318,-360),.91f,29);
                Droplet(t-.94f,new Vector2(908,618),new Vector2(350,-190),.74f,17);
                Graphics.DrawTexture(new Rect(495,791,283,333),hydrant);
                float pop=Spring(t-.71f,.54f);
                Layer(logo,8,25,new Vector2(310,210),pop,pop,8*(pop-1),
                    new Vector2(0,(pop-1)*96+4*Mathf.Sin(beat*.25f)));
            }
            finally { GL.PopMatrix(); RenderTexture.active=previous; }
            return canvas;
        }

        void Droplet(float time,Vector2 origin,Vector2 velocity,float lifetime,float diameter)
        {
            if (time<0) return;
            float age=Mathf.Repeat(time,60f/110*4);
            if (age>=lifetime) return;
            Vector2 p=origin+age*velocity+Vector2.up*(615*age*age);
            float size=diameter*Mathf.SmoothStep(0,1,Mathf.Min(age,lifetime-age)*7);
            // Isolated round drop in the arc layer, in bottom-origin texture UVs.
            Graphics.DrawTexture(new Rect(p.x-size/2,p.y-size/2,size,size),arc,
                new Rect(78f/661,695f/740,39f/661,39f/740),0,0,0,0);
        }

        static float Spring(float t,float duration)
        {
            float u=Mathf.Clamp01(t/duration);
            return 1-(1-u)*(1-u)*Mathf.Cos(u*5.6f);
        }

        static void Layer(Texture art,float x,float y,Vector2 pivot,float sx,float sy,float roll,Vector2 offset)
        {
            if (sx<=0 || sy<=0) return;
            GL.PushMatrix();
            GL.MultMatrix(Matrix4x4.TRS(pivot+offset,Quaternion.Euler(0,0,roll),new Vector3(sx,sy,1)));
            Graphics.DrawTexture(new Rect(x-pivot.x,y-pivot.y,art.width,art.height),art);
            GL.PopMatrix();
        }

        public void Dispose()
        {
            foreach (var layer in new Texture[] { street,truck,opening,jet,arc,hydrant,hose,logo,canvas })
                if (layer) Object.Destroy(layer);
        }
    }
}
