using System.Collections.Generic;
using UnityEngine;

namespace FireRescue
{
    // The fill follows the source, including when the bottle changes hands.
    public sealed class SupplyContents : MonoBehaviour
    {
        FluidSource source;
        Transform fill, surface, bag;
        Mesh pouch;
        Font packageFont;
        readonly List<Material> materials = new();
        internal float DisplayedFraction { get; private set; } = -1;

        void Start()
        {
            source = GetComponent<FluidSource>();
            switch (source.Element)
            {
                case ElementKind.Water:
                    // Front of the cistern and the opening in the seat.
                    Part(transform,"Tank inset",new(-.36f,.673f,-.181f),new(.234f,.288f,.026f),0x31556A);
                    Part(transform,"Tank glass",new(-.36f,.673f,-.198f),new(.192f,.25f,.014f),0xDAF5FA);
                    fill = Part(transform,"Tank water",Vector3.zero,Vector3.one,0x069EE6);
                    surface = Part(transform,"Bowl water",Vector3.zero,Vector3.one,0x43C9FE,true);
                    break;
                case ElementKind.DryPowder:
                    var visual = transform.Find("Visual");
                    if (!visual) return;
                    BuildStarchBag(visual);
                    break;
                case ElementKind.CarbonDioxide:
                    // The imported bottle stands on its local +Z axis. Work in
                    // mesh space so the hand rig's scale never changes the reading.
                    var bottle = transform.Find("Visual");
                    if (!bottle) return;
                    fill = Part(bottle,"Cola",Vector3.zero,Vector3.one,0x802C10,true);
                    surface = Part(bottle,"Foam",Vector3.zero,Vector3.one,0xFFCE88,true);
                    fill.localRotation = surface.localRotation = Quaternion.Euler(90,0,0);
                    break;
            }
            Refresh();
        }

        void BuildStarchBag(Transform visual)
        {
            // Reuse the renderer tracked by resource focus, leaving the source and its port intact.
            var renderer = visual.GetComponentInChildren<MeshRenderer>();
            bag = renderer.transform;
            if (bag != visual)
            {
                bag.SetParent(visual,false);
                visual.SetLocalPositionAndRotation(Vector3.zero,Quaternion.identity);
                visual.localScale = Vector3.one;
            }
            bag.SetLocalPositionAndRotation(new(0,.035f,-.19f),Quaternion.Euler(32,0,0));
            var vertices = new List<Vector3>();
            var colors = new List<Color32>();
            var triangles = new List<int>();
            // A puffed pillow pouch narrows into two flat heat seals.
            float[] heights = {0,.045f,.07f,.14f,.25f,.34f,.38f,.39f,.62f,.63f,.69f,.76f,.79f,.82f};
            const int sides = 32;
            for (int row=0;row<heights.Length;row++)
            {
                float y=heights[row];
                float puff=Mathf.Clamp01(Mathf.Min(y-.045f,.76f-y)*7);
                for (int i=0;i<sides;i++)
                {
                    float angle=i*Mathf.PI*2/sides;
                    float x=Mathf.Sin(angle), z=-Mathf.Cos(angle);
                    float depth=y==0 || row==heights.Length-1 ? 0 : .012f+.15f*puff;
                    vertices.Add(new Vector3(x*(.36f-.035f*puff),y,z*depth));
                    Color32 tint = y<.07f || y>=.76f ? new Color32(199,42,39,255) :
                        y>=.39f && y<=.62f ? new Color32(17,113,116,255) :
                        y<=.34f ? new Color32(213,232,238,255) : new Color32(255,250,231,255);
                    if (y<=.34f && y>=.14f && Mathf.Abs(x)<(y<.2f?.9f:.52f)) tint=Color.white;
                    Color shaded=(Color)tint*(.72f+.28f*Mathf.Abs(z));
                    shaded.a=1;
                    colors.Add(shaded);
                    if(row==0) continue;
                    int a=(row-1)*sides+i, b=(row-1)*sides+(i+1)%sides;
                    triangles.AddRange(new[]{a,a+sides,b,b,a+sides,b+sides});
                }
            }
            pouch=new Mesh {name="太白粉 · pillow pack"};
            pouch.SetVertices(vertices);
            pouch.SetColors(colors);
            pouch.SetTriangles(triangles,0);
            pouch.RecalculateNormals();
            renderer.GetComponent<MeshFilter>().sharedMesh=pouch;
            var mat=new Material(Shader.Find("Sprites/Default"));
            materials.Add(mat);
            renderer.sharedMaterials=new[]{mat};
            var title=new GameObject("太白粉").AddComponent<TextMesh>();
            title.transform.SetParent(bag,false);
            title.transform.localPosition=new(0,.539f,-.169f);
            packageFont=Font.CreateDynamicFontFromOSFont("Microsoft JhengHei",48);
            title.font=packageFont;
            title.fontSize=48;
            title.characterSize=.049f;
            title.fontStyle=FontStyle.Bold;
            title.anchor=TextAnchor.MiddleCenter;
            title.text="粉";
            title.GetComponent<MeshRenderer>().sharedMaterial=packageFont.material;
            title.GetComponent<MeshRenderer>().sortingOrder=1;
        }

        Transform Part(Transform parent, string label, Vector3 center, Vector3 size, int rgb, bool round=false)
        {
            var part = GameObject.CreatePrimitive(round ? PrimitiveType.Cylinder : PrimitiveType.Cube);
            part.name = label;
            var collider = part.GetComponent<Collider>();
            collider.enabled = false;
            Destroy(collider);
            var t = part.transform;
            t.SetParent(parent,false);
            t.localPosition = center;
            t.localScale = size;
            var material = new Material(Shader.Find("Sprites/Default")) {
                color = new Color32((byte)(rgb >> 16),(byte)(rgb >> 8),(byte)rgb,255), renderQueue = 2995 };
            materials.Add(material);
            var renderer = part.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            return t;
        }

        void LateUpdate() => Refresh();
        void Refresh()
        {
            if (!fill && !bag) return;
            float f = Mathf.Clamp01(source.RemainingFraction);
            if (f == DisplayedFraction) return;
            DisplayedFraction = f;
            if (fill) fill.gameObject.SetActive(f > 0);
            if (surface) surface.gameObject.SetActive(f > 0);
            switch (source.Element)
            {
                case ElementKind.Water:
                    fill.localPosition = new(-.36f,.548f+.125f*f,-.209f);
                    fill.localScale = new(.192f,.25f*f,.012f);
                    surface.localPosition = new(.126f,.26f+.245f*f,0);
                    surface.localScale = new(.30f+.17f*f,.007f,.18f+.125f*f);
                    break;
                case ElementKind.DryPowder:
                    bag.localScale = new(1,.30f+.70f*f,.15f+.85f*f);
                    break;
                case ElementKind.CarbonDioxide:
                    float h = .039f*f;
                    fill.localPosition = new(0,0,.009f+h*.5f);
                    fill.localScale = new(.0228f,h*.5f,.0228f);
                    surface.localPosition = new(0,0,.009f+h);
                    surface.localScale = new(.023f,.0012f,.023f);
                    break;
            }
        }

        void OnDestroy()
        {
            if (pouch) Destroy(pouch);
            if (packageFont) Destroy(packageFont);
            foreach (var material in materials) if (material) Destroy(material);
        }
    }
}
