using UnityEngine;

namespace FireRescue
{
    // Small, resolution independent details shared by the station and the in-game labels.
    internal static class CrewGlass
    {
        internal static readonly string[] Ids = { "1P", "2P", "3P", "4P" };
        internal static readonly Color Ink = new Color32(42, 39, 43, 255);
        static readonly Color[] Deep =
        {
            new Color32(13, 83, 58, 255), new Color32(22, 72, 140, 255),
            new Color32(135, 38, 29, 255), new Color32(105, 65, 7, 255)
        };

        // A paused game still needs live controls. In a fixed-step capture the render
        // clock also keeps the rebound independent of screenshot encoding time.
        internal static float Delta => Time.captureDeltaTime > 0 ? Time.captureDeltaTime : Time.unscaledDeltaTime;
        internal static float Now => Time.captureDeltaTime > 0 ? Time.frameCount * Time.captureDeltaTime : Time.unscaledTime;

        internal static Color PlayerInk(int slot) => Deep[slot];
        internal static GUIStyle Type(Font font, int size) => new GUIStyle(GUI.skin.label)
        {
            font = font, fontSize = size, fontStyle = FontStyle.Bold,
            padding = new RectOffset(), alignment = TextAnchor.MiddleCenter, wordWrap = false,
            normal = { textColor = Ink }
        };

        internal static Color White(float alpha) => new Color(1, 1, 1, alpha);
        internal static Rect Center(Vector2 center, float width, float height) =>
            new Rect(center.x - width * .5f, center.y - height * .5f, width, height);
        internal static Rect Expand(Rect area, float extra) =>
            new Rect(area.x - extra, area.y - extra, area.width + extra * 2, area.height + extra * 2);

        internal static void Paint(Rect area, Color color, float radius, float stroke = 0)
        {
            if (area.width <= 0 || area.height <= 0 || color.a <= 0) return;
            GUI.DrawTexture(area, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0, color, stroke, radius);
        }

        internal static void Line(Vector2 a, Vector2 b, float size, Color color)
        {
            Vector2 delta = b - a;
            if (delta.sqrMagnitude < .01f) return;
            var previous = GUI.matrix;
            // Rotate in reference coordinates before the menu's screen scale / letterboxing.
            var angle = Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg;
            GUI.matrix = previous * Matrix4x4.TRS(a, Quaternion.Euler(0, 0, angle), Vector3.one)
                * Matrix4x4.Translate(-a);
            Paint(new Rect(a.x - size * .5f, a.y - size * .5f, delta.magnitude + size, size), color, size * .5f);
            GUI.matrix = previous;
        }

        internal static void Chevron(Vector2 tip, float dx, Color ink)
        {
            float size = Mathf.Abs(dx) * .48f;
            Line(tip, tip + new Vector2(dx, -Mathf.Abs(dx)), size, ink);
            Line(tip, tip + new Vector2(dx, Mathf.Abs(dx)), size, ink);
        }

        // A short compression followed by one release. Sample in unscaled time, even when paused.
        internal static float Pop(float seconds)
        {
            if (seconds < 0 || seconds >= .36f) return 0;
            return -Mathf.SmoothStep(0, .55f, seconds / .063f)
                 + Mathf.SmoothStep(0, 1.55f, (seconds - .063f) / .105f)
                 - Mathf.SmoothStep(0, 1, (seconds - .168f) / .192f);
        }

        internal static void Key(Rect cap, string key, GUIStyle style, float push = 0)
        {
            cap = Center(cap.center, cap.width * (1 + .05f * push), cap.height * (1 + .13f * push));
            float radius = cap.height * .42f;
            var shade = cap;
            shade.y += cap.height * .057f;
            Paint(shade, new Color(.15f, .12f, .14f, .17f), radius);
            Paint(cap, White(.78f - .22f * push), radius);
            Paint(cap, White(.84f), radius, Mathf.Max(1, cap.height * .034f));
            GUI.Label(cap, key, style);
        }

        internal static void PlayerBadge(Rect badge, int slot, GUIStyle style)
        {
            float r = badge.height * .5f;
            var drop = badge;
            drop.y += badge.height * .08f;
            Paint(drop, new Color(.12f, .10f, .12f, .26f), r);
            Paint(badge, White(.91f), r);
            Paint(badge, new Color(LocalPads.Colors[slot].r, LocalPads.Colors[slot].g, LocalPads.Colors[slot].b, .64f), r);
            Paint(badge, White(.91f), r, Mathf.Max(.95f, badge.height * .057f));
            style.normal.textColor = PlayerInk(slot);
            GUI.Label(badge, Ids[slot], style);
        }
    }
}
