using UnityEngine;
using UnityEngine.SceneManagement;

namespace FireRescue
{
    public sealed class FireRescueMainMenu : MonoBehaviour
    {
        public const string FirstLevel = "FirstReview1027";
        internal const string VolumeKey = "FireRescue.MasterVolume";
        const string FullScreenKey = "FireRescue.FullScreen";
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
        static Vector2Int windowSize = new(1280, 720);
#endif
        const float ReleaseLeadTime = .14f;

        [SerializeField] Texture2D titleArt;
        [SerializeField] Texture2D selectionArt;
        [SerializeField] Texture2D[] skinPreviews;
        internal const string MenuScene = "MainMenu";
        static bool returnToSelection;

        internal static void LoadSelection()
        {
            returnToSelection = true;
            SceneManager.LoadScene(MenuScene);
        }

        static readonly Rect Composition = new(0, 0, 1920, 1080);
        static readonly Color Ink = new Color32(55, 31, 26, 255);
        static readonly Color Ivory = new Color32(255, 244, 229, 255);
        static readonly Color LabelOutline = new(0.09f, 0.09f, 0.09f, .9f);
        static readonly Color SliderInk = new Color32(63, 63, 63, 255);
        static readonly Vector2[] TextOutlineOffsets = { new(-1, 0), new(1, 0), new(0, -1), new(0, 1) };
        static readonly string[] MenuItems = { "開始遊玩", "收藏冊", "設定", "離開遊戲" };
        readonly FireGuide guide = new();
        static readonly Rect[] HomePills = { new(75, 470, 320, 72), new(75, 559, 320, 72), new(75, 648, 320, 72), new(75, 737, 320, 72) };
        static readonly Rect[] SettingsPills = { default, new(107, 609, 344, 59), new(107, 703, 344, 67) };
        static readonly Rect[] SkinPills =
        {
            new(785, 906, 84, 74), new(1051, 906, 84, 74),
            new(132, 906, 196, 74), new(1485, 906, 327, 74)
        };
        const int SkinPrevious = 0;
        const int SkinNext = 1;
        const int SkinBack = 2;
        const int SkinPlay = 3;
        static readonly Rect[] SkinCards =
        {
            new(119, 231, 398, 617), new(547, 231, 398, 617),
            new(975, 231, 398, 617), new(1403, 231, 398, 617)
        };
        // Columns on Crew.png map to the existing model / PlayerPrefs IDs.
        internal static readonly int[] SkinOrder = { 1, 0, 3, 2 };
        const float CardRadius = 62;
        readonly float[] emphasis = new float[4];
        readonly CrewSelection teamSelection = new CrewSelection();
        bool showingTeam, teamLobby, controllerPresent;
        int lobbyInputFrame = -1;
        bool TeamScreen => choosingSkin && (teamLobby || LocalPads.Count > 0);
        static readonly Rect JoinHint = new Rect(366, 906, 298, 74);
        readonly Vector4[] cardRects = new Vector4[6];
        readonly Vector4[] cardStyles = new Vector4[6];
        readonly Vector4[] cardLights = new Vector4[6];
        Texture2D garage, crew;
        RenderTexture cardBackdrop;

        internal static Texture2D LoadArt(string file)
        {
            string path = System.IO.Path.Combine(Application.streamingAssetsPath, file);
            if (!System.IO.File.Exists(path))
                return null;
            var art = new Texture2D(2, 2, TextureFormat.RGBA32, true) { wrapMode = TextureWrapMode.Clamp };
            if (art.LoadImage(System.IO.File.ReadAllBytes(path), true))
                return art;
            Destroy(art);
            return null;
        }
        static readonly Rect SettingsPanel = new(75, 404, 409, 400);
        static readonly int LensRectsId = Shader.PropertyToID("_LensRect");
        static readonly int LensStylesId = Shader.PropertyToID("_LensStyle");
        static readonly int LensLightsId = Shader.PropertyToID("_LensLight");
        static readonly int LensCountId = Shader.PropertyToID("_LensCount");

        readonly Vector4[] lensRects = new Vector4[6];
        readonly Vector4[] lensStyles = new Vector4[6];
        readonly Vector4[] lensLights = new Vector4[6];
        readonly DropMotion[] drops = { new(), new(), new(), new(), new(), new() };
        readonly Rect[] animatedPills = new Rect[6];
        Material glass;
        RenderTexture composition;
        Vector2 pointer;
        int pressedIndex = -1;
        int pendingIndex = -1;
        float keyReleaseTime;
        float actionTime;
        bool glassDirty = true;

