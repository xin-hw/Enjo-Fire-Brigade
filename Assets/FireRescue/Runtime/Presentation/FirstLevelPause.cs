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
            if (!clicked && !Input.GetKeyDown(KeyCode.Escape))
                return;

            if (mission.IsPaused)
                Resume();
            else
            {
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
