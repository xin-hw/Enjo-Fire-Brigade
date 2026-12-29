using UnityEngine;
using static FireRescue.CrewGlass;

namespace FireRescue
{
    // Only visual state lives here. LocalPads owns the actual selection and ready flags.
    internal sealed class CrewSelection
    {
        sealed class Card
        {
            public int owner = -1;
            public bool ready;
            public float change, motion, focus, lockIn, reveal, direction;
            public Color glassTint = Color.white;
            public Rect shape;
            public Vector2 light;
        }

        struct Command
        {
            public string button, label;
            public float cap, width;
            public int pulse;
        }
        readonly Command[] commands = new Command[4];
        const float LaunchWidth = 426, Gap = 32, Inset = 31;
        int commandCount;
        Rect launchHit;
        readonly Card[] cards = { new(), new(), new(), new() };
        readonly float[] keyTimes = { -1, -1, -1, -1 };
        static readonly string[] Counts = { "0 / 4", "1 / 4", "2 / 4", "3 / 4", "4 / 4" };
        const float Radius = 57;
        GUIStyle title, small, id, count, key;
        Texture2D sheen;
        float entered, countTime, stateTime, dockStart, dockTarget, dockChanged;
        int previousCount, frame, readyCount;
        bool active, canStart;
        // Three locked portraits leave only one possible choice for the last player.
        bool CanSwitch => !canStart && cards.Length - readyCount > 1;
        public Rect Header { get; private set; }
        public Rect Dock { get; private set; }
        public float HeaderPulse => Mathf.Abs(Pop(CrewGlass.Now - countTime));
        public float DockPulse => Mathf.Abs(Pop(CrewGlass.Now - stateTime));

        // The station already supplies the refraction pass. A single cached clear-coat
        // mask keeps the curved highlights visible on both light and dark parts of the garage.
        static Texture2D MakeSheen()
        {
            const int width = 192, height = 282;
            var pixels = new Color32[width*height];
            for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
            {
                float u = (x+.5f)/width, v = (y+.5f)/height;
                float dx = (Mathf.Abs(u-.5f)-.5f)*width+29;
                float dy = (Mathf.Abs(v-.5f)-.5f)*height+29;
                float depth = 29 - Mathf.Sqrt(Mathf.Max(dx,0)*Mathf.Max(dx,0) + Mathf.Max(dy,0)*Mathf.Max(dy,0))
                    - Mathf.Min(Mathf.Max(dx,dy),0);
                float light = Mathf.Clamp01(1.4f - u - v*.8f);
                float edge = Mathf.Exp(-Mathf.Abs(depth-3.5f)*.52f) * (.08f+.44f*light);
                float sky = .14f * light * Mathf.SmoothStep(1,0,(v-.12f+.23f*u)/.21f);
                float alpha = (edge + sky) * Mathf.Clamp01(depth);
                pixels[(height-1-y)*width+x] = new Color32(255,255,255,(byte)(alpha*255));
            }
            var mask = new Texture2D(width,height,TextureFormat.RGBA32,true)
                { name = "Crew card highlights", wrapMode = TextureWrapMode.Clamp };
            mask.SetPixels32(pixels);
            mask.Apply(true,true);
            return mask;
        }

        public void Release()
        {
            if (sheen) Object.Destroy(sheen);
        }

        public void Reset()
        {
            active = false;
            previousCount = 0;
            dockTarget = 0;
            launchHit = default;
            canStart = false;
            for (int i = 0; i < cards.Length; i++)
            {
                var c = cards[i];
                c.owner = -1;
                c.ready = false;
                c.focus = c.lockIn = 0;
                c.direction = 0;
                c.glassTint = Color.white;
                c.change = -1;
                keyTimes[i] = -1;
            }
        }

