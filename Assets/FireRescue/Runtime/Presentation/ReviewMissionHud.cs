using UnityEngine;

namespace FireRescue
{
    public sealed class ReviewMissionHud : MonoBehaviour
    {
        [SerializeField] FirstReviewMission mission;
        [SerializeField] LocalPlayerInput input;
        [SerializeField] PlayerCarryInteraction carry;
        [SerializeField] HoseConnection hose;
        [SerializeField] FluidSource[] supplySlots = System.Array.Empty<FluidSource>();
        Font font;GUIStyle timer,text,hint,result;
        GUIStyle datingText, blockText, browser, contact;
        // GameplayAudio reads the same timeline. Keep the last reply and block on screen before the slam.
        internal static readonly float[] MessageTimes = { 0, 3.4f, 5.9f, 8f, 10.3f };
        internal const float BlockedAt = BookRescueSequence.ImpactAt - 2.5f;
        GUIStyle message, sender, key, action;
        static readonly string[] Buttons = { "WASD", "左鍵", "右鍵", "E", "Q", "R", "滑鼠" };
        static readonly string[] Actions = { "移動", "拿斧／劈門", "噴灑", "拿取／接管", "放下物品", "按住找補給" };
        float[] pressAge = new float[Actions.Length];
        float[] keyboardAge;
        Vector2 initialPointer;
        CrewHud crewHud;
        RescueGuide guide;
        internal RescueGuide.Target? GuideTarget => guide?.Destination;
        float resultAge;
        bool firstPadFrame = true, suppressSkip;
        FirstLevelPause crewPause;
        const float Bottom = 692, RightColumn = 1057, RowPitch = 34;
        static readonly string[] PadButtons = { "左搖桿", "LT", "RT", "A", "B", "LB", "右搖桿" };
        static readonly int[] PadOrder = { 0, 6, 1, 2, 3, 4, 5 };
        public const string RestartHint="按 R 即可重來";
        public bool IsRestartHintVisible=>mission&&mission.CurrentStatus==FirstReviewMission.Status.Failed;

