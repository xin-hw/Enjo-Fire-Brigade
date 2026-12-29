using UnityEngine;
using static FireRescue.CrewGlass;

namespace FireRescue
{
    // One layout for all controllers. Group identical actions and reserve space for the
    // other players before placing labels. This never changes the world-space aim.
    internal sealed class CrewHud
    {
        sealed class Member
        {
            public LocalPlayerInput player;
            public PlayerCarryInteraction hands;
            public HoseConnection hose;
            public Vector2 feet, aim;
            public Rect badge;
            public int anchor;
            public float aiming, lastAim = -10, pulse = -10;
        }

        enum Action { None, Connect, Remove, Taut, Book, Bottle, Deliver, Gas, Drop, SwapBottle }
        static readonly string[] Labels = { "", "接管", "拔管", "管線拉緊，拔管", "拿書", "拿汽水", "交書", "噴氣", "放下", "換回汽水" };
        struct Group
        {
            public Action action;
            public int players;
            public bool keyboard;
            public float width, keyWidth;
        }

        // Prefer a position under the feet. Try either side before covering another character.
        static readonly Vector2[] Offsets = {
            new(0, 19), new(-32, 17), new(32, 17), new(-51, -4), new(51, -4),
            new(-54, -35), new(54, -35), new(-52, -64), new(52, -64),
            new(0, -95), new(-43,-94), new(43,-94), new(0, 46), new(-46,46), new(46,46)
        };
        readonly Camera view;
        readonly Member[] team;
        readonly Group[] groups = new Group[4];
        int groupCount, previousMask;
        float changed = -10;
        Rect dock;
        GUIStyle number, key, description;

        internal CrewHud(Camera camera, LocalPlayerInput[] players)
        {
            view = camera;
            team = new Member[players.Length];
            for (int i = 0; i < team.Length; i++)
            {
                var player = players[i];
                team[i] = new Member { player = player, hands = player.GetComponent<PlayerCarryInteraction>(),
                    hose = player.GetComponent<HoseConnection>() };
            }
        }

        static Action Available(Member m)
        {
            if (m.hands.CanDeliver) return Action.Deliver;
            var item = m.hands.NearbyItem;
            if (item && item.Supply && m.hands.IsCarrying) return Action.SwapBottle;
            if (item) return item.Supply ? Action.Bottle : Action.Book;
            if (m.hose.IsConnected) return m.hose.IsAtLengthLimit ? Action.Taut : Action.Remove;
            if (m.hands.HeldSupply) return Action.Gas;
            if (m.hands.IsCarrying) return Action.Drop;
            return m.player.NearbySource ? Action.Connect : Action.None;
        }

        Vector2 Point(Vector3 position)
        {
            Vector3 p = view.WorldToViewportPoint(position);
            return new Vector2(p.x*1280, (1-p.y)*720);
        }

