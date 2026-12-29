using UnityEngine;

namespace FireRescue
{
    [DefaultExecutionOrder(-100)]
    [RequireComponent(typeof(FirstReviewMission))]
    public sealed class FirstLevelPause : MonoBehaviour
    {
        FirstReviewMission mission;
        Font font;
        GUIStyle title;
        GUIStyle action;
        float previousTimeScale;
        bool canReturn;
        Texture2D settingsIcon, crew;
        float focusAmount;
        float openedAt;
        GUIStyle padTitle, padKey, padText;
        static readonly Rect PadPanel = new Rect(437, 165, 406, 390);
        static Rect SettingsRect
        {
            get
            {
                float size = Mathf.Clamp(Screen.height * .10f, 52, 112);
                return new Rect(size * .18f, size * .18f, size, size);
            }
        }

        void Awake()
        {
            mission = GetComponent<FirstReviewMission>();
            if(mission.BookRescue) LocalCrew.Prepare(transform.root);
            settingsIcon = FireRescueMainMenu.LoadArt("SettingsMascot.png");
            crew = FireRescueMainMenu.LoadArt("Crew.png");
            canReturn = Application.CanStreamedLevelBeLoaded(FireRescueMainMenu.MenuScene);
        }

        void Update()
        {
            // Handle the press before LocalPlayerInput can swing the axe.
            Vector2 pointer = Input.mousePosition;
            pointer.y = Screen.height - pointer.y;
            bool over = !mission.IsPaused && SettingsRect.Contains(pointer);
            focusAmount = Mathf.MoveTowards(focusAmount,over ? 1 : 0,Time.unscaledDeltaTime*5);
            bool clicked = over && Input.GetMouseButtonDown(0);
            if (LocalPads.Count>0)
            {
                if (mission.IsPaused || !mission.AllowsInput && !mission.BookRescue.InIntro)
                {
                    if(LocalPads.Any(LocalPads.X)) { Resume(); mission.RestartRound(); return; }
                    if(canReturn && LocalPads.Any(LocalPads.Back)) { Resume(); FireRescueMainMenu.LoadSelection(); return; }
                }
                if (LocalPads.Any(LocalPads.Start)) clicked=true;
                if (mission.CurrentStatus == FirstReviewMission.Status.Active && Application.isFocused)
                {
                    for (int i=0; i<LocalPads.Count; i++)
                    {
                        if (LocalPads.Player(i).connected) continue;
                        if (mission.IsPaused) return;
                        clicked = true;
                    }
                }
            }
            if (!clicked && !Input.GetKeyDown(KeyCode.Escape))
                return;

            if (mission.IsPaused)
                Resume();
            else
            {
                openedAt = CrewGlass.Now;
                previousTimeScale = Time.timeScale;
                mission.IsPaused = true;
                Time.timeScale = 0;
            }
        }

        void Resume()
        {
            if (!mission || !mission.IsPaused)
                return;
            mission.IsPaused = false;
            Time.timeScale = previousTimeScale;
        }

        void OnDisable() => Resume();
        void OnDestroy()
        {
            Destroy(settingsIcon);
            Destroy(crew);
            if (font)
                Destroy(font);
        }

        void OnGUI()
        {
            int oldDepth = GUI.depth;
            GUI.depth = -1000;
            if (!mission.IsPaused)
            {
                Rect rect = SettingsRect;
                var original=GUI.matrix;
                float focus=Mathf.SmoothStep(0,1,focusAmount);
                GUIUtility.ScaleAroundPivot(Vector2.one*(1+.06f*focus),rect.center);
                GUIUtility.RotateAroundPivot(-6*focus,rect.center);
                if (settingsIcon) GUI.DrawTexture(rect,settingsIcon);
                else GUI.Button(rect,"Esc");
                GUI.matrix=original;
                GUI.depth = oldDepth;
                return;
            }
            if (title == null)
            {
                CreateStyles();
            }

            if (LocalPads.Count > 0)
            {
                DrawCrewPause();
                GUI.depth = oldDepth;
                return;
            }

            Draw(new Rect(0, 0, Screen.width, Screen.height), new Color(0, 0, 0, .42f), 0);
            var previous = GUI.matrix;
            float scale = Mathf.Min(Screen.width / 1280f, Screen.height / 720f);
            Vector3 offset = new((Screen.width - 1280 * scale) * .5f, (Screen.height - 720 * scale) * .5f);
            GUI.matrix = Matrix4x4.TRS(offset, Quaternion.identity, new Vector3(scale, scale, 1));
            Draw(new Rect(440, 199, 400, 336), new Color(0, 0, 0, .14f), 30);
            Draw(new Rect(440, 192, 400, 336), Color.white, 30);
            if (crew && Event.current.type == EventType.Repaint)
            {
                Color original = GUI.color;

                for (int row = 0; row < 5; row++)
                for (int col = 0; col < 5; col++)
                {
                    if (col == 2)
                        continue;
                    GUI.color = new Color(1, 1, 1, col == 0 || col == 4 ? .24f : .12f);
                    int face = (col + row * 3) % 4;
                    var tile = new Rect(451 + col * 75 + row % 2 * 14, 207 + row * 65, 63, 36);
                    GUI.DrawTextureWithTexCoords(tile, crew, new Rect(face * .25f, .475f, .25f, .45f));
                }
                GUI.color = original;
            }
            GUI.Label(new Rect(440, 216, 400, 55), "設定", title);
            if (Button(new Rect(492, 292, 296, 55), "返回"))
                Resume();
            else if (Button(new Rect(492, 361, 296, 55), "重新開始"))
            {
                Resume();
                mission.RestartRound();
            }
            else if (canReturn && Button(new Rect(492, 430, 296, 55), "退出"))
            {
                Resume();
                FireRescueMainMenu.LoadSelection();
            }
            GUI.matrix = previous;
            GUI.depth = oldDepth;
        }

