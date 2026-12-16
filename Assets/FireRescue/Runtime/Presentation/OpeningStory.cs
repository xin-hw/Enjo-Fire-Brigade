using System.IO;
using UnityEngine;

namespace FireRescue
{
    internal sealed class OpeningStory
    {
        // The final three paintings share a camera so the water builds in place.
        static readonly (float start, int frame, string line)[] Beats =
        {
            (0, 0, "（這是一個風平浪靜的早晨…）"),
            (2.4f, 0, "才怪。"),
            (3f, 1, "快停下來啊 白小咪!!!"),
            (5f, 1, "怕什麼？我秋X山車神欸！我老家豆腐都我送的！"),
            (8.5f, 3, "但是，隊長和一般民眾都被甩出車外了啦!!!"),
            (11.7f, 3, "臭貓，你慘了。等下隊長會扣你薪水。"),
            (14.8f, 3, "快放我下來……\n這一定違反《道路交通管理處罰條例》了!!!"),
            (18.8f, 2, "砰!!!"),
            (19.6f, 4, ""),
            (19.85f, 5, ""),
            (20.15f, 6, "好了，我們到火災現場了～"),
            (22.8f, 6, "隊、隊長，消防栓…斷了……"),
            (25.6f, 6, "……"),
            (27f, 6, "白、小、咪!!!")
        };

        readonly Texture2D[] frames = new Texture2D[7];
        readonly Font font;
        GUIStyle subtitle, skip, yell;
        Texture2D streak;
        AudioSource voice;
        AudioClip thump;
        int played;
        static readonly float[] Accents = {3f,27f,27.32f,27.68f};
        static readonly string[] Words = {"白","白、小","白、小、咪!!!"};
        float startTime;
        bool skipped;
        public bool Finished => skipped || Time.unscaledTime - startTime >= 29.4f;

        OpeningStory(Font font) => this.font = font;

        public static OpeningStory Load(Font font,GameObject host)
        {
            var story = new OpeningStory(font);
            try
            {
                for (int i = 0; i < story.frames.Length; i++)
                {
                    string path = Path.Combine(Application.streamingAssetsPath, "Prologue", i + ".jpg");
                    var image = new Texture2D(2, 2, TextureFormat.RGB24, false);
                    story.frames[i] = image;
                    if (!image.LoadImage(File.ReadAllBytes(path), true))
                        throw new InvalidDataException(path);
                }
            }
            catch (System.Exception error)
            {
                Debug.LogWarning("Opening story unavailable: " + error.Message);
                story.Release();
                return null;
            }
            if (!Object.FindAnyObjectByType<AudioListener>()) host.AddComponent<AudioListener>();
            story.voice=host.AddComponent<AudioSource>();
            story.voice.playOnAwake=false;
            story.thump=CreateHit(false);
            story.streak=new Texture2D(128,32,TextureFormat.RGBA32,true){wrapMode=TextureWrapMode.Clamp};
            for (int y=0;y<32;y++)
            for (int x=0;x<128;x++)
                story.streak.SetPixel(x,y,new Color(1,1,1,Mathf.Clamp01(x/8f-Mathf.Abs(y-15.5f))));
            story.streak.Apply(true,true);
            story.startTime = Time.unscaledTime;
            return story;
        }

        internal static AudioClip CreateHit(bool electric)
        {
            const int rate=44100;
            var samples=new float[rate*3/4];
            var random=new System.Random(812);
            for (int i=0;i<samples.Length;i++)
            {
                float t=(float)i/rate;
                float rumble=Mathf.Sin(2*Mathf.PI*(57*t+4*(1-Mathf.Exp(-12*t))))*Mathf.Exp(-7*t);
                float crack=(float)(random.NextDouble()*2-1)*Mathf.Exp(-39*t);
                if(electric)
                {
                    float s=Mathf.Repeat(t,.083f);
                    crack+=Mathf.Sin(s*(13700-65000*s))*.42f*Mathf.Exp(-42*s-4*t);
                }
                samples[i]=(.66f*rumble+.31f*crack)*Mathf.Min(1,t*600);
            }
            var clip=AudioClip.Create(electric?"Screen short":"Comic hit",samples.Length,1,rate,false);
            clip.SetData(samples,0);
            return clip;
        }

        internal void UpdateAudio()
        {
            float time=Time.unscaledTime-startTime;
            while(!Finished && played<Accents.Length && time>=Accents[played])
            {
                int beat=played++;
                if(time-Accents[beat]>.18f) continue;
                voice.pitch=1.45f-.21f*beat;
                voice.PlayOneShot(thump,.36f+.16f*beat);
            }
        }

        public void Release()
        {
            if(voice) Object.Destroy(voice);
            if(thump) Object.Destroy(thump);
            if(streak) Object.Destroy(streak);
            foreach (var frame in frames)
                if (frame) Object.Destroy(frame);
        }

