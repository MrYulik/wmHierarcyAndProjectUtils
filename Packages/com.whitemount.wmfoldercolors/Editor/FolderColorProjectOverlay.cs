using UnityEditor;
using UnityEngine;

namespace Whitemount.WMFolderColors.Editor
{
    [InitializeOnLoad]
    internal static class FolderColorProjectOverlay
    {
        private static GUIStyle gridLabelStyle;

        static FolderColorProjectOverlay()
        {
            EditorApplication.projectWindowItemOnGUI += DrawFolder;
        }

        private static void DrawFolder(string guid, Rect itemRect)
        {
            Event current = Event.current;
            if (current.type != EventType.Repaint && current.type != EventType.MouseUp)
                return;

            bool hovered = itemRect.Contains(current.mousePosition);
            FolderAppearance appearance = default;
            bool colored = current.type == EventType.Repaint &&
                           FolderColorDatabase.instance.TryGet(guid, out appearance);
            if (!hovered && !colored)
                return;

            string path = AssetDatabase.GUIDToAssetPath(guid);
            if (!path.StartsWith("Assets/", System.StringComparison.Ordinal) ||
                !AssetDatabase.IsValidFolder(path))
                return;

            bool listView = itemRect.height <= 20f;

            if (colored)
            {
                Texture source = GetSourceIcon(path, listView);
                Texture icon = FolderIconFactory.Get(appearance, source);
                if (icon != null)
                {
                    Rect iconRect = listView
                        ? new Rect(itemRect.x, itemRect.y + (itemRect.height - 16f) * 0.5f,
                            16f, 16f)
                        : GetGridIconRect(itemRect, source);
                    GUI.DrawTexture(iconRect, icon, ScaleMode.ScaleToFit, true);
                }
            }

            if (!hovered)
                return;

            Rect paletteRect = listView
                ? new Rect(itemRect.xMax - 20f, itemRect.y + 1f, 18f, 16f)
                : new Rect(itemRect.xMax - 21f, itemRect.y + 3f, 18f, 18f);

            if (current.type == EventType.Repaint)
            {
                GUI.Box(paletteRect, new GUIContent("●", "Color this folder"),
                    EditorStyles.miniButton);
            }
            else if (current.button == 0 && paletteRect.Contains(current.mousePosition))
            {
                FolderQuickPalettePopup.Show(paletteRect, guid);
                current.Use();
            }
        }

        private static Texture GetSourceIcon(string path, bool listView)
        {
            if (!listView)
            {
                Object folder = AssetDatabase.LoadMainAssetAtPath(path);
                if (folder != null)
                {
                    Texture preview = AssetPreview.GetAssetPreview(folder);
                    if (preview != null)
                        return preview;
                }
            }

            return AssetDatabase.GetCachedIcon(path) ??
                   EditorGUIUtility.IconContent("Folder Icon").image;
        }

        private static Rect GetGridIconRect(Rect itemRect, Texture source)
        {
            gridLabelStyle ??= new GUIStyle("ProjectBrowserGridLabel");
            float labelHeight = gridLabelStyle.fixedHeight;
            if (labelHeight <= 0f)
                labelHeight = 16f;

            Rect imageArea = itemRect;
            imageArea.height = Mathf.Max(1f, imageArea.height - labelHeight);
            Rect drawRect;

            if (source.width > imageArea.width || source.height > imageArea.height)
            {
                float scale = Mathf.Min(imageArea.width / source.width,
                    imageArea.height / source.height);
                float width = source.width * scale;
                float height = source.height * scale;
                drawRect = new Rect(imageArea.x + (imageArea.width - width) * 0.5f,
                    imageArea.y + (imageArea.height - height) * 0.5f,
                    width, height);
            }
            else
            {
                drawRect = new Rect(
                    imageArea.x + Mathf.Round((imageArea.width - source.width) * 0.5f),
                    imageArea.y + Mathf.Round((imageArea.height - source.height) * 0.5f),
                    source.width, source.height);
            }

            // Cover the antialiased edge of Unity's original icon beneath our overlay.
            return new Rect(drawRect.x - 1f, drawRect.y - 1f,
                drawRect.width + 2f, drawRect.height + 2f);
        }
    }
}