        Font font;
        GUIStyle label;
        OpeningStory story;
        TitleArtwork titleMotion;
        internal Texture AnimatedTitle => titleMotion.Frame(titleArt);
        GUIStyle heading;
        GUIStyle detail;
        GUIStyle action;
        GUIStyle centeredAction;
        GUIStyle selectionHeading;
        GUIStyle sliderTrack;
        GUIStyle sliderThumb;
        float volume;
        ThemeMusic theme;
        bool settingsOpen;
        bool choosingSkin;
        int chosenSkin;
        bool starting;
        bool keyboardFocus;
        int selection;

        void Awake()
        {
            teamLobby = returnToSelection && LocalPads.Count > 0;
            LocalPads.Reset();
            font = Font.CreateDynamicFontFromOSFont("Microsoft JhengHei", 32);
            volume = Mathf.Clamp01(PlayerPrefs.GetFloat(VolumeKey, 1f));
            if (!FindAnyObjectByType<AudioListener>()) gameObject.AddComponent<AudioListener>();
            ThemeMusic.ApplyVolume(volume);
            if (!returnToSelection) RestoreDisplay();

            var lens = Resources.Load<Shader>("MenuLiquidGlass");
            if (titleArt && lens && lens.isSupported)
                glass = new Material(lens);
            titleMotion = new TitleArtwork();
            if (returnToSelection)
            {
                returnToSelection = false;
                ShowSkinSelection(true);
            }
            else
                story = OpeningStory.Load(font,gameObject);
        }

        void LateUpdate()
        {
            // A return from a mission can open character selection directly.
            bool home = story == null && !choosingSkin && !settingsOpen && !guide.IsOpen && !starting;
            if (home && !theme) theme = gameObject.AddComponent<ThemeMusic>();
            if (theme) theme.SetOnHome(home, pendingIndex >= 0);
        }

        void OnDestroy()
        {
            story?.Release();
            titleMotion?.Dispose();
            teamSelection.Release();
            guide.Release();
            if (font)
                Destroy(font);
            if (glass)
                Destroy(glass);
            if (composition)
                Destroy(composition);
            Destroy(cardBackdrop);
            Destroy(garage);
            Destroy(crew);
        }

        void OnApplicationQuit() => PlayerPrefs.Save();
        void OnApplicationFocus(bool focused)
        {
            if (!focused)
                pressedIndex = -1;
        }

        void PollControllers()
        {
            if (starting || pendingIndex >= 0 || !Application.isFocused) return;
            bool launch = false;
            if (TeamScreen)
            {
                // Use key edges once per frame, not IMGUI key-repeat events.
                lobbyInputFrame = Time.frameCount;
                var keys = LocalPads.KeyboardMenu();
                if (keys.Press(LocalPads.B) && !LocalPads.HasKeyboard)
                {
                    ShowSkinSelection(false);
                    return;
                }
                LocalPads.Select(LocalPads.Keyboard, keys);
                launch = keys.Press(LocalPads.Start);
            }
            controllerPresent = false;
            for (int i=0;i<4;i++)
            {
                var pad = LocalPads.Get(i);
                controllerPresent |= pad.connected;
                if (story != null)
                {
                    if (pad.Press(LocalPads.A|LocalPads.Start)) story.Skip();
                    continue;
                }
                if (choosingSkin)
                {
                    if (LocalPads.Count==0 && pad.Press(LocalPads.B)) { ShowSkinSelection(false); return; }
                    // A pad joining the solo picker must keep the existing mouse
                    // choice. Starting from a pad opens a pad-only lobby instead.
                    if (!TeamScreen && pad.Press(LocalPads.A))
                        LocalPads.Join(LocalPads.Keyboard, chosenSkin);
                    LocalPads.Select(i,pad);
                    launch |= pad.Press(LocalPads.Start);
                    continue;
                }
                if (pad.Press(LocalPads.Up|LocalPads.Down))
                {
                    int items = settingsOpen ? SettingsPills.Length : MenuItems.Length;
                    selection = (selection + (pad.Press(LocalPads.Up) ? items-1 : 1)) % items;
                    keyboardFocus=true;
                }
                if (settingsOpen && pad.Press(LocalPads.B)) { ShowSettings(false); return; }
                if (settingsOpen && selection==0 && pad.Press(LocalPads.Left|LocalPads.Right))
                    SetVolume(volume+(pad.Press(LocalPads.Left)?-.05f:.05f));
                if (!pad.Press(LocalPads.A|LocalPads.Start)) continue;
                if (!settingsOpen && selection==0)
                {
                    ShowSkinSelection(true);
                    teamLobby = true;
                    LocalPads.Join(i);
                    for(int other=i+1;other<4;other++) if(LocalPads.Get(other).Press(LocalPads.A)) LocalPads.Join(other);
                }
                else Activate(selection);
                return;
            }
            if (!controllerPresent)
            {
                if (LocalPads.Count == 1 && LocalPads.IsKeyboard(0))
                {
                    chosenSkin = LocalPads.Card(0);
                    LocalPads.Reset();
                }
                if (LocalPads.Count == 0) teamLobby = false;
            }
            if (choosingSkin && LocalPads.Count>0)
            {
                teamLobby = true;
                chosenSkin=LocalPads.Card(0);
                if (launch && LocalPads.CanStart) QueueAction(SkinPlay);
            }
        }