        internal void Update(Rect hints, bool chat)
        {
            float now = CrewGlass.Now;
            groupCount = 0;
            int mask = 0;
            for (int i = 0; i < team.Length; i++)
            {
                var m = team[i];
                m.feet = Point(m.player.transform.position);
                bool keyboard = LocalPads.IsKeyboard(i);
                if (keyboard)
                {
                    Vector2 mouse = Input.mousePosition;
                    var cursor = new Vector2(mouse.x*1280/Screen.width, 720-mouse.y*720/Screen.height);
                    if ((cursor-m.aim).sqrMagnitude > .01f || Input.GetMouseButton(0) || Input.GetMouseButton(1))
                        m.lastAim = now;
                    m.aim = cursor;
                    if (Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Q) ||
                        Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1)) m.pulse = now;
                }
                else
                {
                    m.aim = Point(m.player.PadAimPoint);
                    var pad = LocalPads.Player(i);
                    if (pad.aim.sqrMagnitude > .005f || pad.Hold(LocalPads.Axe | LocalPads.Spray)) m.lastAim = now;
                    if (pad.Press(LocalPads.A | LocalPads.B | LocalPads.Spray | LocalPads.Axe)) m.pulse = now;
                }
                m.aiming = Mathf.MoveTowards(m.aiming, now - m.lastAim < .72f ? 1 : 0, CrewGlass.Delta*7);
                var action = Available(m);
                if (action == Action.None) continue;
                mask |= (int)action << (i*4);
                int g = 0;
                // Same action, different buttons: keep E next to the keyboard player and A next to the pads.
                while (g < groupCount && (groups[g].action != action || groups[g].keyboard != keyboard)) g++;
                if (g == groupCount)
                {
                    float keyWidth = keyboard && action == Action.Gas ? 52 : 37;
                    groups[groupCount++] = new Group { action = action, keyboard = keyboard, keyWidth = keyWidth,
                        width = keyWidth + 25 + 19*Labels[(int)action].Length };
                }
                groups[g].players |= 1 << i;
                groups[g].width += 44;
            }
            if (previousMask != mask) changed = now;
            previousMask = mask;
            float width = 16 + 16*(groupCount - 1);
            for (int g = 0; g < groupCount; g++) width += groups[g].width;
            float pop = Pop(now - changed);
            dock = groupCount == 0 ? Rect.zero : Center(new Vector2(640, 674 - 2*pop), width + 7*pop, 48 + 4*pop);
            for (int i = 0; i < team.Length; i++) PlaceBadge(i, hints, chat);
        }

        void PlaceBadge(int slot, Rect hints, bool chat)
        {
            var m = team[slot];
            float best = float.MaxValue;
            int chosen = 0;
            for (int i = 0; i < Offsets.Length; i++)
            {
                var pt = m.feet + Offsets[i];
                pt.x = Mathf.Clamp(pt.x, 25, 1255);
                pt.y = Mathf.Clamp(pt.y, 16, 705);
                var area = Center(pt, 39, 23);
                float cost = (pt - m.feet).sqrMagnitude + (i == m.anchor ? 0 : 350);
                if (area.Overlaps(dock) || area.Overlaps(hints) || (chat && pt.x < 235 && pt.y > 487))
                    cost += 50000;
                for (int j = 0; j < team.Length; j++)
                {
                    var other = team[j];
                    if (j < slot && area.Overlaps(Expand(other.badge, 4))) cost += 100000;
                    // At the bottom of the lawn keep a short tag at the boots, even
                    // when the screen edge consumes part of its usual margin.
                    if (j == slot && i == 0 && pt.y >= other.feet.y + 7) continue;
                    if (area.Overlaps(Center(other.feet - Vector2.up*37, 54, 78))) cost += 15000;
                }
                if (cost >= best) continue;
                best = cost;
                chosen = i;
                m.badge = area;
            }
            m.anchor = chosen;
        }

        internal void CollectGlass(HudGlass glass)
        {
            if (groupCount > 0) glass.Add(dock, dock.height/2);
            for (int i = 0; i < team.Length; i++) glass.Add(team[i].badge, team[i].badge.height/2);
        }

        internal void Draw(Font font)
        {
            number ??= Type(font, 15);
            key ??= Type(font, 16);
            description ??= Type(font, 18);
            Color original = GUI.color;
            for (int i = 0; i < team.Length; i++)
            {
                var m = team[i];
                if (m.aiming > 0)
                {
                    GUI.color = original * White(m.aiming);
                    float d = 19 + 4*Pop(CrewGlass.Now - m.pulse);
                    Paint(Center(m.aim, d+2, d+2), PlayerInk(i), (d+2)/2, 4);
                    Paint(Center(m.aim, d, d), LocalPads.Colors[i], d/2, 2);
                    Paint(Center(m.aim, 4, 4), Color.white, 2);
                    GUI.color = original;
                }
                if (m.anchor != 0)
                {
                    var delta = m.badge.center - m.feet;
                    // Point to the nearest side of the silhouette, never through a helmet.
                    var tip = new Vector2(Mathf.Clamp(delta.x, -22, 22), Mathf.Clamp(delta.y, -73, 1));
                    var start = m.badge.center + Vector2.ClampMagnitude(tip - delta, 32);
                    Line(start, m.badge.center, 3.2f, PlayerInk(i));
                    Line(start, m.badge.center, 1.7f, LocalPads.Colors[i]);
                }
            }
            for (int i = 0; i < team.Length; i++)
                PlayerBadge(team[i].badge, i, number);
            if (groupCount == 0) return;
            float x = dock.x + 8;
            float y = dock.center.y;
            HudGlass.Draw(dock, dock.height/2, .68f);
            for (int g = 0; g < groupCount; g++)
            {
                var group = groups[g];
                float pulse = 0;
                if (g > 0)
                {
                    Paint(Center(new Vector2(x+8, y), 1.5f, 24), new Color(.1f,.1f,.15f,.24f), 1);
                    x += 16;
                }
                for (int i = 0; i < team.Length; i++)
                {
                    if ((group.players & (1 << i)) == 0) continue;
                    PlayerBadge(Center(new Vector2(x+20,y), 39, 27), i, number);
                    float hit = Pop(CrewGlass.Now-team[i].pulse);
                    if (Mathf.Abs(hit) > Mathf.Abs(pulse)) pulse = hit;
                    x += 44;
                }
                string button = group.keyboard
                    ? group.action == Action.Gas ? "右鍵" : group.action == Action.Drop ? "Q" : "E"
                    : group.action == Action.Gas ? "RT" : group.action == Action.Drop ? "B" : "A";
                Key(new Rect(x+3, y-14, group.keyWidth, 28), button, key, pulse);
                x += group.keyWidth;
                string text = Labels[(int)group.action];
                description.normal.textColor = group.action == Action.Taut ? PlayerInk(2) : Ink;
                GUI.Label(new Rect(x+12,y-18,19*text.Length+5,36), text, description);
                x += 25+19*text.Length;
            }
        }
    }
}
