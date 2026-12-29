using UnityEngine;
using static FireRescue.CrewGlass;

namespace FireRescue
{
    // Both the title screen and pause screen own a copy. The book does not change
    // timeScale or read player commands, and can be closed even after a pad disconnects.
    internal sealed class FireGuide
    {
        static readonly (string name, string tool, string line1, string line2, Color32 ink, Color32 paper)[] Fires =
        {
            ("普通火", "馬桶水", "地板或沙發冒紅火，去浴室接水", "雕像的粉也能滅，記得留一些給油男",
                new Color32(183,46,32,255), new Color32(255,222,205,255)),
            ("油火", "雕像", "橘火碰水會越燒越旺！", "到左上倉庫接上雕像，噴粉幫油男滅火",
                new Color32(153,76,9,255), new Color32(255,227,155,255)),
            ("電器火", "汽水噴氣", "電腦和它延燒的藍火只能用汽水", "冰箱和電視也能用粉，別用水",
                new Color32(27,83,155,255), new Color32(203,230,255,255))
        };

        static readonly (string action, string keyboard, string pad)[] Controls =
        {
            ("加入／準備", "空白鍵", "A"),
            ("全員準備後出發", "Enter", "START"),
            ("跳過劇情", "空白鍵", "A"),
            ("移動", "WASD", "左搖桿"),
            ("瞄準", "滑鼠", "右搖桿"),
            ("拿斧頭／劈門", "左鍵", "LT"),
            ("噴灑／噴氣", "右鍵", "RT"),
            ("拿取／接管／交書", "E", "A"),
            ("放下物品", "Q", "B"),
            ("按住找補給", "R", "LB"),
            ("暫停／繼續", "Esc", "START"),
            ("暫停時看收藏冊", "Tab", "Y"),
            ("暫停或結算時重來", "R", "X")
        };

        static readonly Color Brown = new Color32(72,44,34,255);
        static readonly Color Text = new Color32(78,60,50,255);
        static readonly Color Green = new Color32(33,96,73,255);
        static readonly Color KeyFill = new Color32(240,229,210,255);
        static readonly Color KeyShadow = new Color32(215,195,169,255);
        static readonly Rect Back = new(1000, 77, 174, 45);
        Texture2D pages;
        GUIStyle title, fire, tool, detail, label, key, note;
        float opened;
        public bool IsOpen { get; private set; }

        internal void Open()
        {
            if (!pages) pages = FireRescueMainMenu.LoadArt("FireGuide.png");
            IsOpen = true;
            opened = CrewGlass.Now;
        }

        internal void Release()
        {
            if (pages) Object.Destroy(pages);
        }

        internal void PollClose(bool inMission)
        {
            if (!Application.isFocused) return;
            if (Input.GetKeyDown(KeyCode.Escape) || (inMission && Input.GetKeyDown(KeyCode.Tab)))
                IsOpen = false;
            for (int i = 0; i < 4; i++)
            {
                if (LocalPads.Get(i).Press(LocalPads.B | (inMission ? LocalPads.Y : 0)))
                    IsOpen = false;
            }
        }

        void Styles(Font font)
        {
            title = Type(font, 32);
            fire = Type(font, 26);
            detail = Type(font, 18);
            detail.fontStyle = FontStyle.Normal;
            label = Type(font, 18);
            tool = Type(font, 18);
            key = Type(font, 16);
            note = Type(font, 18);
            title.alignment = fire.alignment = detail.alignment = label.alignment = TextAnchor.MiddleLeft;
            title.normal.textColor = note.normal.textColor = Brown;
            label.normal.textColor = detail.normal.textColor = key.normal.textColor = Text;
        }

        internal void Draw(Font font, bool hasGamepad)
        {
            if (title == null) Styles(font);
            float age = CrewGlass.Now - opened;
            float open = Mathf.SmoothStep(0, 1, age/.18f);
            float scale = Mathf.Min(Screen.width/1280f, Screen.height/720f) * (.93f + .07f*open + .013f*Pop(age));
            Matrix4x4 saved = GUI.matrix;
            GUI.matrix = Matrix4x4.identity;
            Paint(new Rect(0,0,Screen.width,Screen.height), new Color(.11f,.06f,.08f,.54f*open), 0);
            var offset = new Vector3((Screen.width-1280*scale)/2, (Screen.height-720*scale)/2+20*(1-open)*scale);
            GUI.matrix = Matrix4x4.TRS(offset,Quaternion.identity,Vector3.one*scale);
            if (Event.current.type == EventType.Repaint)
            {
                if (pages) GUI.DrawTexture(new Rect(0,0,1280,720), pages);
                else Paint(new Rect(66,50,1148,594), new Color(1,.975f,.92f), 24);
                DrawFires();
                DrawControls();
                bool hover = Back.Contains(Event.current.mousePosition);
                HudGlass.ButtonFace(Back, Back.height/2, hover ? 1 : 0, hover && Input.GetMouseButton(0) ? 1 : 0);
                GUI.Label(Back,hasGamepad ? "Esc / B　返回" : "Esc　返回",note);
            }
            if (GUI.Button(Back, GUIContent.none, GUIStyle.none)) IsOpen = false;
            GUI.matrix = saved;
        }

        void DrawFires()
        {
            GUI.Label(new Rect(173,69,350,60),"火災收藏冊",title);
            for (int i = 0; i < Fires.Length; i++)
            {
                var item = Fires[i];
                float y = 151 + i*133;
                fire.normal.textColor = tool.normal.textColor = item.ink;
                GUI.Label(new Rect(241,y,128,38),item.name,fire);
                var badge = new Rect(344,y+3,123,33);
                Paint(badge, item.paper, 17);
                GUI.Label(badge, item.tool, tool);
                GUI.Label(new Rect(242,y+43,357,30), item.line1, detail);
                GUI.Label(new Rect(242,y+72,357,30), item.line2, detail);
            }
            GUI.Label(new Rect(168,549,396,60), "幫油男滅火就有汽水，三種火都能滅！", note);
        }

        void DrawControls()
        {
            GUI.Label(new Rect(753,69,235,60),"操作說明",title);
            tool.normal.textColor = Green;
            GUI.Label(new Rect(889,141,128,32),"鍵盤滑鼠",tool);
            GUI.Label(new Rect(1034,141,128,32),"手把",tool);
            GUI.Label(new Rect(700,141,162,32),"動作",label);
            for (int i = 0; i < Controls.Length; i++)
            {
                var row = Controls[i];
                float y = 177 + 34*i;
                if (i % 2 == 0) Paint(new Rect(686,y-1,495,33),new Color(.77f,.62f,.44f,.11f),8);
                GUI.Label(new Rect(700,y,182,30),row.action,label);
                Cap(894,y+2,row.keyboard);
                Cap(1039,y+2,row.pad);
            }
        }

        void Cap(float x, float y, string text)
        {
            var shape = new Rect(x,y,118,25);
            Paint(new Rect(x,y+2,118,25), KeyShadow, 8);
            Paint(shape,KeyFill,8);
            Paint(shape,White(.73f),8,1);
            if (text == "START")
            {
                for (int j=-1; j<=1; j++)
                    Paint(Center(new Vector2(x+25,y+12.5f+4*j),14,2),Text,1);
                shape.x += 10;
            }
            GUI.Label(shape, text, key);
        }
    }
}