        internal static readonly Rect SkipRect = new(46,42,248,72);
        public void Draw(Rect screen, Texture title, FireRescueMainMenu menu)
        {
            subtitle ??= new GUIStyle(GUI.skin.label) {
                font = font, alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold,
                normal = { textColor = new Color(.20f, .11f, .08f) }
            };
            skip ??= new GUIStyle(subtitle) { fontSize = 29, normal = { textColor = HudGlass.Ink } };
            float time = Time.unscaledTime - startTime;
            int index = 0;
            while (index + 1 < Beats.Length && time >= Beats[index + 1].start) index++;
            var beat = Beats[index];
            float elapsed = time - beat.start;
            bool last=index==Beats.Length-1;
            int syllable=time>=Accents[3]?2:time>=Accents[2]?1:0;
            float pulse=last ? Mathf.Exp(-7*(time-Accents[syllable+1]))*(.48f+.26f*syllable)
                : index==2 ? .32f*Mathf.Exp(-6*elapsed) : 0;
            float fade=1-Mathf.SmoothStep(0,1,(time-28.56f)/.34f);
            float impact = time >= 18.8f ? Mathf.Exp(-6 * (time - 18.8f)) : 0;
            float drive = time >= 3 && time < 18.8f ? 1 : 0;
            float zoom = beat.frame == 0 ? 1 + .06f * time / 3 :
                beat.frame == 1 ? 1.05f + .22f * Mathf.Clamp01((time - 3) / 5.5f) :
                beat.frame == 3 ? 1.24f - .19f * Mathf.Clamp01((time - 8.5f) / 10.3f) : 1 + .12f * impact;
            // Ignore the white print margins. Pan toward the passengers on the hose.
            zoom+=pulse*.24f+(last ? (.05f+.049f*syllable)*fade : 0);
            float width = .875f / zoom;
            float height = width * 2171 / 1250 * 9 / 16;
            float pan = beat.frame == 3 ? .95f : .5f;
            float x = .005f + (.875f - width) * pan;
            float y = .518f - height / 2 + Mathf.Sin(time * 23) * (.005f * drive + .038f * impact);
            x+=pulse*.022f*Mathf.Sin(elapsed*64);
            y+=pulse*.031f*Mathf.Cos(elapsed*77);
            Rect box = Rect.zero;
            if (!last && beat.line.Length > 0)
            {
                bool shout = beat.frame == 2;
                subtitle.fontSize = shout ? 72 + Mathf.RoundToInt(26 * Mathf.Exp(-12 * elapsed)) : 44;
                var size = subtitle.CalcSize(new GUIContent(beat.line)) + new Vector2(104, 44);
                box = new Rect(960 - size.x / 2, 1020 - size.y, size.x, size.y);
            }
            if (Event.current.type == EventType.Repaint)
            {
                float radius = Mathf.Min(46, box.height * .44f);
                menu.PaintStory(screen,frames[beat.frame],new Rect(x,y,width,height),box,radius);
                if(last && fade>0) DrawYell(screen,syllable,pulse,fade);
                if (impact > .01f)
                    Panel(screen, new Color(1, .94f, .75f, .75f * impact), 0);
                if (box.width > 0)
                {
                    Panel(box, new Color(1f,.85f,.40f,.75f), radius);
                    HudGlass.Draw(box,radius,.19f);
                    GUI.Label(box, beat.line, subtitle);
                }
            }
            if (HudGlass.SkipButton(SkipRect,skip)) skipped = true;
            var input = Event.current;
            if (input.type == EventType.KeyDown && input.keyCode == KeyCode.Space)
            {
                skipped = true;
                input.Use();
            }
            if (time > 28.9f && title && input.type == EventType.Repaint)
            {
                // Cut at the brightest frame so the two illustrations never overlap.
                if (time >= 29.08f)
                    GUI.DrawTexture(screen, menu.AnimatedTitle, ScaleMode.StretchToFill);
                float distance = (time - 29.08f) / (time < 29.08f ? .18f : .32f);
                Panel(screen, new Color(1,.97f,.89f,1-Mathf.SmoothStep(0,1,Mathf.Abs(distance))),0);
            }
        }

        void DrawYell(Rect screen,int syllable,float pulse,float fade)
        {
            var original=GUI.matrix;
            for(int i=0;i<68;i++)
            {
                float angle=i*360f/68;
                float a=angle*Mathf.Deg2Rad;
                float radius=Mathf.Min(960/Mathf.Max(.001f,Mathf.Abs(Mathf.Cos(a))),
                    540/Mathf.Max(.001f,Mathf.Abs(Mathf.Sin(a))));
                float length=radius*(.12f+.28f*Mathf.Repeat(i*.618f,1)+.24f*pulse);
                float h=8+31*Mathf.Repeat(i*.347f,1);
                GUI.matrix=original*Matrix4x4.TRS(screen.center,Quaternion.Euler(0,0,angle),Vector3.one);
                var color=i%3==0 ? new Color(.45f,.08f,.025f,.64f*fade) : new Color(1,.95f,.68f,.85f*fade);
                GUI.DrawTexture(new Rect(radius-length,-h*.5f,length+50,h),streak,ScaleMode.StretchToFill,true,0,color,0,0);
                GUI.matrix=original;
            }
            yell??=new GUIStyle(subtitle){fontSize=148,wordWrap=false};
            var box=new Rect(-880,-130,1760,260);
            float scale=(.8f+.16f*syllable)*(1+.34f*pulse);
            GUI.matrix=original*Matrix4x4.TRS(new Vector3(960,793,0),Quaternion.Euler(0,0,syllable==1?4:-5),new Vector3(scale,scale,1));
            string line=Words[syllable];
            var old=GUI.color;
            GUI.color=new Color(1,1,1,fade);
            yell.normal.textColor=new Color32(81,20,18,255);
            for(int i=0;i<12;i++)
            {
                float a=i*Mathf.PI/6;
                GUI.Label(new Rect(box.position+new Vector2(8*Mathf.Cos(a),5+8*Mathf.Sin(a)),box.size),line,yell);
            }
            yell.normal.textColor=new Color32(255,211,67,255);
            GUI.Label(box,line,yell);
            GUI.color=old;
            GUI.matrix=original;
        }

        static void Panel(Rect rect, Color color, float radius) =>
            GUI.DrawTexture(rect, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0, color, 0, radius);
    }
}