        public void Initialize(FirstReviewMission state,LocalPlayerInput controls,PlayerCarryInteraction items,HoseConnection connection)
        {mission=state;input=controls;carry=items;hose=connection;}
        void Awake(){font=Font.CreateDynamicFontFromOSFont("Microsoft JhengHei",22);}
        void Start()
        {
            var camera = Camera.main;
            if (!camera || !mission || !mission.BookRescue) return;
            guide = new RescueGuide(camera, mission.BookRescue, input, font);
            if (LocalPads.Count > 0 && LocalCrew.Players.Length == LocalPads.Count)
            {
                crewHud = new CrewHud(camera, LocalCrew.Players);
                crewPause = mission.GetComponent<FirstLevelPause>();
                pressAge = new float[PadButtons.Length];
                if (LocalPads.HasKeyboard) keyboardAge = new float[Buttons.Length];
            }
            ThemeMusic.ApplyVolume(PlayerPrefs.GetFloat(FireRescueMainMenu.VolumeKey, 1f));
            gameObject.AddComponent<GameplayAudio>().Bind(mission, hose);
            camera.gameObject.AddComponent<HudGlass>().Bind(this);
            foreach (var source in supplySlots)
                if (source) source.gameObject.AddComponent<SupplyContents>();
            gameObject.AddComponent<BookObjective>().Bind(camera,mission);
        }
        void OnDestroy()
        {
            if(font)Destroy(font);
        }
        void OnGUI()
        {
            if(!mission)return;
            if(timer==null)
            {
                text=new GUIStyle(GUI.skin.label){font=font,fontSize=20,normal={textColor=Color.white}};
                timer=new GUIStyle(text){fontSize=36,alignment=TextAnchor.MiddleCenter,fontStyle=FontStyle.Bold};
                result=new GUIStyle(timer){fontSize=24};
                hint=new GUIStyle(timer){fontSize=16,fontStyle=FontStyle.Normal,normal={textColor=new Color(.85f,.88f,.91f)}};
                key = new GUIStyle(text) { fontSize = 15, fontStyle = FontStyle.Bold,
                    padding = new RectOffset(), alignment = TextAnchor.MiddleCenter,
                    normal = { textColor = new Color(.12f,.16f,.2f) } };
                action = new GUIStyle(key) { fontSize = 17, fontStyle = FontStyle.Bold,
                    normal = { textColor = HudGlass.Ink } };
                message = new GUIStyle(text) { fontSize = 18, alignment = TextAnchor.MiddleLeft, wordWrap = true,
                    padding = new RectOffset(), normal = { textColor = new Color(.08f,.17f,.12f) } };
                sender = new GUIStyle(text) { fontSize = 17, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleLeft,
                    normal = { textColor = new Color(.15f,.17f,.13f) } };
                browser = new GUIStyle(message) { fontSize=15, wordWrap=false, normal={textColor=new Color32(95,94,105,255)} };
                contact = new GUIStyle(browser) { fontSize=19, fontStyle=FontStyle.Bold, normal={textColor=new Color32(57,46,56,255)} };
                datingText = new GUIStyle(message) { fontSize = 20, normal = { textColor = new Color(.25f,.14f,.16f) } };
                blockText = new GUIStyle(datingText) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold, normal = { textColor = new Color(.60f,.12f,.18f) } };
            }
            var old=GUI.matrix;GUI.matrix=Matrix4x4.Scale(new Vector3(Screen.width/1280f,Screen.height/720f,1));
            if (mission.HasDeadline)
            {
                int seconds=Mathf.CeilToInt(mission.Remaining);
                HudGlass.Draw(new Rect(550,12,180,64),28);ShadowLabel(new Rect(550,12,180,60),$"{seconds/60:00}:{seconds%60:00}",timer);
            }
            var sequence = mission.BookRescue;
            if (sequence && sequence.InIntro)
            {
                if (!mission.IsPaused)
                {
                    if (Event.current.type == EventType.Repaint) DrawOpening(sequence);
                    if (HudGlass.SkipButton(SkipRect,action)) sequence.SkipOpening();
                }
                GUI.matrix=old;
                return;
            }
            if (sequence && mission.AllowsInput && Event.current.type == EventType.Repaint)
                DrawControls(sequence);
            if(mission.CurrentStatus==FirstReviewMission.Status.Won && !sequence)
            {
                HudGlass.Draw(Completion,36,.57f);
                var title = timer.normal.textColor;
                timer.normal.textColor = HudGlass.Ink;
                GUI.Label(Completion,"第一關完成！",timer);
                timer.normal.textColor = title;
            }
            else if (CrewResult)
            {
                if (Event.current.type == EventType.Repaint) DrawCrewResult();
            }
            else if(IsRestartHintVisible && crewHud == null)
            {
                // Small text only: no clickable button or large restart dialog.
                ShadowLabel(new Rect(500,305,280,36),"失敗",result);
                ShadowLabel(new Rect(395,342,490,30),RestartHint,hint);
            }
            GUI.matrix=old;
        }

        bool CrewResult => crewHud != null && !mission.IsPaused &&
            (IsRestartHintVisible || mission.CurrentStatus == FirstReviewMission.Status.Won && resultAge >= 1.5f);

        Rect CrewEndBar
        {
            get
            {
                float t = resultAge - (IsRestartHintVisible ? 0 : 1.5f);
                return CrewGlass.Center(new Vector2(640, 582 + 16 * Mathf.SmoothStep(1, 0, t/.2f)),
                    LocalPads.HasKeyboard ? 484 : 398, 61 + 6*CrewGlass.Pop(t));
            }
        }

        void DrawCrewResult()
        {
            if (IsRestartHintVisible) ShadowLabel(new Rect(500,306,280,36),"失敗",result);
            Rect bar = CrewEndBar;
            HudGlass.Draw(bar, bar.height/2, .75f);
            float y = bar.center.y;
            bool mixed = LocalPads.HasKeyboard;
            float cap = mixed ? 82 : 49;
            CrewGlass.Key(new Rect(bar.x+26, y-18, cap, 36), mixed ? "R / X" : "X", key);
            GUI.Label(new Rect(bar.x+26+cap, y-22, 105, 44), "重新開始", action);
            CrewGlass.Key(new Rect(bar.x+146+cap, y-18, mixed ? 127 : 74, 36), mixed ? "退格 / BACK" : "BACK", key);
            GUI.Label(new Rect(bar.xMax-126, y-22, 101, 44), "返回選角", action);
        }

