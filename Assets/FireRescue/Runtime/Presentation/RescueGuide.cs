using UnityEngine;
using static FireRescue.CrewGlass;

namespace FireRescue
{
    // One shared objective for the room. Only observe the real doors, supplies and hands:
    // another player can open a route, pick up a dropped item or skip a suggested stop.
    internal sealed class RescueGuide
    {
        readonly struct Member
        {
            internal readonly LocalPlayerInput input;
            internal readonly PlayerCarryInteraction hands;
            internal readonly HoseConnection hose;
            internal readonly FirefighterTools tools;
            internal Member(LocalPlayerInput player)
            {
                input = player;
                hands = player.GetComponent<PlayerCarryInteraction>();
                hose = player.GetComponent<HoseConnection>();
                tools = player.GetComponent<FirefighterTools>();
            }

            internal Vector3 Position => input.transform.position;
            internal bool Pad => input.Slot >= 0 && !LocalPads.IsKeyboard(input.Slot);
            internal bool Axe => tools.SelectedTool == FirefighterTools.Tool.Axe;
        }

        internal enum Target { Entrance, Bathroom, Toilet, Kitchen, Powder, Resident, Study, Soda, Shelf, Book, Delivery, Empty }

        readonly struct Cue
        {
            internal readonly Target target;
            internal readonly Vector3 point;
            internal readonly string title, first, second;
            internal Cue(Target target, Vector3 point, string title, string first, string second)
            {
                this.target = target;
                this.point = point;
                this.title = title;
                this.first = first;
                this.second = second;
            }
        }

        readonly BookRescueSequence story;
        readonly Camera view;
        readonly Member[] members;
        readonly Font font;
        readonly bool mixed;
        static readonly Rect Card = new(15, 94, 202, 137);
        static readonly Color Gold = new Color32(255, 200, 67, 255);
        static readonly Color Brown = new Color32(92, 54, 21, 255);
        GUIStyle heading, instruction, milestone;
        Cue cue;
        float changed;

        internal RescueGuide(Camera camera, BookRescueSequence sequence, LocalPlayerInput player, Font typeface)
        {
            story = sequence;
            view = camera;
            font = typeface;
            var crew = LocalCrew.Players;
            mixed = LocalPads.HasKeyboard && crew.Length > 1;
            members = new Member[Mathf.Max(1, crew.Length)];
            for (int i = 0; i < members.Length; i++)
                members[i] = new Member(crew.Length == 0 ? player : crew[i]);
        }

        static float DistanceSq(Vector3 a, Vector3 b) => (a.x-b.x)*(a.x-b.x) + (a.z-b.z)*(a.z-b.z);

        Member Nearest(Vector3 position)
        {
            Member nearest = members[0];
            for (int i = 1; i < members.Length; i++)
                if (DistanceSq(members[i].Position, position) < DistanceSq(nearest.Position, position))
                    nearest = members[i];
            return nearest;
        }

        Cue Door(Target target, Vector3 point, string title)
        {
            var player = Nearest(point);
            if (DistanceSq(player.Position, point) > 2.25f)
                return new Cue(target, point, title, "靠近黃色記號下的門", "對準門再揮斧頭");
            if (mixed)
                return new Cue(target, point, title, "左鍵 / LT 拿出斧頭", "瞄準門，再按住劈開");
            if (player.Axe)
                return new Cue(target, point, title, "對準黃色記號下的門", player.Pad ? "按住 LT 劈門" : "按住左鍵劈門");
            return new Cue(target, point, title, player.Pad ? "先按 LT 拿出斧頭" : "先按左鍵拿出斧頭", "瞄準門，再按住劈開");
        }

