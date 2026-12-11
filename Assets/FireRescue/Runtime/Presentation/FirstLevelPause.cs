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

        void Awake()
        {
            mission = GetComponent<FirstReviewMission>();
            canReturn = Application.CanStreamedLevelBeLoaded(FireRescueMainMenu.MenuScene);
        }

        void Update()
        {
            if (!Input.GetKeyDown(KeyCode.Escape))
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
            if (font)
                Destroy(font);
        }

        void OnGUI()
        {
            if (!mission.IsPaused)
                return;
            if (title == null)
                CreateStyles();

            int oldDepth = GUI.depth;
            GUI.depth = -1000;
            Draw(new Rect(0, 0, Screen.width, Screen.height), new Color(0, 0, 0, .42f), 0);
            var previous = GUI.matrix;
            float scale = Mathf.Min(Screen.width / 1280f, Screen.height / 720f);
            Vector3 offset = new((Screen.width - 1280 * scale) * .5f, (Screen.height - 720 * scale) * .5f);
            GUI.matrix = Matrix4x4.TRS(offset, Quaternion.identity, new Vector3(scale, scale, 1));
            Draw(new Rect(440, 226, 400, 268), new Color(.10f, .12f, .13f, .93f), 30);
            GUI.Label(new Rect(440, 250, 400, 55), "暫停", title);
            if (Button(new Rect(492, 326, 296, 55), "繼續遊戲"))
                Resume();
            if (canReturn && Button(new Rect(492, 395, 296, 55), "結束本局並返回選角"))
                FireRescueMainMenu.LoadSelection();
            GUI.matrix = previous;
            GUI.depth = oldDepth;
        }

        void CreateStyles()
        {
            font = Font.CreateDynamicFontFromOSFont("Microsoft JhengHei", 26);
            title = new GUIStyle(GUI.skin.label)
            {
                font = font, fontSize = 38, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter,
                normal = { textColor = Color.white }
            };
            action = new GUIStyle(title) { fontSize = 23 };
        }

        bool Button(Rect rect, string text)
        {
            bool hover = rect.Contains(Event.current.mousePosition);
            Draw(rect, new Color(1, 1, 1, hover ? .16f : .07f), 27.5f);
            GUI.Label(rect, text, action);
            return GUI.Button(rect, GUIContent.none, GUIStyle.none);
        }

        static void Draw(Rect rect, Color color, float radius) =>
            GUI.DrawTexture(rect, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0, color, 0, radius);
    }
}