        void Update()
        {
            if (guide.IsOpen)
            {
                // Closing the book must not send the same key to the title menu.
                guide.PollClose(false);
                lobbyInputFrame = Time.frameCount;
                return;
            }
            PollControllers();
            if (story != null)
            {
                story.UpdateAudio();
                if (story.Finished)
                {
                    story.Release();
                    story = null;
                }
                return;
            }
            float now = TeamScreen ? CrewGlass.Now : Time.unscaledTime;
            if (keyReleaseTime > 0 && now >= keyReleaseTime)
            {
                pressedIndex = -1;
                keyReleaseTime = 0;
            }
            if (pendingIndex >= 0 && now >= actionTime)
            {
                int index = pendingIndex;
                pendingIndex = -1;
                Activate(index);
            }
        }

        void OnGUI()
        {
            if (label == null)
                CreateStyles();

            Fill(new Rect(0, 0, Screen.width, Screen.height), Ink, 0);
            var previous = GUI.matrix;
            float scale = Mathf.Min(Screen.width / Composition.width, Screen.height / Composition.height);
            Vector3 offset = new((Screen.width - Composition.width * scale) * .5f,
                (Screen.height - Composition.height * scale) * .5f, 0);
            GUI.matrix = Matrix4x4.TRS(offset, Quaternion.identity, new Vector3(scale, scale, 1));

            var input = Event.current;
            if (input.type == EventType.Repaint) FitArtwork(scale);
            if (story != null)
            {
                story.Draw(Composition, titleArt, this);
                GUI.matrix = previous;
                return;
            }
            pointer = input.mousePosition;
            if (input.type == EventType.MouseUp && input.button == 0)
                pressedIndex = -1;
            if (!guide.IsOpen) HandleKeyboard(input);
            if (input.type == EventType.Repaint)
            {
                PaintGlass();
                var artwork = composition ? (Texture)composition : CurrentArtwork;
                if (artwork)
                    GUI.DrawTexture(Composition, artwork, ScaleMode.StretchToFill);
            }
            if (guide.IsOpen)
            {
                GUI.matrix = previous;
                guide.Draw(font, controllerPresent);
                return;
            }
            if (settingsOpen)
                DrawSettings();
            else if (choosingSkin)
                DrawSkinSelection();
            else
                DrawHome();
            GUI.matrix = previous;
        }

        void FitArtwork(float scale)
        {
            // The layout stays at 1920 × 1080. Only render the area inside the letterbox.
            int width = Mathf.Max(1, Mathf.RoundToInt(Composition.width * scale));
            int height = Mathf.Max(1, Mathf.RoundToInt(Composition.height * scale));
            titleMotion.Resize(width, height);
            if (!glass || (composition && composition.width == width && composition.height == height)) return;

            Destroy(cardBackdrop);
            cardBackdrop = null;
            Destroy(composition);
            composition = new RenderTexture(width, height, 0) { name = "Menu glass over title art" };
            glassDirty = true;
        }