        Cue Resolve()
        {
            if (story.AwaitingEntry)
                return !story.Entry.IsBroken ? Door(Target.Entrance, story.Entrance, "破門進屋") :
                    new Cue(Target.Entrance, story.Entrance, "走進屋裡", "穿過剛劈開的大門", "往左繞過沙發");

            foreach (var m in members)
                if (m.hands.HeldItem == story.Book)
                    return new Cue(Target.Delivery, story.Man.position, "把書交給他", "回左邊廚房找油膩男子",
                        m.Pad ? "靠近他按 A 交書" : "靠近他按 E 交書");

            if (story.BottleGiven) return FindBook();
            if (!story.ManFire.IsBurning)
                return new Cue(Target.Resident, story.Man.position, "等他拿汽水", "他身上的火熄了", "等他把汽水遞給你");
            if (story.Powder.RemainingAmount <= 0)
                return Empty("雕像的粉用完了");

            foreach (var m in members)
                if (m.hose.Source == story.Powder)
                {
                    if (m.Position.z > -.65f && m.Position.x < -1.8f)
                        return new Cue(Target.Resident, story.Man.position, "回廚房救人", "沿石板路回到廚房", "進門再噴粉滅橘火");
                    return new Cue(Target.Resident, story.Man.position, "用雕像的粉滅橘火", "對準油膩男子身上的火",
                        m.Pad ? "按住 RT 噴粉" : "按住右鍵噴粉");
                }

            if (story.KitchenDoor.IsBroken || story.Powder.DrawnAmount > 0)
            {
                var statue = story.Powder.transform.position;
                var player = Nearest(statue);
                if (player.input.NearbySource == story.Powder)
                    return new Cue(Target.Powder, statue, "接上雕像", "靠近白色玫瑰",
                        player.hose.IsConnected ? (player.Pad ? "按 A 拔管，再按 A 接管" : "按 E 拔管，再按 E 接管") :
                        (player.Pad ? "按 A 接管" : "按 E 接管"));
                return new Cue(Target.Powder, statue, "去左上倉庫", "從廚房出去沿石板走",
                    player.hose.IsConnected ? (player.Pad ? "先按 A 拔掉水管" : "先按 E 拔掉水管") : "在白色玫瑰雕像旁接管");
            }

            var kitchen = story.KitchenDoor.BlockingCollider.bounds.center;
            foreach (var m in members)
            {
                if (m.hose.Source != story.Toilet) continue;
                if (story.Toilet.RemainingAmount <= 0)
                    return new Cue(Target.Kitchen, kitchen, "等馬桶回水", m.Pad ? "先放開 RT" : "先放開右鍵", "水箱會自己補水");
                if (DistanceSq(m.Position, kitchen) < 2.25f)
                    return Door(Target.Kitchen, kitchen, "劈開廚房門");
                return new Cue(Target.Kitchen, kitchen, "用水滅紅火",
                    m.Pad ? "按住 RT 噴水" : "按住右鍵噴水",
                    m.Position.x < -1.85f ? "往上找廚房門" : "繞過牆角往左進廚房");
            }

            if (!story.BathroomDoor.IsBroken)
            {
                var door = story.BathroomDoor.BlockingCollider.bounds.center;
                var nearest = Nearest(door);
                if (DistanceSq(nearest.Position, door) < 2.25f)
                    return Door(Target.Bathroom, door, "劈開浴室門");
                return new Cue(Target.Bathroom, door, "去浴室接水", "從沙發下方往左繞", "再往上找浴室門");
            }
            var toilet = story.Toilet.transform.position;
            var visitor = Nearest(toilet);
            return new Cue(Target.Toilet, toilet, "接上馬桶水", "靠近浴室裡的馬桶",
                mixed ? "按 E / A 接管" : visitor.Pad ? "按 A 接管" : "按 E 接管");
        }

        Cue Empty(string title) => new(Target.Empty, default, title,
            mixed ? "按 Esc / START 暫停" : members[0].Pad ? "按 START 暫停" : "按 Esc 暫停",
            mixed ? "按 R / X 重新開始" : members[0].Pad ? "按 X 重新開始" : "按 R 重新開始");

