using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Whitemount.WMRuler.Editor
{
    internal static class RulerDrawing
    {
        internal static readonly Color RulerColor = new(1f, 0.88f, 0.58f, 1f);
        internal static readonly Color MoveColor = new(0.32f, 0.91f, 1f, 1f);

        private static GUIStyle labelStyle;
        private static Texture2D labelBackground;
        private static Texture2D toolIcon;

        static RulerDrawing()
        {
            AssemblyReloadEvents.beforeAssemblyReload += ReleaseTextures;
            EditorApplication.quitting += ReleaseTextures;
        }

        internal static Texture2D ToolIcon => toolIcon ??= MakeToolIcon();

        internal static string DistanceText(float unityDistance)
        {
            float meters = unityDistance * RulerSettings.instance.MetersPerUnit;
            return meters.ToString(meters < 10f ? "0.##" : "0.#") + " m";
        }

        internal static void Draw(SceneView view, Vector3 start, Vector3 end, Color color,
            string caption)
        {
            if (Event.current.type != EventType.Repaint || view.camera == null)
                return;

            CompareFunction previousDepth = Handles.zTest;
            Color previousColor = Handles.color;
            Handles.zTest = CompareFunction.Always;

            Handles.color = new Color(0.02f, 0.03f, 0.05f, 0.75f);
            Handles.DrawAAPolyLine(5f, start, end);
            Handles.color = color;
            Handles.DrawAAPolyLine(2.5f, start, end);

            Vector3 direction = end - start;
            if (direction.sqrMagnitude > 0.000001f)
            {
                direction.Normalize();
                Vector3 side = Vector3.Cross(direction, view.camera.transform.forward);
                if (side.sqrMagnitude < 0.0001f)
                    side = Vector3.Cross(direction, view.camera.transform.up);
                side.Normalize();

                DrawEndCap(start, side, color);
                DrawEndCap(end, side, color);
            }

            Handles.zTest = previousDepth;
            Handles.color = previousColor;
            DrawLabel(view, (start + end) * 0.5f, caption);
        }

        private static void DrawEndCap(Vector3 point, Vector3 side, Color color)
        {
            float size = HandleUtility.GetHandleSize(point) * 0.095f;
            Handles.color = new Color(0.02f, 0.03f, 0.05f, 0.75f);
            Handles.DrawAAPolyLine(5f, point - side * size, point + side * size);
            Handles.color = color;
            Handles.DrawAAPolyLine(2.5f, point - side * size, point + side * size);
        }

        private static void DrawLabel(SceneView view, Vector3 world, string caption)
        {
            if (Vector3.Dot(view.camera.transform.forward,
                    world - view.camera.transform.position) <= 0f)
                return;

            labelStyle ??= CreateLabelStyle();
            Vector2 point = HandleUtility.WorldToGUIPoint(world);
            GUIContent content = new(caption);
            Vector2 size = labelStyle.CalcSize(content);
            Rect rect = new(point.x - size.x * 0.5f, point.y - size.y * 0.5f,
                size.x, size.y);
            Handles.BeginGUI();
            GUI.Box(rect, content, labelStyle);
            Handles.EndGUI();
        }

        private static GUIStyle CreateLabelStyle()
        {
            labelBackground = MakeRoundedBackground();
            var style = new GUIStyle(EditorStyles.boldLabel)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = 12,
                padding = new RectOffset(10, 10, 5, 5),
                border = new RectOffset(9, 9, 9, 9),
                normal = { textColor = Color.white, background = labelBackground }
            };
            return style;
        }

        private static Texture2D MakeRoundedBackground()
        {
            const int size = 32;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                name = "wmRuler distance label",
                hideFlags = HideFlags.HideAndDontSave,
                filterMode = FilterMode.Bilinear
            };
            var pixels = new Color32[size * size];
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float dx = Mathf.Max(0f, Mathf.Abs(x - 15.5f) - 10.5f);
                float dy = Mathf.Max(0f, Mathf.Abs(y - 15.5f) - 10.5f);
                float distance = Mathf.Sqrt(dx * dx + dy * dy);
                float edge = 1f - Mathf.Clamp01(distance - 4.5f);
                pixels[y * size + x] = new Color(0.09f, 0.11f, 0.15f,
                    0.96f * edge);
            }

            texture.SetPixels32(pixels);
            texture.Apply(false, true);
            return texture;
        }

        private static Texture2D MakeToolIcon()
        {
            const int size = 32;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                name = "wmRuler tool icon",
                hideFlags = HideFlags.HideAndDontSave,
                filterMode = FilterMode.Bilinear
            };
            var pixels = new Color32[size * size];
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float dx = x - 15.5f;
                float dy = y - 15.5f;
                float along = (dx + dy) * 0.7071068f;
                float across = (dy - dx) * 0.7071068f;
                float edge = Mathf.Max(Mathf.Abs(along) - 12f,
                    Mathf.Abs(across) - 4f);
                float alpha = 1f - Mathf.Clamp01(edge + 0.5f);
                bool tick = across > -2.5f && across < 1.5f &&
                            Mathf.Abs(along - Mathf.Round(along / 5f) * 5f) < 0.8f;
                pixels[y * size + x] = tick
                    ? new Color(0.18f, 0.13f, 0.11f, alpha)
                    : new Color(1f, 0.69f, 0.31f, alpha);
            }

            texture.SetPixels32(pixels);
            texture.Apply(false, true);
            return texture;
        }

        private static void ReleaseTextures()
        {
            if (labelBackground != null)
                Object.DestroyImmediate(labelBackground);
            if (toolIcon != null)
                Object.DestroyImmediate(toolIcon);
            labelBackground = null;
            toolIcon = null;
            labelStyle = null;
        }
    }
}