        void DrawOpening(BookRescueSequence story)
        {
            float t = story.IntroAge;
            float alpha = 1 - Mathf.SmoothStep(0,1,Mathf.InverseLerp(
                BookRescueSequence.ImpactAt - .85f, BookRescueSequence.ImpactAt - .3f, t));
            if (alpha > 0)
            {
                Color old = GUI.color;
                GUI.color = new Color(1,1,1,alpha);
                Color ink = new Color32(63,48,52,255);
                Color chrome = new Color32(235,233,237,255);
                Color rose = new Color32(213,53,82,255);
                Color blush = new Color32(255,233,235,255);
                Color muted = new Color32(246,245,248,255);
                bool blocked=t>BlockedAt;
                // Browser chrome, tab and address bar.
                Paint(new Rect(65,90,616,560),new Color(.12f,.06f,.04f,.22f),19);
                Paint(new Rect(65,81,616,560),ink,19);
                Paint(new Rect(68,84,610,554),Color.white,16);
                Paint(new Rect(68,84,610,36),chrome,15);
                Paint(new Rect(68,102,610,19),chrome,0);
                Paint(new Rect(80,97,11,11),new Color32(241,94,87,255),6);
                Paint(new Rect(98,97,11,11),new Color32(249,182,56,255),6);
                Paint(new Rect(116,97,11,11),new Color32(75,186,117,255),6);
                Paint(new Rect(143,90,199,36),Color.white,9);
                GUI.Label(new Rect(155,90,180,30),"心動配對  /  訊息      ×",browser);
                GUI.Label(new Rect(353,88,90,31),"＋",contact);
                GUI.Label(new Rect(81,122,95,32),"←   →   ↻",contact);
                Paint(new Rect(171,125,464,27),muted,14);
                GUI.Label(new Rect(188,124,438,28),"match.local/messages",browser);
                GUI.Label(new Rect(646,120,31,32),"•••",browser);
                Paint(new Rect(68,157,610,2),chrome,0);
                // Inbox rail and the selected conversation.
                Paint(new Rect(216,159,2,477),chrome,0);
                GUI.Label(new Rect(86,169,128,40),"心動配對",blockText);
                Paint(new Rect(79,224,127,57),blush,12);
                Avatar(89,234);
                GUI.Label(new Rect(136,230,66,43),"小芸",contact);
                GUI.Label(new Rect(240,165,70,48),"小芸",contact);
                Paint(new Rect(293,185,10,10),blocked ? chrome : new Color32(40,182,120,255),5);
                GUI.Label(new Rect(311,165,95,48),blocked ? "離線" : "在線上",browser);
                GUI.Label(new Rect(627,166,38,45),"•••",browser);
                Paint(new Rect(218,217,460,1),chrome,0);
                Bubble(387,231,273,67,BookRescueSequence.Joke,true,MessageTimes[0]);
                Bubble(236,306,304,44,"好油喔，我宵夜都快吐出來了",false,MessageTimes[1]);
                Bubble(236,357,222,44,"倒是有本書很適合你",false,MessageTimes[2]);
                Bubble(236,408,236,44,BookRescueSequence.BookTitle,false,MessageTimes[3]);
                Bubble(375,460,285,67,"我書櫃有啊，就在電腦旁邊\n但我一個字都讀不下去",true,MessageTimes[4]);
                Paint(new Rect(218,567,460,1),chrome,0);
                Paint(new Rect(235,580,425,44),blocked ? blush : muted,22);
                if (blocked) GUI.Label(new Rect(235,580,425,44),"對方已封鎖你",blockText);
                else
                {
                    GUI.Label(new Rect(254,580,250,44),"輸入訊息…",browser);
                    Paint(new Rect(584,585,70,34),rose,17);
                    GUI.Label(new Rect(584,585,70,34),"送出",hint);
                }
                void Avatar(float x,float y)
                {
                    Paint(new Rect(x,y,37,37),rose,19);
                    GUI.Label(new Rect(x,y,37,37),"芸",result);
                }
                GUI.color = old;
                void Bubble(float x,float y,float width,float height,string line,bool sent,float start)
                {
                    if (t < start) return;
                    y += 10 * (1 - Mathf.SmoothStep(0,1,(t-start)*5));
                    Paint(new Rect(x,y,width,height),sent ? blush : muted,16);
                    GUI.Label(new Rect(x+16,y,width-32,height),line,datingText);
                }
            }
            if (story.ImpactFlash > 0)
                Paint(new Rect(0,0,1280,720),new Color(.75f,.94f,1,story.ImpactFlash * .26f),0);
        }