        void CreateStyles()
        {
            label = new GUIStyle(GUI.skin.label)
            {
                font = font,
                fontStyle = FontStyle.Bold,
                fontSize = 31,
                alignment = TextAnchor.MiddleLeft,
                normal = { textColor = Ink }
            };
            heading = new GUIStyle(label) { fontSize = 46 };
            detail = new GUIStyle(label) { fontSize = 25 };
            action = new GUIStyle(label)
            {
                padding = new RectOffset(30, 28, 0, 0),
                hover = { textColor = Ink },
                active = { textColor = Ink }
            };
            centeredAction = new GUIStyle(label) { alignment = TextAnchor.MiddleCenter, fontSize = 35 };
            selectionHeading = new GUIStyle(heading) { alignment = TextAnchor.MiddleCenter, fontSize = 57 };
            sliderTrack = new GUIStyle { fixedHeight = 24 };
            sliderThumb = new GUIStyle { fixedWidth = 30, fixedHeight = 30 };
        }

        void DrawHome()
        {
            for (int index = 0; index < MenuItems.Length; index++)
                Pill(HomePills[index], MenuItems[index], index, arrow: index == (keyboardFocus ? selection : 0));
        }

        Texture CurrentArtwork => choosingSkin ? (garage ? garage : selectionArt ? selectionArt : titleArt) : AnimatedTitle;

        void DrawSkinSelection()
        {
            if (TeamScreen)
            {
                var input = Event.current;
                if (!starting && pendingIndex < 0 && input.type == EventType.MouseDown && input.button == 0)
                {
                    if (teamSelection.Click(input.mousePosition)) QueueAction(SkinPlay);
                    input.Use();
                }
                teamSelection.Draw(font, crew, skinPreviews, starting || pendingIndex == SkinPlay);
                return;
            }
            DrawPillText(new Rect(400, 102, 1120, 98), "選擇消防員", selectionHeading);
            for (int i = 0; i < SkinOrder.Length; i++)
            {
                Rect card = SkinCards[i];
                if (GUI.Button(card, GUIContent.none, GUIStyle.none) && !starting && pendingIndex < 0)
                    SelectSkin(i);
                if (Event.current.type != EventType.Repaint)
                    continue;

                bool selected = chosenSkin == i;
                float focus = composition ? emphasis[i] : selected ? 1 : 0;
                Fill(card,Color.Lerp(new Color(1,1,1,.29f),new Color(1,.83f,.49f,.70f),focus),CardRadius);
                GUI.DrawTexture(card, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0,
                    new Color(1, 1, 1, .34f + .61f * focus), 2 + 5 * focus, CardRadius);
                float height = 534 + 72 * focus;
                float width = height * .75f;
                Rect portrait = new(card.center.x - width / 2, card.center.y - height / 2, width, height);
                if (crew)
                    GUI.DrawTextureWithTexCoords(portrait, crew, new Rect(i * .25f, 0, .25f, 1));
                else if (skinPreviews != null && SkinOrder[i] < skinPreviews.Length && skinPreviews[SkinOrder[i]])
                    GUI.DrawTexture(portrait, skinPreviews[SkinOrder[i]], ScaleMode.ScaleToFit);
                if (selected)
                    Fill(new Rect(card.center.x - 34, card.yMax - 37, 68, 9), new Color32(143,69,27,255), 5);
            }
            if (controllerPresent && Event.current.type == EventType.Repaint)
            {
                HudGlass.Draw(JoinHint, 37, .65f);
                CrewGlass.Key(new Rect(JoinHint.x + 13, JoinHint.y + 11, 55, 52), "A", centeredAction);
                GUI.Label(new Rect(JoinHint.x + 66, JoinHint.y, 219, 74), "手把加入", centeredAction);
            }
            Pill(SkinPills[SkinPrevious], "‹", SkinPrevious, centered: true);
            Pill(SkinPills[SkinNext], "›", SkinNext, centered: true);
            DrawPillText(new Rect(881, 908, 158, 70), $"{chosenSkin + 1} / {SkinOrder.Length}", centeredAction);
            Pill(SkinPills[SkinBack], "返回", SkinBack, centered: true);
            Pill(SkinPills[SkinPlay], starting ? "載入中…" : "進入第一關", SkinPlay, centered: true);
        }