        Cue FindBook()
        {
            var shelf = story.BookPosition;
            bool safe = story.Book.IsSafeToTake;
            if (!safe && story.Soda.RemainingAmount <= 0) return Empty("汽水用完了");
            if (story.StudyClosed)
            {
                var door = story.StudyDoor.BlockingCollider.bounds.center;
                foreach (var m in members)
                    if (m.hands.HeldSupply && DistanceSq(m.Position, door) < 2.25f)
                        return new Cue(Target.Study, door, "劈開書房門",
                            m.Pad ? "按 B 放下汽水" : "按 Q 放下汽水",
                            m.Pad ? "再用 LT 拿斧劈門" : "再用左鍵拿斧劈門");
                if (DistanceSq(Nearest(door).Position, door) < 2.25f)
                    return Door(Target.Study, door, "劈開書房門");
                foreach (var m in members)
                    if (m.hands.HeldSupply && m.Position.x < -1.85f)
                        return new Cue(Target.Study, door, "去右上書房", "從廚房往下繞過牆角", "書在電腦旁的書櫃");
                if (story.BottleHeld || safe)
                    return new Cue(Target.Study, door, "去右上書房", "穿過客廳往右走", "書在電腦旁的書櫃");
            }
            if (!safe)
            {
                foreach (var m in members)
                    if (m.hands.HeldSupply)
                        return new Cue(Target.Shelf, shelf, "汽水滅藍火", "對準電腦旁的書櫃",
                            m.Pad ? "按住 RT 噴氣" : "按住右鍵噴氣");
                return new Cue(Target.Soda, story.Soda.transform.position, "撿回汽水", "用汽水的氣吹熄藍火",
                    mixed ? "按 E / A 拿汽水" : members[0].Pad ? "按 A 拿汽水" : "按 E 拿汽水");
            }
            var reader = Nearest(shelf);
            return new Cue(Target.Book, shelf, "拿起紅色的書", reader.hands.HeldSupply ? "拿書會放下汽水" : "走到黃色記號旁",
                mixed ? "按 E / A 拿書" : reader.Pad ? "按 A 拿書" : "按 E 拿書");
        }

        internal Target Destination => Resolve().target;

        internal void Refresh()
        {
            // The bottle changes hands automatically after his last sip. Skip a sub-second wait prompt.
            if (story.CurrentStage == BookRescueSequence.Stage.Sharing && !story.BottleGiven && cue.title != null)
                return;
            var next = Resolve();
            if (next.title != cue.title) changed = CrewGlass.Now;
            cue = next;
        }

        internal void CollectGlass(HudGlass glass) => glass.Add(Card, 23);

        Vector2 Point(Vector3 position)
        {
            var p = view.WorldToViewportPoint(position);
            return new Vector2(p.x * 1280, (1 - p.y) * 720);
        }

        internal void Draw()
        {
            if (cue.title == null) return;
            if (heading == null)
            {
                heading = Type(font, 21);
                instruction = Type(font, 16);
                instruction.fontStyle = FontStyle.Normal;
                milestone = Type(font, 15);
                heading.alignment = instruction.alignment = TextAnchor.MiddleLeft;
            }
            var shadow = Card;
            shadow.y += 4;
            Paint(shadow, new Color(.07f,.13f,.09f,.16f),23);
            HudGlass.Draw(Card,23,.76f);
            float x = Card.x + 14, y = Card.y + 13;
            bool rescued = story.BottleGiven;
            var first = new Rect(x, y, 92, 26);
            var last = new Rect(x+117, y, 57, 26);
            Paint(first, rescued ? new Color32(171,238,191,255) : Gold, 13);
            Paint(last, rescued ? Gold : White(.6f), 13);
            GUI.Label(first, rescued ? "已滅火" : "救油膩男子", milestone);
            GUI.Label(last, "交書", milestone);
            Chevron(new Vector2(x+107, y+13), -5, Ink);
            float pop = Pop(CrewGlass.Now - changed);
            GUI.Label(new Rect(x, y+33-pop*2, 178, 30), cue.title, heading);
            GUI.Label(new Rect(x, y+68, 180, 24), cue.first, instruction);
            GUI.Label(new Rect(x, y+93, 180, 24), cue.second, instruction);
            if (cue.target == Target.Empty) return;
            DrawTurns();
            DrawMarker(pop);
        }

