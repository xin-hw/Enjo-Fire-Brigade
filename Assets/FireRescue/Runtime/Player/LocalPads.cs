using System.Runtime.InteropServices;
using UnityEngine;

namespace FireRescue
{
    // A seat belongs to one XInput device or to the shared keyboard and mouse.
    // Seat order, physical controller index and the chosen portrait are independent.
    internal static class LocalPads
    {
        internal const int Up=1, Down=2, Left=4, Right=8, Start=16, Back=32, Focus=256,
            A=4096, B=8192, X=16384, Y=32768, Axe=65536, Spray=131072;
        [StructLayout(LayoutKind.Sequential)]
        internal struct State
        {
            public uint packet;
            public ushort buttons;
            public byte lt, rt;
            public short lx, ly, rx, ry;
        }
#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
        [DllImport("xinput1_4.dll")]
        static extern uint XInputGetState(uint index, out State state);
#endif
        internal struct Pad
        {
            public bool connected;
            public int held, down;
            public Vector2 move, aim;
            public bool Press(int mask) => (down & mask) != 0;
            public bool Hold(int mask) => (held & mask) != 0;
        }
        internal const int Keyboard = -1;
        static readonly Pad[] pads = new Pad[4];
        static readonly int[] devices = new int[4];
        static readonly int[] cards = new int[4];
        static readonly bool[] ready = new bool[4];
        static int frame = -1;
        static bool unavailable;
        internal static int Count { get; private set; }
        internal static readonly Color[] Colors = { new Color32(66,202,133,255),new Color32(83,163,255,255),
            new Color32(255,102,85,255),new Color32(255,201,68,255) };
        internal static void Reset() { Count=0; System.Array.Clear(ready,0,4); }
        internal static int Card(int slot) => cards[slot];
        internal static bool Ready(int slot) => ready[slot];
        internal static int Owner(int card) => System.Array.IndexOf(cards,card,0,Count);
        internal static int KeyboardSlot => System.Array.IndexOf(devices, Keyboard, 0, Count);
        internal static bool HasKeyboard => KeyboardSlot >= 0;
        internal static bool IsKeyboard(int slot) => slot >= 0 && slot < Count && devices[slot] == Keyboard;

        // The mouse uses a screen position, never a synthetic right stick. Only the
        // keyboard owner reads the normal keyboard gameplay path in LocalPlayerInput.
        internal static Pad Player(int slot)
        {
            if (slot < 0 || slot >= Count) return default;
            return IsKeyboard(slot) ? new Pad { connected = true } : Get(devices[slot]);
        }

        internal static Pad KeyboardMenu()
        {
            int keys = 0;
            if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow)) keys |= Left;
            if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow)) keys |= Right;
            if (Input.GetKeyDown(KeyCode.Space)) keys |= A;
            if (Input.GetKeyDown(KeyCode.Escape)) keys |= B;
            if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter)) keys |= Start;
            return new Pad { connected = true, down = keys };
        }
        internal static bool Any(int button)
        {
            for(int i=0;i<Count;i++) if(Player(i).Press(button)) return true;
            return false;
        }
        internal static bool CanStart
        {
            get
            {
                for(int i=0;i<Count;i++) if(!ready[i] || !Player(i).connected) return false;
                return Count>0;
            }
        }
        internal static void Join(int device, int preferredCard = 0)
        {
            if (device < Keyboard || device >= pads.Length || Count == devices.Length ||
                System.Array.IndexOf(devices,device,0,Count) >= 0) return;
            int card = preferredCard;
            if (card < 0 || card >= cards.Length || Owner(card) >= 0)
            {
                card = 0;
                while (Owner(card) >= 0) card++;
            }
            devices[Count]=device;
            cards[Count]=card;
            ready[Count++]=false;
        }
        internal static void Select(int device, Pad pad)
        {
            int slot=System.Array.IndexOf(devices,device,0,Count);
            if(slot<0) { if(pad.Press(A)) Join(device); return; }
            if(!pad.connected || pad.Press(B))
            {
                if(pad.connected && ready[slot]) { ready[slot]=false; return; }
                Count--;
                for(int i=slot;i<Count;i++)
                {
                    devices[i]=devices[i+1]; cards[i]=cards[i+1]; ready[i]=ready[i+1];
                }
                return;
            }
            if(pad.Press(A)) ready[slot]=true;
            if(ready[slot] || !pad.Press(Left|Right)) return;
            int to=(cards[slot]+(pad.Press(Left)?3:1))%4;
            for(int i=0;i<3;i++)
            {
                if (TryChoose(slot, to)) return;
                to=(to+(pad.Press(Left)?3:1))%4;
            }
        }
        static bool TryChoose(int slot, int card)
        {
            int other = Owner(card);
            if (ready[slot] || (other >= 0 && ready[other])) return false;
            if (other >= 0) cards[other] = cards[slot];
            cards[slot] = card;
            return true;
        }

        internal static void ClickPortrait(int card)
        {
            int slot = KeyboardSlot;
            if (slot < 0)
            {
                if (Owner(card) < 0) Join(Keyboard, card);
                return;
            }
            if (cards[slot] == card) ready[slot] = !ready[slot];
            else TryChoose(slot, card);
        }

        static Vector2 Stick(short x,short y)
        {
            Vector2 v=new Vector2(x,y)/32767f;
            return v.normalized*Mathf.InverseLerp(.2f,1,v.magnitude);
        }
        internal static Pad Get(int index)
        {
            if(frame==Time.frameCount) return pads[index];
            frame=Time.frameCount;
            for(int i=0;i<4;i++)
            {
                Pad last=pads[i];
                pads[i]=default;
#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
                if(unavailable || !Application.isFocused) continue;
                State s;
                try { if(XInputGetState((uint)i,out s)!=0) continue; }
                catch(System.DllNotFoundException) { unavailable=true; continue; }
                var move=Stick(s.lx,s.ly);
                int keys=s.buttons;
                if(s.lt>80) keys|=Axe;
                if(s.rt>80) keys|=Spray;
                if(move.x<-.55f) keys|=Left;
                if(move.x>.55f) keys|=Right;
                if(move.y<-.55f) keys|=Down;
                if(move.y>.55f) keys|=Up;
                pads[i]=new Pad{connected=true,held=keys,down=last.connected?keys & ~last.held:0,
                    move=move,aim=Stick(s.rx,s.ry)};
#endif
            }
            return pads[index];
        }
    }
}
