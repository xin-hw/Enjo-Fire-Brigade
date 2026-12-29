using UnityEngine;
namespace FireRescue
{
    // Reads the very same pickup candidate as E. No duplicate range/LOS rules.
    [DefaultExecutionOrder(100)]
    public sealed class PickupContextView:MonoBehaviour
    {
        public const string LimitMessage="管線已拉緊，繼續拉扯會脫開。按 E 拔管";
        const string ReelMessage="水管收回中";
        [SerializeField] PlayerCarryInteraction carry;
        [SerializeField] HoseConnection hose;
        [SerializeField] FirstReviewMission mission;
        [SerializeField] Camera view;
        [SerializeField] Shader outlineShader;
        CarryItem current;InteractionOutlineTarget target;
        Material gold;Font font;GUIStyle keyStyle,warningStyle;
        public CarryItem CurrentItem=>current;
        public bool IsPickupPromptVisible=>current&&target&&target.IsVisible;
        public bool IsLengthWarningVisible {get;private set;}
        public void Initialize(PlayerCarryInteraction items,HoseConnection connection,FirstReviewMission state,Camera camera,Shader shader)
        {carry=items;hose=connection;mission=state;view=camera;outlineShader=shader;}
        void Awake()
        {
            if(!outlineShader)outlineShader=Shader.Find("FireRescue/InteractionOutline");
            if(outlineShader)gold=new Material(outlineShader){name="Pickup outline",color=new Color(1,.72f,.12f)};
            font=Font.CreateDynamicFontFromOSFont("Microsoft JhengHei",20);
        }
        void LateUpdate()=>Refresh();
        public void Refresh()
        {
            bool active=!mission||mission.AllowsInput;
            var next=active&&carry&&!carry.CanDeliver?carry.NearbyItem:null;
            if(next&&(!next.isActiveAndEnabled||next.IsHeld||next.IsDelivered||!next.IsSafeToTake))next=null;
            if(next!=current)
            {
                if(target)target.SetVisible(null);current=next;target=null;
                if(current)
                {
                    var visual=current.transform.Find("Visual");
                    if (!visual && current.Supply) visual = current.transform;
                    if(visual){target=visual.GetComponent<InteractionOutlineTarget>();if(!target)target=visual.gameObject.AddComponent<InteractionOutlineTarget>();target.SetVisualRoot(visual);}
                }
            }
            if(target)target.SetVisible(gold);
            IsLengthWarningVisible=active&&hose&&hose.IsAtLengthLimit;
        }
        internal void CollectGlass(HudGlass glass) => DrawPrompts(glass);
        void OnGUI() => DrawPrompts(null);
        void DrawPrompts(HudGlass glass)
        {
            // CrewHud shows each player's own pickup and hose actions together.
            if (!view || LocalPads.Count > 0) return;
            float scale=Screen.height/720f;
            if (!glass)
            {
                if(keyStyle==null){keyStyle=new GUIStyle(GUI.skin.label){font=font,fontStyle=FontStyle.Bold,alignment=TextAnchor.MiddleCenter,normal={textColor=HudGlass.Ink}};warningStyle=new GUIStyle(keyStyle){wordWrap=true,fontStyle=FontStyle.Normal};}
                keyStyle.fontSize=Mathf.Max(14,Mathf.RoundToInt(21*scale));warningStyle.fontSize=Mathf.Max(13,Mathf.RoundToInt(18*scale));
            }
            if (mission && mission.BookRescue && mission.AllowsInput && mission.BookRescue.ShelfHint is string shelf)
            {
                var p = view.WorldToScreenPoint(mission.BookRescue.BookPosition);
                float w = Mathf.Max(120f,158f*scale), h = Mathf.Max(30f,38f*scale);
                var label = new Rect(Mathf.Clamp(p.x-w*.5f,4,Screen.width-w-4),
                    Mathf.Max(5,Screen.height-p.y-63*scale-h),w,h);
                if (glass) glass.Add(label,h*.5f,true);
                else { HudGlass.Draw(label,h*.5f,.82f); GUI.Label(label,shelf,keyStyle); }
            }
            else if(IsPickupPromptVisible && !(mission && mission.BookRescue && mission.BookRescue.HoldingBook))
            {
                var p=view.WorldToScreenPoint(current.transform.position+Vector3.up*.18f);
                if(p.z>0&&p.x>=0&&p.x<Screen.width&&p.y>=0&&p.y<Screen.height)
                {
                    var rect=new Rect(p.x+12*scale,Screen.height-p.y-26*scale,46*scale,46*scale);
                    if (glass) glass.Add(rect,16*scale,true);
                    else { HudGlass.Draw(rect,16*scale,.6f); GUI.Label(rect,"E",keyStyle); }
                }
            }
            bool reeling=(!mission||mission.AllowsInput)&&hose&&hose.IsReeling;
            if(IsLengthWarningVisible || reeling)
            {
                float width=Mathf.Min(Screen.width-24,480*scale);var rect=new Rect((Screen.width-width)*.5f,Screen.height-100*scale,width,48*scale);
                if (glass) glass.Add(rect,22*scale,true);
                else { HudGlass.Draw(rect,22*scale,.62f); GUI.Label(rect,reeling?ReelMessage:LimitMessage,warningStyle); }
            }
        }
        void OnDisable(){if(target)target.SetVisible(null);current=null;target=null;IsLengthWarningVisible=false;}
        void OnDestroy(){if(gold)Destroy(gold);if(font)Destroy(font);}
    }
}