        void LateUpdate()
        {
            if (guide != null && mission && mission.AllowsInput) guide.Refresh();
            if (crewHud != null && !mission.IsPaused && (IsRestartHintVisible || mission.CurrentStatus == FirstReviewMission.Status.Won))
                resultAge += CrewGlass.Delta;
            if (!mission || !mission.BookRescue || !input || !input.ReadDevices ||
                !input.isActiveAndEnabled || !Application.isFocused) return;
            if (crewHud != null)
            {
                if (!mission.AllowsInput) return;
                bool moved = false, aimed = false;
                int held = 0;
                for (int i = 0; i < LocalPads.Count; i++)
                {
                    var pad = LocalPads.Player(i);
                    moved |= pad.move.sqrMagnitude > .01f;
                    aimed |= pad.aim.sqrMagnitude > .01f;
                    held |= pad.held;
                }
                // A held across the intro skip hasn't taught the pickup action.
                if (firstPadFrame)
                {
                    suppressSkip = (held & LocalPads.A) != 0;
                    initialPointer = Input.mousePosition;
                    firstPadFrame = false;
                }
                if ((held & LocalPads.A) == 0) suppressSkip = false;
                float dt = CrewGlass.Delta;
                AdvanceHints(dt, moved, (held & LocalPads.Axe) != 0, (held & LocalPads.Spray) != 0,
                    !suppressSkip && (held & LocalPads.A) != 0, (held & LocalPads.B) != 0,
                    (held & LocalPads.Focus) != 0, aimed);
                if (keyboardAge != null)
                    TickKeys(keyboardAge, dt, LocalPlayerInput.KeyboardMove != Vector2.zero,
                        Input.GetMouseButtonDown(0), Input.GetMouseButtonDown(1),
                        Input.GetKeyDown(KeyCode.E), Input.GetKeyDown(KeyCode.Q),
                        LocalPlayerInput.KeyboardScan, ((Vector2)Input.mousePosition-initialPointer).sqrMagnitude > 9);
                crewHud.Update(HintPanel(false), mission.BookRescue.Line != null);
                return;
            }
            bool move = LocalPlayerInput.KeyboardMove != Vector2.zero;
            AdvanceHints(Time.unscaledDeltaTime, move, Input.GetMouseButtonDown(0),
                Input.GetMouseButtonDown(1), Input.GetKeyDown(KeyCode.E),
                Input.GetKeyDown(KeyCode.Q), input.ResourceFocusHeld);
        }

        internal void AdvanceHints(float dt, bool move, bool axe, bool spray, bool take, bool drop, bool scan, bool aim = false)
        {
            if (!mission.AllowsInput) return;
            TickKeys(pressAge, dt, move, axe, spray, take, drop, scan, aim);
        }

        static void TickKeys(float[] ages, float dt, bool move, bool axe, bool spray, bool take,
            bool drop, bool scan, bool aim)
        {
            for (int i=0; i<ages.Length; i++)
            {
                bool pressed = i switch { 0=>move, 1=>axe, 2=>spray, 3=>take, 4=>drop, 5=>scan, _=>aim };
                if (ages[i]>0 || pressed) ages[i]=Mathf.Min(.85f,ages[i]+dt);
            }
        }