        public void Step()
        {
            if (active && frame == Time.frameCount) return;
            frame = Time.frameCount;
            float now = CrewGlass.Now;
            if (!active)
            {
                active = true;
                entered = stateTime = now;
            }
            if (previousCount > LocalPads.Count) keyTimes[2] = now;
            if (previousCount != LocalPads.Count) countTime = now;
            previousCount = LocalPads.Count;
            if (canStart != LocalPads.CanStart) stateTime = now;
            canStart = LocalPads.CanStart;
            var keys = LocalPads.KeyboardMenu();
            if (keys.Press(LocalPads.Start) && canStart) keyTimes[3] = stateTime = now;
            readyCount = 0;
            for (int i = 0; i < LocalPads.Count; i++)
            {
                var pad = LocalPads.IsKeyboard(i) ? keys : LocalPads.Player(i);
                if (pad.Press(LocalPads.Left | LocalPads.Right)) keyTimes[0] = now;
                if (pad.Press(LocalPads.A)) keyTimes[1] = now;
                if (pad.Press(LocalPads.B)) keyTimes[2] = now;
                if (pad.Press(LocalPads.Start)) keyTimes[3] = stateTime = now;
                if (LocalPads.Ready(i)) readyCount++;
            }

            float open = Mathf.SmoothStep(0, 1, (now - entered) / .32f);
            float nudge = Pop(now - countTime);
            Header = Center(new Vector2(960, 127 - 24 * (1 - open)), 544 + 9*nudge, 103 + 6*nudge);
            float span = LayoutCommands();
            if (span != dockTarget)
            {
                dockStart = dockTarget == 0 ? span : Dock.width;
                dockTarget = span;
                dockChanged = now;
            }
            float bounce = Pop(now - stateTime);
            float length = Mathf.SmoothStep(dockStart, dockTarget, (now - dockChanged) / .19f);
            Dock = Center(new Vector2(960, 932 + 32*(1-open)), length + 12*bounce, 104 + 7*bounce);
            for (int i = 0; i < cards.Length; i++)
            {
                var c = cards[i];
                int slot = LocalPads.Owner(i);
                bool ready = slot >= 0 && LocalPads.Ready(slot);
                if (slot != c.owner || ready != c.ready)
                {
                    c.change = now;
                    c.direction = 0;
                    if (slot >= 0 && c.owner != slot)
                    {
                        var pad = LocalPads.IsKeyboard(slot) ? keys : LocalPads.Player(slot);
                        c.direction = pad.Press(LocalPads.Left) ? -1 : pad.Press(LocalPads.Right) ? 1 : 0;
                    }
                    if (slot != c.owner) c.lockIn = 0;
                    c.owner = slot;
                    c.ready = ready;
                }
                float age = now - c.change;
                float dt = Mathf.Min(.06f, CrewGlass.Delta);
                if (slot >= 0) c.glassTint = Color.Lerp(c.glassTint, LocalPads.Colors[slot], 1 - Mathf.Exp(-dt*19));
                c.focus = Mathf.MoveTowards(c.focus, slot >= 0 ? 1 : 0, dt*6.5f);
                c.lockIn = Mathf.MoveTowards(c.lockIn, ready ? 1 : 0, dt*5.4f);
                c.motion = Pop(age);
                float elapsed = now - entered - .043f*i;
                c.reveal = Mathf.SmoothStep(0, 1, elapsed / .29f);
                float offset = 1 - c.reveal;
                float lift = 16*c.focus + 5*c.motion;
                float drift = c.direction * 10 * (1 - Mathf.SmoothStep(0, 1, age / .23f));
                c.shape = Center(new Vector2(327 + i*422 - drift, 532 - lift + 38*offset),
                    374 + 9*c.focus + 11*c.motion - 12*offset, 556 + 8*c.focus + 22*c.motion - 46*offset);
                c.light = new Vector2(c.shape.x + c.shape.width * Mathf.SmoothStep(.18f, .88f, age/.33f), c.shape.y);
            }
        }

        public void Lens(int index, out Vector4 rect, out Vector4 style, out Vector4 light)
        {
            var c = cards[index];
            Rect r = c.shape;
            rect = new Vector4(r.center.x, r.center.y, r.width/2, r.height/2);
            style = new Vector4(Radius, 0, Mathf.Abs(c.motion), c.focus);
            light = new Vector4(c.light.x, c.light.y, 0, 0);
        }

        public void Draw(Font font, Texture crew, Texture2D[] previews, bool starting)
        {
            if (Event.current.type != EventType.Repaint) return;
            if (title == null)
            {
                title = Type(font, 46);
                small = Type(font, 32);
                id = Type(font, 37);
                count = Type(font, 34);
                key = Type(font, 29);
                sheen = MakeSheen();
            }
            HudGlass.Draw(Header, Header.height/2, .70f);
            var center = Header.center;
            GUI.Label(new Rect(center.x-235, Header.y, 306, Header.height), "選擇消防員", title);
            Paint(Center(center + new Vector2(86, 0), 2.4f, 42), new Color(.2f,.12f,.08f,.21f), 1);
            GUI.Label(Center(center + new Vector2(169, 1), 146, 70), Counts[LocalPads.Count], count);
            for (int i = 0; i < cards.Length; i++) Portrait(cards[i], i, crew, previews);
            DrawDock(starting);
        }