        // The sofa and the end of the kitchen wall hide two turns on the way to the supplies.
        // Indicate only those bends, keeping burning tiles and the characters unobstructed.
        void DrawTurns()
        {
            if (cue.target == Target.Bathroom || cue.target == Target.Toilet)
            {
                var p = Nearest(cue.point).Position;
                if (p.z < -1.85f)
                {
                    if (p.x > 2.7f) Turn(2.15f, -3.65f, Vector2.left);
                    Turn(.43f, -2.55f, Vector2.down);
                }
            }
            else if (cue.target == Target.Kitchen || cue.target == Target.Delivery)
            {
                foreach (var m in members)
                {
                    if (cue.target == Target.Delivery ? m.hands.HeldItem != story.Book : m.hose.Source != story.Toilet) continue;
                    if (m.Position.x > -.7f && m.Position.z > -1.65f)
                        Turn(.43f, -2.55f, Vector2.up);
                    if (m.Position.x > -.85f) Turn(-1.47f, -3.42f, Vector2.left);
                    break;
                }
            }
            else if (cue.target == Target.Study)
            {
                foreach (var m in members)
                {
                    if (!m.hands.HeldSupply) continue;
                    if (m.Position.x < -1.85f) Turn(-1.47f, -3.42f, Vector2.right);
                    if (m.Position.x < -.3f || (m.Position.x < 1.05f && m.Position.z < -3.1f))
                        Turn(.43f, -2.55f, Vector2.down);
                    break;
                }
            }
        }

        void Turn(float x, float z, Vector2 direction)
        {
            var floor = new Vector3(x,.12f,z);
            if (story.Floor.IsBurningAt(floor,.32f) || DistanceSq(Nearest(floor).Position,floor) < .4f) return;
            var origin = Point(floor + Vector3.up * .64f) + direction * (2 * Mathf.Sin(CrewGlass.Now*4));
            var side = new Vector2(-direction.y,direction.x) * 7;
            for (int i = 0; i < 2; i++)
            {
                var tip = origin + direction * (i * 12 - 2);
                var tail = tip - direction * 7;
                Line(tip,tail+side,8,Brown);
                Line(tip,tail-side,8,Brown);
                Line(tip,tail+side,5,Gold);
                Line(tip,tail-side,5,Gold);
            }
        }

        void DrawMarker(float pop)
        {
            Vector2 tip = Point(cue.point);
            bool resident = cue.target == Target.Resident || cue.target == Target.Delivery;
            if (resident) tip += new Vector2(31,-51);
            else if (cue.target == Target.Powder) tip.y -= 65;
            else if (cue.target == Target.Toilet) tip.y -= 30;
            else if (cue.target == Target.Book || cue.target == Target.Shelf) tip.y -= 12;
            else tip.y -= 34;
            tip.y = Mathf.Max(52,tip.y - 4 - 3*Mathf.Sin(CrewGlass.Now * 3) - 4*pop);
            Vector2 center = tip + (resident ? new Vector2(19,-19) : new Vector2(0,-24));
            Vector2 forward = (tip - center).normalized;
            Vector2 side = new Vector2(-forward.y,forward.x) * 9;
            Paint(Center(center + Vector2.up * 2,36,36),new Color(.24f,.13f,.04f,.34f),18);
            for (int pass = 0; pass < 2; pass++)
            {
                var color = pass == 0 ? Color.white : Gold;
                float width = pass == 0 ? 12 : 7;
                Line(center + 6*forward - side,tip,width,color);
                Line(center + 6*forward + side,tip,width,color);
                Line(center,tip,width,color);
                float size = pass == 0 ? 36 : 31;
                Paint(Center(center,size,size),color,size/2);
            }
            Line(center + new Vector2(0,-8),center + new Vector2(0,1),4.2f,Brown);
            Paint(Center(center + new Vector2(0,8),4.8f,4.8f),Brown,2.4f);
        }
    }
}
