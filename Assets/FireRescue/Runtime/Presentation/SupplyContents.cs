using System.Collections.Generic;
using UnityEngine;

namespace FireRescue
{
    // The fill follows the source, including when the bottle changes hands.
    public sealed class SupplyContents : MonoBehaviour
    {
        FluidSource source;
        Transform fill, surface;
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
                    var furniture = transform.root.GetComponentInChildren<FirstLevelFurniture>();
                    if (!furniture || !furniture.FitStatue(visual)) return;
                    Part(transform,"Reserve inset",new(0,.122f,-.282f),new(.46f,.17f,.022f),0x594638);
                    fill = Part(transform,"Powder reserve",Vector3.zero,Vector3.one,0xFFE198);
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
            if (!fill) return;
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
                    fill.localPosition = new(.20f*(f-1f),.133f,-.298f);
                    fill.localScale = new(.40f*f,.093f,.014f);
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
            foreach (var material in materials) if (material) Destroy(material);
        }
    }
}