        void DrawSettings()
        {
            if (!composition)
                Fill(SettingsPanel, Ivory, 38);
            GUI.Label(new Rect(107, 427, 335, 62), "設定", heading);
            GUI.Label(new Rect(107, 506, 215, 38), "總音量", detail);
            detail.alignment = TextAnchor.MiddleRight;
            GUI.Label(new Rect(330, 506, 120, 38), $"{Mathf.RoundToInt(volume * 100)}%", detail);
            detail.alignment = TextAnchor.MiddleLeft;

            Rect slider = new(107, 553, 344, 30);
            if (keyboardFocus && selection == 0)
                Fill(new Rect(slider.x - 7, slider.y - 6, slider.width + 14, 42),
                    new Color32(247, 214, 188, 255), 21);
            Rect track = new(slider.x + 15, slider.center.y - 4, slider.width - 30, 8);
            Fill(track, new Color32(224, 200, 183, 255), 4);
            Fill(new Rect(track.x, track.y, track.width * volume, track.height), SliderInk, 4);
            Fill(new Rect(track.x + track.width * volume - 14, slider.y + 1, 28, 28), SliderInk, 14);
            float adjusted = GUI.HorizontalSlider(slider, volume, 0, 1, sliderTrack, sliderThumb);
            if (!Mathf.Approximately(adjusted, volume))
                SetVolume(adjusted);

            Pill(SettingsPills[1], Screen.fullScreen ? "全螢幕　開" : "全螢幕　關", 1);
            Pill(SettingsPills[2], "返回", 2);
        }

        internal void PaintStory(Rect screen,Texture frame,Rect crop,Rect caption,float radius)
        {
            if (!composition)
            {
                GUI.DrawTextureWithTexCoords(screen,frame,crop);
                return;
            }
            var button=OpeningStory.SkipRect;
            WriteLens(0,button,button.height*.5f,false,0,false,button.center);
            if (caption.width>0)
                WriteLens(1,caption,radius,false,0,false,new Vector2(caption.center.x,caption.y));
            var previous=RenderTexture.active;
            var background=RenderTexture.GetTemporary(composition.descriptor);
            Graphics.Blit(frame,background,crop.size,crop.position);
            SetLenses(caption.width>0 ? 2 : 1);
            Graphics.Blit(background,composition,glass);
            RenderTexture.active=previous;
            RenderTexture.ReleaseTemporary(background);
            GUI.DrawTexture(screen,composition);
            glassDirty=true;
        }

        void PaintGlass()
        {
            int lensCount = 0;
            bool team = TeamScreen;
            if (team != showingTeam)
            {
                showingTeam = team;
                teamSelection.Reset();
                glassDirty = true;
            }
            if (team)
            {
                teamSelection.Step();
                Rect header = teamSelection.Header, dock = teamSelection.Dock;
                WriteLens(lensCount++, header, header.height/2, false, teamSelection.HeaderPulse, false, header.center);
                WriteLens(lensCount++, dock, dock.height/2, false, teamSelection.DockPulse, false, dock.center);
            }
            if (choosingSkin && !team && controllerPresent)
                WriteLens(lensCount++, JoinHint, 37, false, 0, false, JoinHint.center);
            if (settingsOpen)
                WriteLens(lensCount++, SettingsPanel, 38, true, 0, false, SettingsPanel.center);

            Rect[] layout = settingsOpen ? SettingsPills : choosingSkin ? SkinPills : HomePills;
            for (int i = settingsOpen ? 1 : 0; !team && i < layout.Length; ++i)
            {
                Rect rest = layout[i];
                bool focused = keyboardFocus ? selection == i : rest.Contains(pointer);
                bool held = pressedIndex == i;
                Vector2 light = keyboardFocus ? rest.center : pointer;
                var drop = drops[i];
                drop.Step(rest, light, held, focused, Mathf.Min(.045f, Time.unscaledDeltaTime));
                Rect shape = animatedPills[i] = drop.Shape(rest);
                WriteLens(lensCount++, shape, shape.height * .5f, settingsOpen,
                    Mathf.Clamp01(drop.Expansion + .19f * drop.Focus), keyboardFocus && focused, drop.Light);
            }

            // The shader supports six lenses per pass. Cache the four cards beneath the buttons.
            if (choosingSkin && composition)
            {
                if (!cardBackdrop)
                    cardBackdrop = new RenderTexture(composition.descriptor);
                bool changed = !cardBackdrop.IsCreated();
                for (int i = 0; i < SkinCards.Length; i++)
                {
                    if (team)
                    {
                        teamSelection.Lens(i, out var rect, out var style, out var light);
                        changed |= cardRects[i] != rect || cardStyles[i] != style || cardLights[i] != light;
                        cardRects[i] = rect;
                        cardStyles[i] = style;
                        cardLights[i] = light;
                        continue;
                    }
                    Rect card = SkinCards[i];
                    changed |= cardRects[i].x != card.center.x;
                    float target = chosenSkin == i ? 1 : card.Contains(pointer) ? .42f : 0;
                    float next = Mathf.MoveTowards(emphasis[i], target, 6 * Time.unscaledDeltaTime);
                    changed |= next != emphasis[i];
                    emphasis[i] = next;
                    cardRects[i] = new Vector4(card.center.x, card.center.y, card.width / 2, card.height / 2);
                    cardStyles[i] = new Vector4(CardRadius, 0, next, next);
                    cardLights[i] = new Vector4(card.center.x, card.y, 0, 0);
                }
                if (changed)
                {
                    var active = RenderTexture.active;
                    glass.SetInt(LensCountId, SkinCards.Length);
                    glass.SetVectorArray(LensRectsId, cardRects);
                    glass.SetVectorArray(LensStylesId, cardStyles);
                    glass.SetVectorArray(LensLightsId, cardLights);
                    Graphics.Blit(CurrentArtwork, cardBackdrop, glass);
                    RenderTexture.active = active;
                    glassDirty = true;
                }
            }
            if (!composition || (choosingSkin && !glassDirty && composition.IsCreated()))
                return;

            glassDirty = false;
            SetLenses(lensCount);
            var previous = RenderTexture.active;
            Graphics.Blit(choosingSkin ? (Texture)cardBackdrop : CurrentArtwork, composition, glass);
            RenderTexture.active = previous;
        }