        void Portrait(Card c, int index, Texture crew, Texture2D[] previews)
        {
            int slot = c.owner;
            var card = c.shape;
            Color tint = c.glassTint;
            Paint(card, White(.37f + .05f*c.focus - .11f*Mathf.Abs(c.motion)), Radius);
            tint.a = (.21f + .18f*c.lockIn) * c.focus;
            Paint(card, tint, Radius);
            Paint(card, White(.48f+.42f*c.focus), Radius, 2.5f+2*c.focus);
            if (slot >= 0)
            {
                tint.a = .80f*c.focus;
                Paint(Expand(card, -6), tint, Radius-6, 4);
            }

            GUI.DrawTexture(card, sheen);
            float bottom = card.yMax - 103;
            float lean = c.motion * c.direction * 5;
            float size = (448 + 47*c.focus + 15*c.motion) * (.91f + .09f*c.reveal);
            var feet = new Vector2(card.center.x, bottom);
            for (int i = 0; i < 3; i++)
                Paint(Center(feet, 168 - i*31, 21 - i*5), new Color(.26f,.15f,.1f,.067f), 11);
            var portrait = Center(new Vector2(feet.x + lean, bottom - size*.399f - 7*c.motion),
                size*(.75f - .015f*c.motion), size);
            var old = GUI.color;
            GUI.color = old * White((.90f + .10f*c.focus)*(.42f + .58f*c.reveal));
            if (crew)
                GUI.DrawTextureWithTexCoords(portrait, crew, new Rect(index*.25f, 0, .25f, 1));
            else if (previews != null && FireRescueMainMenu.SkinOrder[index] < previews.Length)
            {
                var image = previews[FireRescueMainMenu.SkinOrder[index]];
                if (image) GUI.DrawTexture(portrait, image, ScaleMode.ScaleToFit);
            }
            GUI.color = old;

            var anchor = new Vector2(card.center.x, card.yMax - 53);
            if (slot < 0)
            {
                var plus = new Color(.22f,.15f,.12f,.48f);
                Paint(Center(anchor, 50, 50), White(.53f), 25);
                Paint(Center(anchor, 24, 5), plus, 3);
                Paint(Center(anchor, 5, 24), plus, 3);
                return;
            }

            float s = Mathf.SmoothStep(0, 1, c.lockIn);
            bool keyboard = LocalPads.IsKeyboard(slot);
            float width = (keyboard ? 192 : 108) + 54*s + 10*c.motion;
            Rect badge = Center(anchor, width, 64 + 6*c.motion);
            Paint(badge, White(.82f), badge.height/2);
            tint.a = .37f + .27f*s;
            Paint(badge, tint, badge.height/2);
            Paint(badge, White(.94f), badge.height/2, 2.5f);
            id.normal.textColor = PlayerInk(slot);
            Vector2 label = anchor - Vector2.right*23*s;
            GUI.Label(Center(label - Vector2.right*(keyboard ? 39 : 0), 86, 63), Ids[slot], id);
            if (keyboard)
            {
                key.normal.textColor = PlayerInk(slot);
                GUI.Label(Center(label + Vector2.right*38, 76, 63), "鍵鼠", key);
                key.normal.textColor = Ink;
            }
            if (CanSwitch && s < .98f)
            {
                Color arrow = PlayerInk(slot);
                arrow.a = 1-s;
                float gap = (keyboard ? 131 : 97) + c.motion*6;
                Chevron(anchor - Vector2.right*gap, 12, arrow);
                Chevron(anchor + Vector2.right*gap, -12, arrow);
            }
            if (s > 0)
            {
                Vector2 mark = anchor + Vector2.right*(keyboard ? 82 : 40);
                float d = 43*s;
                Paint(Center(mark, d, d), PlayerInk(slot), d/2);
                if (s > .40f)
                {
                    Vector2 elbow = mark + new Vector2(-3, 7);
                    Line(mark + new Vector2(-10, 0), Vector2.Lerp(mark + new Vector2(-10, 0), elbow, (s-.4f)*4), 4.8f, Color.white);
                    Line(elbow, Vector2.Lerp(elbow, mark + new Vector2(10, -7), (s-.65f)/.35f), 4.8f, Color.white);
                }
            }
        }

        // Mouse users can select their card, click it again to confirm, and launch
        // with the same all-ready check as a controller or Enter.
        internal bool Click(Vector2 point)
        {
            if (!active) return false;
            if (LocalPads.CanStart && launchHit.Contains(point))
            {
                keyTimes[3] = stateTime = CrewGlass.Now;
                return true;
            }
            for (int i = 0; i < cards.Length; i++)
                if (cards[i].shape.Contains(point)) { LocalPads.ClickPortrait(i); break; }
            return false;
        }