        // In a mixed group both sets of controls must have been tried before a row retires.
        float RowAge(int i) => keyboardAge == null ? pressAge[i] : Mathf.Min(pressAge[i],keyboardAge[i]);
        static float HintAlpha(float age) => 1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(.34f,.65f,age));
        float Space(int i) => 1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(.52f,.85f,RowAge(i)));
        internal Rect HintPanel(bool prompt)
        {
            float height=0;
            for(int i=0;i<pressAge.Length;i++) height+=RowPitch*Space(i);
            if (height<=0) return Rect.zero;
            height+=14*Mathf.Clamp01(height/RowPitch);
            float extra = keyboardAge != null ? 66 : 0;
            return new Rect(RightColumn-extra,Bottom-(prompt?50:0)-height,208+extra,height);
        }

        static readonly Rect Completion = new(456,260,368,100);
        static Rect SkipRect => LocalPads.HasKeyboard ? new Rect(1020,644,244,52) : new Rect(1080,644,184,52);
        static readonly Rect Prompt = new(RightColumn,652,208,40);
        internal string PromptText(BookRescueSequence sequence)
        {
            if (LocalPads.Count>0) return null;
            if (hose && hose.IsConnected)
            {
                // Picking up a safe item also disconnects the hose in the same E press.
                if (carry.NearbyItem)
                    return carry.NearbyItem.Supply ? "E　拔管並拿汽水" : "E　拔管並拿書";
                return "E　拔管";
            }
            return sequence.ActionPrompt ?? (input.NearbySource && !carry.IsCarrying ? "E　接管" : null);
        }
        static readonly Rect Warning = new(RightColumn,602,208,40);
        static readonly Rect ElectricalWarning = new(508,24,264,44);
        bool HasSupplyWarning(BookRescueSequence sequence) => LocalPads.Count==0 && hose && hose.IsConnected &&
            !carry.NearbyItem && sequence.ActionPrompt != null;

        internal void CollectGlass(HudGlass glass)
        {
            var sequence = mission.BookRescue;
            if (!sequence) return;
            if (crewPause && mission.IsPaused)
            {
                crewPause.CollectCrewGlass(glass);
                return;
            }
            if (CrewResult)
            {
                var bar = CrewEndBar;
                glass.Add(bar, bar.height/2);
                return;
            }
            if (sequence.InIntro)
            {
                if (!mission.IsPaused) glass.Add(SkipRect,SkipRect.height*.5f);
                return;
            }
            if (!mission.AllowsInput) return;
            guide?.CollectGlass(glass);
            if (sequence.ShowElectricalWarning) glass.Add(ElectricalWarning,22);
            bool prompt = PromptText(sequence) != null;
            var panel = HintPanel(prompt);
            if (HasSupplyWarning(sequence)) { glass.Add(Warning,20); panel.y-=50; }
            if (panel.height>0) glass.Add(panel,Mathf.Min(22,panel.height*.5f));
            if (prompt) glass.Add(Prompt,20);
            crewHud?.CollectGlass(glass);
        }
        void DrawControls(BookRescueSequence sequence)
        {
            guide?.Draw();
            if (sequence.ShowElectricalWarning)
            {
                HudGlass.Draw(ElectricalWarning,22,.85f);
                GUI.Label(ElectricalWarning,"電器火災不能用水撲滅",blockText);
            }
            if (sequence.Line != null) Chat(Bottom, sequence.Line, sequence.MessageAge);
            string prompt = PromptText(sequence);
            if (prompt != null)
            {
                HudGlass.Draw(Prompt,20,.56f);
                GUI.Label(Prompt, prompt, action);
            }
            Rect panel=HintPanel(prompt!=null);
            if (HasSupplyWarning(sequence))
            {
                HudGlass.Draw(Warning,20,.56f);
                GUI.Label(Warning,sequence.ActionPrompt,action);
                panel.y-=50;
            }
            if (panel.height > 0) DrawHints(panel);
            crewHud?.Draw(font);
        }

        void DrawHints(Rect panel)
        {
            HudGlass.Draw(panel,Mathf.Min(22,panel.height*.5f),.50f);
            float y=panel.y+11;
            Color old=GUI.color;
            for (int row=0;row<pressAge.Length;row++)
            {
                int i = crewHud == null ? row : PadOrder[row];
                float alpha = HintAlpha(RowAge(i));
                if (alpha>0)
                {
                    if (keyboardAge != null)
                    {
                        DrawHintKey(new Rect(panel.x+10,y,74,26), Buttons[i], i==5, alpha, keyboardAge[i]);
                        DrawHintKey(new Rect(panel.x+90,y,63,26), PadButtons[i], i==5, alpha, pressAge[i]);
                    }
                    else
                        DrawHintKey(new Rect(panel.x+11,y,76,26), crewHud != null ? PadButtons[i] : Buttons[i], i==5, alpha, pressAge[i]);
                    GUI.color=old*new Color(1,1,1,alpha);
                    GUI.Label(new Rect(panel.xMax-119,y,115,26),i==6 ? "瞄準" : Actions[i],action);
                    GUI.color=old;
                }
                y+=RowPitch*Space(i);
            }
        }

        void DrawHintKey(Rect cap, string label, bool scan, float alpha, float age)
        {
            float push=Mathf.SmoothStep(0,1,age/.085f)
                -1.16f*Mathf.SmoothStep(0,1,(age-.11f)/.13f)
                +.16f*Mathf.SmoothStep(0,1,(age-.24f)/.09f);
            alpha = Mathf.Max(.32f * alpha, HintAlpha(age));
            Paint(new Rect(cap.x,cap.y+2,cap.width,26),new Color(.15f,.20f,.23f,.22f*alpha),10);
            var matrix = GUI.matrix;
            var old = GUI.color;
            GUIUtility.ScaleAroundPivot(new Vector2(1-.09f*push,1-.14f*push),cap.center);
            cap.y+=3*push;
            float frost=Mathf.Lerp(scan?.82f:.68f,.30f,push);
            Paint(cap,new Color(1,1,1,frost*alpha),10);
            GUI.DrawTexture(cap,Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,
                new Color(1,1,1,.56f*alpha),1,10);
            GUI.color=old*new Color(1,1,1,alpha);
            GUI.Label(cap,label,key);
            GUI.matrix=matrix;
            GUI.color=old;
        }

        void Chat(float bottom, string line, float age)
        {
            const float inset = 14;
            const float width = 210;
            float h = Mathf.Ceil(message.CalcHeight(new GUIContent(line), width - inset * 2)) + 23;
            float y = bottom - h;
            var bubble = new Rect(15, y, width, h);
            Color fill = new Color(.55f, .93f, .59f);
            Paint(new Rect(15, y + 4, width, h), new Color(.05f, .14f, .11f, .15f), 20);
            Paint(bubble, fill, 20);
            for (int i = 0; i < 10; i++)
                Paint(new Rect(33 + i * .4f, y - 9 + i, 2 + i * 1.85f, 2), fill, 1);
            if (age < 1.46f)
                line = line.Substring(0, Mathf.Min(line.Length, 1 + Mathf.FloorToInt(age * line.Length / 1.46f)));
            GUI.Label(new Rect(15 + inset, y + 10, width - inset * 2, h - 20), line, message);
            Paint(new Rect(18, y - 58, 143, 43), new Color(1,1,1,.92f), 22);
            GUI.Label(new Rect(69, y - 56, 92, 39), "油膩男子", sender);
            Paint(new Rect(27, y - 38, 34, 16), new Color(.22f,.52f,.29f), 8);
            for (int i = 0; i < 5; i++)
            {
                float a = i * 1.257f;
                Paint(new Rect(34 + 7 * Mathf.Cos(a), y - 49 + 7 * Mathf.Sin(a), 19, 19),
                    Color.Lerp(new Color(.66f,.07f,.13f), new Color(1,.28f,.29f), i * .23f), 10);
            }
            Paint(new Rect(38, y - 45, 12, 12), new Color(.62f,.04f,.10f), 6);
            Paint(new Rect(41, y - 43, 7, 6), new Color(1,.46f,.43f), 3);
        }

        static void Paint(Rect rect, Color colour, float radius) =>
            GUI.DrawTexture(rect, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0f, colour, 0f, radius);
        static void ShadowLabel(Rect rect,string value,GUIStyle style)
        {
            var color=GUI.color;GUI.color=new Color(0,0,0,.85f);
            GUI.Label(new Rect(rect.x+1,rect.y+1,rect.width,rect.height),value,style);
            GUI.color=color;GUI.Label(rect,value,style);
        }
    }
}