        void SetLenses(int lensCount)
        {
            glass.SetInt(LensCountId, lensCount);
            glass.SetVectorArray(LensRectsId, lensRects);
            glass.SetVectorArray(LensStylesId, lensStyles);
            glass.SetVectorArray(LensLightsId, lensLights);
        }

        void WriteLens(int slot, Rect shape, float radius, bool overSettings, float energy, bool focused, Vector2 light)
        {
            Vector4 rect = new(shape.center.x, shape.center.y, shape.width * .5f, shape.height * .5f);
            Vector4 style = new(radius, overSettings ? 1 : 0, energy, focused ? 1 : 0);
            Vector4 lighting = new(light.x, light.y, 0, 0);
            glassDirty |= lensRects[slot] != rect || lensStyles[slot] != style || lensLights[slot] != lighting;
            lensRects[slot] = rect;
            lensStyles[slot] = style;
            lensLights[slot] = lighting;
        }

        void Pill(Rect rest, string title, int index, bool arrow = false, bool centered = false)
        {
            var input = Event.current;
            if (input.type == EventType.MouseDown && input.button == 0 && rest.Contains(pointer)
                && pendingIndex < 0 && !starting)
                pressedIndex = index;
            if (GUI.Button(rest, GUIContent.none, GUIStyle.none) && pendingIndex < 0 && !starting)
            {
                selection = index;
                QueueAction(index);
            }

            if (input.type != EventType.Repaint)
                return;
            Rect rect = animatedPills[index];
            bool exit=!choosingSkin && !settingsOpen && index==MenuItems.Length-1;
            HudGlass.ButtonFace(rect,rect.height*.5f,drops[index].Focus,drops[index].Expansion,exit);
            var style=centered ? centeredAction : action;
            style.normal.textColor=exit ? Color.white : HudGlass.Ink;
            style.hover.textColor=style.active.textColor=style.normal.textColor;
            GUI.Label(rect,title,style);
            if (arrow && controllerPresent)
            {
                centeredAction.normal.textColor = HudGlass.Ink;
                CrewGlass.Key(new Rect(rect.xMax - 70, rect.center.y - 24, 50, 48), "A", centeredAction);
            }
            else if (arrow)
            {
                label.normal.textColor = exit ? Color.white : HudGlass.Ink;
                GUI.Label(new Rect(rect.xMax - 62, rect.y, 45, rect.height), "→", label);
                label.normal.textColor = Ink;
            }
        }

        void DrawPillText(Rect rect, string title, GUIStyle style)
        {
            if (!settingsOpen)
            {
                style.normal.textColor = LabelOutline;
                foreach (var offset in TextOutlineOffsets)
                    GUI.Label(new Rect(rect.position + offset, rect.size), title, style);
            }
            style.normal.textColor = settingsOpen ? Ink : Color.white;
            GUI.Label(rect, title, style);
            style.normal.textColor = Ink;
        }

