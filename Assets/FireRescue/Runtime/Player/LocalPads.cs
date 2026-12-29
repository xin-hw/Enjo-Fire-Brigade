using System.Runtime.InteropServices;
using UnityEngine;

namespace FireRescue
{
    // XInput device indices are independent from join order. Read edges once per frame.
    internal static class LocalPads
    {
        internal const int Up=1, Down=2, Left=4, Right=8, Start=16, Back=32, Focus=256,
            A=4096, B=8192, X=16384, Axe=65536, Spray=131072;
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
        internal static Pad Player(int slot) => Get(devices[slot]);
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
        internal static void Join(int device)
        {
            if(Count==4 || System.Array.IndexOf(devices,device,0,Count)>=0) return;
            int card=0;
            while(Owner(card)>=0) card++;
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
                int other=Owner(to);
                if(other<0 || !ready[other])
                {
                    if(other>=0) cards[other]=cards[slot];
                    cards[slot]=to;
                    return;
                }
                to=(to+(pad.Press(Left)?3:1))%4;
            }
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
