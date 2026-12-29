using UnityEngine;

namespace FireRescue
{
    // Sample the already rendered room with the same lens shader as the title menu.
    // IMGUI paints the labels afterwards so lettering never gets refracted.
    [RequireComponent(typeof(Camera))]
    public sealed class HudGlass : MonoBehaviour
    {
        readonly Vector4[] rects = new Vector4[6], styles = new Vector4[6], lights = new Vector4[6];
        ReviewMissionHud hud;
        PickupContextView pickup;
        Material lens;
        int count;
        public static Color Ink => new Color(.115f,.155f,.19f);
        internal void Bind(ReviewMissionHud owner)
        {
            hud = owner;
            pickup = FindAnyObjectByType<PickupContextView>();
            var shader = Resources.Load<Shader>("MenuLiquidGlass");
            if (shader && shader.isSupported) lens = new Material(shader);
        }

        internal void Add(Rect area, float round, bool screen = false, bool hover = false)
        {
            if (count == rects.Length || area.width <= 0 || area.height <= 0) return;
            float x = screen ? 1920f / Screen.width : 1.5f;
            float y = screen ? 1080f / Screen.height : 1.5f;
            rects[count] = new Vector4(area.center.x*x, area.center.y*y, area.width*x*.5f, area.height*y*.5f);
            styles[count] = new Vector4(round*Mathf.Min(x,y), 0, hover ? .63f : 0, hover ? 1 : 0);
            lights[count++] = new Vector4(area.center.x*x, area.y*y,0,0);
        }

        void OnRenderImage(RenderTexture src, RenderTexture dst)
        {
            count = 0;
            if (hud && hud.isActiveAndEnabled && lens)
            {
                hud.CollectGlass(this);
                if (pickup && pickup.isActiveAndEnabled) pickup.CollectGlass(this);
            }
            if (count == 0) { Graphics.Blit(src, dst); return; }
            lens.SetInt("_LensCount", count);
            lens.SetVectorArray("_LensRect", rects);
            lens.SetVectorArray("_LensStyle", styles);
            lens.SetVectorArray("_LensLight", lights);
            Graphics.Blit(src, dst, lens);
        }

        internal static void Draw(Rect area, float radius, float frost = .36f)
        {
            if (Event.current.type != EventType.Repaint) return;
            GUI.DrawTexture(area, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0,
                new Color(1,1,1,frost), 0, radius);
            GUI.DrawTexture(area, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0,
                new Color(1,1,1,.56f), 1, radius);
        }

        internal static void ButtonFace(Rect area, float radius, float focus, float press, bool exit=false)
        {
            if (Event.current.type != EventType.Repaint) return;
            var shadow = area;
            shadow.y += area.height * .055f;
            GUI.DrawTexture(shadow, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0,
                new Color(.10f,.15f,.20f,.14f),0,radius);
            Color tint = exit ? new Color(.81f,.11f,.14f,.84f) : new Color(1,1,1,.59f);
            tint.a += focus*.13f - Mathf.Clamp01(press)*(exit?.10f:.19f);
            GUI.DrawTexture(area,Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,tint,0,radius);
            GUI.DrawTexture(area,Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,
                new Color(1,1,1,.66f+.28f*focus),area.height*.027f,radius);
        }

        internal static bool SkipButton(Rect rect, GUIStyle style)
        {
            bool hover=rect.Contains(Event.current.mousePosition);
            ButtonFace(rect,rect.height*.5f,hover?1:0,hover && Input.GetMouseButton(0)?1:0);
            Rect cap=new(rect.x+rect.height*.16f,rect.y+rect.height*.16f,rect.width*.53f,rect.height*.68f);
            Draw(cap,cap.height*.32f,.68f);
            GUI.Label(cap, LocalPads.HasKeyboard ? "空白鍵 / A" : LocalPads.Count > 0 ? "A" : "空白鍵", style);
            GUI.Label(new Rect(cap.xMax,rect.y,rect.xMax-cap.xMax-rect.height*.10f,rect.height),"跳過",style);
            return GUI.Button(rect,GUIContent.none,GUIStyle.none);
        }
        void OnDestroy() { if (lens) Destroy(lens); }
    }
}