        void QueueAction(int index)
        {
            pendingIndex = index;
            actionTime = (TeamScreen ? CrewGlass.Now : Time.unscaledTime) + ReleaseLeadTime;
        }

        sealed class DropMotion
        {
            float velocity;
            Vector2 pull;
            public float Expansion { get; private set; }
            public float Focus { get; private set; }
            public Vector2 Light { get; private set; }

            public void Step(Rect rest, Vector2 light, bool held, bool focused, float dt)
            {
                // Closed-form damped spring retains the release overshoot at varying frame rates.
                const float damping = 19f;
                const float frequency = 28f;
                float target = held ? 1 : 0;
                float displacement = Expansion - target;
                float wave = (velocity + damping * displacement) / frequency;
                float cosine = Mathf.Cos(frequency * dt);
                float sine = Mathf.Sin(frequency * dt);
                float decay = Mathf.Exp(-damping * dt);
                float offset = displacement * cosine + wave * sine;
                Expansion = target + decay * offset;
                velocity = decay * (frequency * (-displacement * sine + wave * cosine) - damping * offset);
                if (!held && Mathf.Abs(Expansion) < .001f && Mathf.Abs(velocity) < .025f)
                    Expansion = velocity = 0;

                float approach = 1 - Mathf.Exp(-23 * dt);
                Focus = Mathf.MoveTowards(Focus, focused ? 1 : 0, dt * 9);
                Vector2 attraction = Vector2.ClampMagnitude((light - rest.center) * .13f, 11);
                pull = Vector2.Lerp(pull, held ? attraction : Vector2.zero, approach);
                if (!held && pull.sqrMagnitude < .0025f)
                    pull = Vector2.zero;
                Light = focused || held ? light : rest.center;
            }

            public Rect Shape(Rect rest)
            {
                Vector2 size = new(rest.width * (1 + .092f * Expansion + .014f * Focus),
                    rest.height * (1 + .21f * Expansion + .031f * Focus));
                Vector2 center = rest.center + pull - Vector2.up * (3 * Expansion + Focus);
                return new Rect(center - size * .5f, size);
            }
        }

        static void Fill(Rect rect, Color color, float radius)
        {
            if (rect.width > 0 && rect.height > 0)
                GUI.DrawTexture(rect, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0, color, 0, radius);
        }

        void HandleKeyboard(Event input)
        {
            if (input.type == EventType.MouseMove || input.type == EventType.MouseDown)
                keyboardFocus = false;
            if (input.type != EventType.KeyDown || starting || pendingIndex >= 0)
                return;

            if (TeamScreen || lobbyInputFrame == Time.frameCount) return;
            switch (input.keyCode)
            {
                case KeyCode.LeftArrow when choosingSkin:
                case KeyCode.RightArrow when choosingSkin:
                    StepSkin(input.keyCode == KeyCode.LeftArrow ? -1 : 1);
                    selection = SkinPlay;
                    keyboardFocus = true;
                    break;
                case KeyCode.Tab:
                case KeyCode.DownArrow:
                case KeyCode.UpArrow:
                    bool backwards = input.keyCode == KeyCode.UpArrow || input.shift;
                    int count = choosingSkin ? SkinPills.Length : settingsOpen ? SettingsPills.Length : MenuItems.Length;
                    selection = keyboardFocus ? (selection + (backwards ? count - 1 : 1)) % count : backwards ? count - 1 : 0;
                    keyboardFocus = true;
                    break;
                case KeyCode.Return:
                case KeyCode.KeypadEnter:
                    if (!settingsOpen || selection != 0)
                    {
                        keyboardFocus = true;
                        pressedIndex = selection;
                        keyReleaseTime = Time.unscaledTime + .075f;
                        QueueAction(selection);
                        actionTime += .075f;
                    }
                    break;
                case KeyCode.LeftArrow when settingsOpen && selection == 0:
                case KeyCode.RightArrow when settingsOpen && selection == 0:
                    keyboardFocus = true;
                    SetVolume(volume + (input.keyCode == KeyCode.RightArrow ? .05f : -.05f));
                    break;
                case KeyCode.Escape when settingsOpen:
                    ShowSettings(false);
                    break;
                case KeyCode.Escape when choosingSkin:
                    ShowSkinSelection(false);
                    break;
                default:
                    return;
            }
            input.Use();
        }