        void AddCommand(string button, float cap, string label, int pulse)
        {
            commands[commandCount++] = new Command { button = button, cap = cap, label = label,
                width = cap + 22 + 32*label.Length, pulse = pulse };
        }

        float LayoutCommands()
        {
            commandCount = 0;
            bool open = LocalPads.Count < cards.Length;
            int kb = LocalPads.KeyboardSlot;
            bool keyboardWaiting = kb >= 0 && !LocalPads.Ready(kb);
            bool padWaiting = readyCount + (keyboardWaiting ? 1 : 0) < LocalPads.Count;
            if (LocalPads.Count > 0 && CanSwitch) AddCommand(null, 98, "選角", 0);
            if (kb < 0 && open) AddCommand("空白鍵", 119, "鍵鼠加入", 1);
            else if (keyboardWaiting) AddCommand("空白鍵", 119, "準備", 1);
            if (open || padWaiting)
                AddCommand("A", 56, !padWaiting ? "手把加入" : open ? "加入／準備" : "準備", 1);
            bool both = kb >= 0 || LocalPads.Count == 0;
            AddCommand(both ? "Esc / B" : "B", both ? 132 : 56,
                LocalPads.Count == 0 ? "返回" : canStart ? "取消準備" : readyCount > 0 ? "取消／退出" : "退出", 2);
            float width = Inset*2 - Gap;
            for (int i=0; i<commandCount; i++) width += commands[i].width + Gap;
            return width + (canStart ? Gap + LaunchWidth - 16 : 0);
        }

        void DrawDock(bool starting)
        {
            float y = Dock.center.y;
            HudGlass.Draw(Dock, Dock.height/2, .70f);
            float x = Dock.center.x - dockTarget/2 + Inset;
            float appear = Mathf.SmoothStep(.42f, 1, (CrewGlass.Now-dockChanged)/.14f);
            var previous = GUI.matrix;
            var original = GUI.color;
            GUI.color = original * White(appear);
            float fit = Mathf.Min(1, Dock.width/dockTarget);
            Vector3 pivot = Dock.center;
            GUI.matrix = previous * Matrix4x4.TRS(pivot, Quaternion.identity, new Vector3(fit,fit,1))
                * Matrix4x4.Translate(-pivot);
            for (int i = 0; i < commandCount; i++)
            {
                var cmd = commands[i];
                float push = Pop(CrewGlass.Now-keyTimes[cmd.pulse]);
                var cap = new Rect(x, y-27, cmd.cap, 54);
                if (cmd.button != null) Key(cap, cmd.button, key, push);
                else
                {
                    Paint(Center(cap.center, cap.width+6*push, cap.height+4*push), White(.82f), 24);
                    Chevron(cap.center-Vector2.right*26, 10, Ink);
                    Chevron(cap.center+Vector2.right*26, -10, Ink);
                }
                GUI.Label(new Rect(cap.xMax+12, y-35, cmd.width-cmd.cap-12, 70), cmd.label, small);
                x += cmd.width + Gap;
            }
            launchHit = default;
            if (canStart)
            {
                var launch = new Rect(x, y-38, LaunchWidth, 76);
                launchHit = Center(Vector2.Lerp(Dock.center, launch.center, fit), LaunchWidth*fit, 76*fit);
                float push = Pop(CrewGlass.Now-keyTimes[3]);
                bool hover = launch.Contains(Event.current.mousePosition);
                Paint(launch, hover ? new Color(.63f,.94f,.76f) : new Color(.77f,.95f,.82f,.93f), 38);
                Paint(launch, White(.9f), 38, 2);
                Key(new Rect(x+12, y-26, 117, 52), "Enter", key, push);
                GUI.Label(new Rect(x+129, y-30, 33, 60), "/", key);
                Key(new Rect(x+162, y-26, 155, 52), "", key, push);
                for (int j=-1; j<=1; j++)
                    Paint(Center(new Vector2(x+189,y+j*8), 24, 4), Ink, 2);
                GUI.Label(new Rect(x+207,y-30,98,60), "START", key);
                small.normal.textColor = PlayerInk(0);
                GUI.Label(new Rect(x+318, y-32, 104, 64), starting ? "出發中" : "出發", small);
                small.normal.textColor = Ink;
            }
            GUI.matrix = previous;
            GUI.color = original;
        }
    }
}