        float CrewScale
        {
            get
            {
                float age = CrewGlass.Now - openedAt;
                float scale = Mathf.Min(Screen.width / 1280f, Screen.height / 720f);
                return scale * (.92f + .08f * Mathf.SmoothStep(0, 1, age / .16f) + .018f * CrewGlass.Pop(age));
            }
        }

        internal void CollectCrewGlass(HudGlass glass)
        {
            float k = CrewScale;
            glass.Add(CrewGlass.Center(new Vector2(Screen.width, Screen.height) * .5f,
                PadPanel.width * k, PadPanel.height * k), 46 * k, true);
        }

        void DrawCrewPause()
        {
            padTitle ??= CrewGlass.Type(font, 31);
            padKey ??= CrewGlass.Type(font, 17);
            padText ??= CrewGlass.Type(font, 23);
            float k = CrewScale;
            float age = CrewGlass.Now - openedAt;
            Draw(new Rect(0, 0, Screen.width, Screen.height),
                new Color(.09f,.075f,.08f,.33f * Mathf.SmoothStep(0,1,age/.15f)), 0);
            var old = GUI.matrix;
            var offset = new Vector3((Screen.width - 1280*k)/2, (Screen.height - 720*k)/2);
            GUI.matrix = Matrix4x4.TRS(offset, Quaternion.identity, new Vector3(k,k,1));
            HudGlass.Draw(PadPanel, 46, .77f);
            int missing = 0, last = -1;
            for (int i = 0; i < LocalPads.Count; i++)
            {
                bool online = LocalPads.Player(i).connected;
                if (!online) { last = i; missing++; }
                if (Event.current.type != EventType.Repaint) continue;
                float x = 640 + 72 * (i - (LocalPads.Count-1)*.5f);
                float y = 225 - 4 * CrewGlass.Pop(age - .035f*i);
                Color color = LocalPads.Colors[i];
                color.a = online ? .52f : .18f;
                var icon = new Rect(x-31, y-31, 62, 62);
                Draw(icon, color, 31);
                CrewGlass.Paint(icon, Color.white, 31, 2);
                if (crew)
                {
                    var original = GUI.color;
                    if (!online) GUI.color = CrewGlass.White(.3f);
                    GUI.DrawTextureWithTexCoords(new Rect(x-28, y-19, 56, 36), crew,
                        new Rect(LocalPads.Card(i)*.25f, .475f, .25f, .48f));
                    GUI.color = original;
                }
                if (!online)
                {
                    var alert = new Rect(x+9, y+8, 25, 25);
                    Draw(alert, new Color(.82f,.18f,.12f), 13);
                    padKey.normal.textColor = Color.white;
                    GUI.Label(alert, "!", padKey);
                    padKey.normal.textColor = CrewGlass.Ink;
                }
            }
            string caption = missing == 0 ? "遊戲暫停" :
                missing == 1 ? "請接回 " + CrewGlass.Ids[last] + " 手把" : "請接回手把";
            GUI.Label(new Rect(PadPanel.x, 263, PadPanel.width, 44), caption, padTitle);
            if (CrewButton(0, "START", "繼續遊戲", missing == 0))
                Resume();
            else if (CrewButton(1, "X", "重新開始", true))
            {
                Resume();
                mission.RestartRound();
            }
            else if (canReturn && CrewButton(2, "BACK", "返回選角", true))
            {
                Resume();
                FireRescueMainMenu.LoadSelection();
            }
            GUI.matrix = old;
        }

        bool CrewButton(int index, string button, string text, bool enabled)
        {
            var rect = new Rect(480, 322+index*69, 320, 57);
            bool hover = enabled && rect.Contains(Event.current.mousePosition);
            float press = hover && Input.GetMouseButton(0) ? 1 : 0;
            var ink = GUI.color;
            if (!enabled) GUI.color = ink*CrewGlass.White(.46f);
            HudGlass.ButtonFace(rect, rect.height/2, hover?1:0, press);
            if (Event.current.type == EventType.Repaint)
                CrewGlass.Key(new Rect(rect.x+14, rect.y+10, 88, 37), button, padKey, -press);
            GUI.Label(new Rect(rect.x+105, rect.y, 176, rect.height), text, padText);
            GUI.color = ink;
            return enabled && GUI.Button(rect, GUIContent.none, GUIStyle.none);
        }

        void CreateStyles()
        {
            font = Font.CreateDynamicFontFromOSFont("Microsoft JhengHei", 26);
            title = new GUIStyle(GUI.skin.label)
            {
                font = font, fontSize = 38, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter,
                normal = { textColor = new Color(.20f, .15f, .13f) }
            };
            action = new GUIStyle(title) { fontSize = 23 };
        }

        bool Button(Rect rect, string text)
        {
            bool hover = rect.Contains(Event.current.mousePosition);
            bool exit=text=="退出";
            HudGlass.ButtonFace(rect,27.5f,hover?1:0,hover && Input.GetMouseButton(0)?1:0,exit);
            action.normal.textColor=exit ? Color.white : HudGlass.Ink;
            GUI.Label(rect, text, action);
            return GUI.Button(rect, GUIContent.none, GUIStyle.none);
        }

        static void Draw(Rect rect, Color color, float radius) =>
            GUI.DrawTexture(rect, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0, color, 0, radius);
    }
}