        void Activate(int index)
        {
            if (choosingSkin)
            {
                if (index == SkinBack)
                    ShowSkinSelection(false);
                else if (index == SkinPlay)
                {
                    if (TeamScreen && !LocalPads.CanStart) return;
                    if (LocalPads.Count == 1 && LocalPads.IsKeyboard(0))
                    {
                        chosenSkin = LocalPads.Card(0);
                        LocalPads.Reset();
                    }
                    if (LocalPads.Count==0) FirefighterSkin.Save(SkinOrder[chosenSkin]);
                    starting = true;
                    SceneManager.LoadSceneAsync(FirstLevel);
                }
                else if (index == SkinPrevious || index == SkinNext)
                    StepSkin(index == SkinPrevious ? -1 : 1);
                return;
            }

            if (settingsOpen)
            {
                if (index == 1)
                    ToggleFullscreen();
                else if (index == 2)
                    ShowSettings(false);
                return;
            }

            switch (index)
            {
                case 0:
                    ShowSkinSelection(true);
                    break;
                case 1:
                    guide.Open();
                    break;
                case 2:
                    ShowSettings(true);
                    break;
                case 3:
                    Application.Quit();
                    break;
            }
        }

        void ShowSkinSelection(bool open)
        {
            if (!open)
            {
                teamLobby = false;
                LocalPads.Reset();
            }
            choosingSkin = open;
            if (open)
            {
                if (!garage) garage = LoadArt("Garage.jpg");
                if (!crew) crew = LoadArt("Crew.png");
                chosenSkin = Mathf.Max(0, System.Array.IndexOf(SkinOrder, FirefighterSkin.SavedIndex));
            }
            selection = open ? SkinPlay : 0;
            pressedIndex = -1;
            glassDirty = true;
        }

        void SelectSkin(int index)
        {
            chosenSkin = index;
            selection = SkinPlay;
        }

        void StepSkin(int direction)
        {
            int count = SkinOrder.Length;
            SelectSkin((chosenSkin + direction + count) % count);
        }

        void ShowSettings(bool open)
        {
            settingsOpen = open;
            glassDirty = true;
            pressedIndex = -1;
            selection = open ? 0 : 2;
            if (!open)
                PlayerPrefs.Save();
        }

        void SetVolume(float value)
        {
            volume = Mathf.Clamp01(value);
            ThemeMusic.ApplyVolume(volume);
            PlayerPrefs.SetFloat(VolumeKey, volume);
        }

        static void RestoreDisplay()
        {
            // Keep explicit window sizes for captures and user-supplied launch options.
            bool fullscreen = PlayerPrefs.GetInt(FullScreenKey, Screen.fullScreen ? 1 : 0) != 0;
            foreach (string arg in System.Environment.GetCommandLineArgs())
            {
                if (arg == "-screen-width" || arg == "-screen-height") return;
                if (arg == "-screen-fullscreen") fullscreen = Screen.fullScreen;
            }
            SetFullscreen(fullscreen);
        }

        static void SetFullscreen(bool fullscreen)
        {
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
            // Unity can remember a low-resolution back buffer even in borderless fullscreen.
            // currentResolution also reports that buffer on Windows, not the desktop size.
            var display = Screen.mainWindowDisplayInfo;
            if (fullscreen && display.width > 0 && display.height > 0)
            {
                if (!Screen.fullScreen) windowSize = new Vector2Int(Screen.width, Screen.height);
                if (!Screen.fullScreen || Screen.width != display.width || Screen.height != display.height)
                    Screen.SetResolution(display.width, display.height, FullScreenMode.FullScreenWindow);
                return;
            }
            if (!fullscreen && Screen.fullScreen)
            {
                // Simply clearing fullScreen leaves a desktop-sized window under the taskbar.
                var area = display.workArea;
                float fit = Mathf.Min(1f, .92f * area.width / windowSize.x, .92f * area.height / windowSize.y);
                if (fit <= 0) fit = 1;
                Screen.SetResolution(Mathf.RoundToInt(windowSize.x * fit), Mathf.RoundToInt(windowSize.y * fit),
                    FullScreenMode.Windowed);
                return;
            }
#endif
            if (Screen.fullScreen != fullscreen) Screen.fullScreen = fullscreen;
        }

        void ToggleFullscreen()
        {
            bool fullscreen = !Screen.fullScreen;
            SetFullscreen(fullscreen);
            PlayerPrefs.SetInt(FullScreenKey, fullscreen ? 1 : 0);
            PlayerPrefs.Save();
        }
    }
}
