using System.Collections.Generic;
using Unity.Hierarchy;
using Unity.Hierarchy.Editor;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace Whitemount.WMFolderColors.Editor
{
    [InitializeOnLoad]
    internal static class HierarchyFolderOverlay
    {
        private const string StylePath =
            "Packages/com.whitemount.wmfoldercolors/Editor/HierarchyFolder.uss";
        private const string HeaderClass = "wm-hierarchy-folder-header";
        private const string ChildClass = "wm-hierarchy-folder-child";
        private const string ButtonClass = "wm-hierarchy-folder-color-button";
        private const string CountClass = "wm-hierarchy-folder-count";

        private static readonly Dictionary<HierarchyViewItem, GameObject> boundItems = new();
        private static readonly Dictionary<HierarchyViewItem, StyleBackground> originalIcons = new();
        private static readonly Dictionary<Transform, int> objectCounts = new();

        static HierarchyFolderOverlay()
        {
            HierarchyWindow.BindView += OnBindView;
            HierarchyWindow.BindViewItem += OnBindViewItem;
            HierarchyWindow.UnbindViewItem += OnUnbindViewItem;
            EditorApplication.hierarchyWindowItemByEntityIdOnGUI += DrawRow;
            Undo.undoRedoPerformed += RefreshBoundRows;
            EditorApplication.hierarchyChanged += OnHierarchyChanged;
        }

        private static void OnHierarchyChanged()
        {
            HierarchyFolderDatabase.instance.InvalidateLookup();
            RefreshBoundRows();
        }

        internal static void RefreshBoundRows()
        {
            objectCounts.Clear();
            var staleItems = new List<KeyValuePair<HierarchyViewItem, GameObject>>();
            // Binding callbacks may run as Unity rebuilds the hierarchy; use a snapshot.
            var snapshot = new List<KeyValuePair<HierarchyViewItem, GameObject>>(boundItems);
            foreach (KeyValuePair<HierarchyViewItem, GameObject> pair in snapshot)
            {
                if (pair.Key == null || pair.Value == null ||
                    pair.Key.RowContainer == null || pair.Key.RowContainer.panel == null)
                {
                    staleItems.Add(pair);
                    continue;
                }

                if (boundItems.TryGetValue(pair.Key, out GameObject current) &&
                    current == pair.Value)
                    ApplyStyle(pair.Key, current);
            }

            foreach (KeyValuePair<HierarchyViewItem, GameObject> staleItem in staleItems)
            {
                if (staleItem.Key != null &&
                    boundItems.TryGetValue(staleItem.Key, out GameObject current) &&
                    current == staleItem.Value)
                {
                    boundItems.Remove(staleItem.Key);
                    originalIcons.Remove(staleItem.Key);
                }
            }
            EditorApplication.RepaintHierarchyWindow();
        }

        private static void OnBindView(HierarchyWindow window, HierarchyView view)
        {
            if (view == null)
                return;

            StyleSheet sheet = AssetDatabase.LoadAssetAtPath<StyleSheet>(StylePath);
            if (sheet != null)
                view.styleSheets.Add(sheet);
        }

        private static void OnBindViewItem(HierarchyWindow window, HierarchyView view,
            HierarchyViewItem item)
        {
            if (item == null)
                return;

            if (item.Icon != null)
                originalIcons[item] = item.Icon.style.backgroundImage;

            GameObject gameObject = null;
            if (item.Handler is HierarchyGameObjectHandler handler)
                gameObject = handler.GetGameObject(item.Node);

            if (gameObject != null)
                boundItems[item] = gameObject;
            else
                boundItems.Remove(item);

            ApplyStyle(item, gameObject);
        }

        private static void OnUnbindViewItem(HierarchyWindow window, HierarchyView view,
            HierarchyViewItem item)
        {
            if (item == null)
                return;

            RestoreIcon(item);
            originalIcons.Remove(item);
            boundItems.Remove(item);
        }

        private static void ApplyStyle(HierarchyViewItem item, GameObject gameObject)
        {
            // Unity can unbind or recycle a row while hierarchy/undo callbacks are pending.
            if (item == null || item.Icon == null || item.RowContainer == null ||
                item.Name == null || item.RightCustomContainer == null)
                return;

            HierarchyFolderDatabase database = HierarchyFolderDatabase.instance;
            bool isFolder = database.TryGet(gameObject,
                out HierarchyFolderDatabase.Entry own);

            if (isFolder)
            {
                bool expanded = item.View != null && item.View.IsExpanded(item.Node);
                Texture source = EditorGUIUtility.IconContent(
                    expanded ? "FolderOpened Icon" : "Folder Icon")?.image;
                Texture2D icon = own.HasColor
                    ? FolderIconFactory.Get(own.Appearance, source) ?? source as Texture2D
                    : source as Texture2D;
                if (icon != null)
                    item.Icon.style.backgroundImage = new StyleBackground(icon);
                else
                    RestoreIcon(item);
            }
            else
            {
                RestoreIcon(item);
            }

            VisualElement row = item.RowContainer;
            row.EnableInClassList(HeaderClass, false);
            row.EnableInClassList(ChildClass, false);
            row.style.backgroundImage = StyleKeyword.Null;
            row.style.backgroundColor = StyleKeyword.Null;
            row.style.unityBackgroundImageTintColor = StyleKeyword.Null;
            item.Name.style.unityFontStyleAndWeight = StyleKeyword.Null;
            item.Name.style.color = StyleKeyword.Null;

            if (gameObject != null &&
                TryFindColor(gameObject.transform, isFolder, own,
                    out FolderAppearance appearance, out bool header))
            {
                if (header)
                {
                    row.AddToClassList(HeaderClass);
                    row.style.backgroundImage =
                        new StyleBackground(FolderSwatchTextureFactory.Get(appearance));
                    row.style.unityBackgroundImageTintColor =
                        new Color(1f, 1f, 1f, 0.42f);
                    item.Name.style.unityFontStyleAndWeight = FontStyle.Bold;
                    if (EditorGUIUtility.isProSkin)
                        item.Name.style.color = Color.white;
                }
                else
                {
                    row.AddToClassList(ChildClass);
                    Color childColor = appearance.Primary;
                    childColor.a = 0.12f;
                    row.style.backgroundColor = childColor;
                }
            }

            Label countLabel = item.RightCustomContainer.Q<Label>(className: CountClass);
            Button button = item.RightCustomContainer.Q<Button>(className: ButtonClass);
            if (isFolder)
            {
                if (countLabel == null)
                {
                    countLabel = new Label();
                    countLabel.AddToClassList(CountClass);
                    countLabel.pickingMode = PickingMode.Ignore;
                    item.RightCustomContainer.Insert(0, countLabel);
                }

                int count = CountObjects(gameObject.transform, database);
                countLabel.text = count.ToString();
                countLabel.tooltip = $"{count} objects in this folder and its subfolders; folder containers excluded";
                countLabel.style.display = DisplayStyle.Flex;

                if (button == null)
                {
                    button = new Button();
                    button.AddToClassList(ButtonClass);
                    item.RightCustomContainer.Add(button);
                    Button capturedButton = button;
                    button.clicked += () =>
                    {
                        if (boundItems.TryGetValue(item, out GameObject target) && target != null)
                            HierarchyFolderPalettePopup.Show(capturedButton.worldBound, target);
                    };
                }

                button.tooltip = "Choose folder color";
                button.style.backgroundColor = own.HasColor ? own.Primary : Color.gray;
                button.style.display = DisplayStyle.Flex;
            }
            else
            {
                if (countLabel != null)
                    countLabel.style.display = DisplayStyle.None;
                if (button != null)
                    button.style.display = DisplayStyle.None;
            }
        }

        private static int CountObjects(Transform root, HierarchyFolderDatabase database)
        {
            if (objectCounts.TryGetValue(root, out int cached))
                return cached;

            int count = database.TryGet(root.gameObject, out _) ? 0 : 1;
            for (int i = 0; i < root.childCount; i++)
                count += CountObjects(root.GetChild(i), database);

            objectCounts[root] = count;
            return count;
        }

        private static void RestoreIcon(HierarchyViewItem item)
        {
            if (item != null && item.Icon != null &&
                originalIcons.TryGetValue(item, out StyleBackground icon))
                item.Icon.style.backgroundImage = icon;
        }

        private static void DrawRow(EntityId entityId, Rect selectionRect)
        {
            Event current = Event.current;
            if (current.type != EventType.Repaint && current.type != EventType.MouseUp)
                return;

            GameObject gameObject = EditorUtility.EntityIdToObject(entityId) as GameObject;
            if (gameObject == null)
                return;

            HierarchyFolderDatabase database = HierarchyFolderDatabase.instance;
            bool isFolder = database.TryGet(gameObject, out HierarchyFolderDatabase.Entry own);
            Rect fullRow = new(0f, selectionRect.y, EditorGUIUtility.currentViewWidth,
                selectionRect.height);

            if (current.type == EventType.Repaint &&
                TryFindColor(gameObject.transform, isFolder, own,
                    out FolderAppearance appearance, out bool header))
            {
                DrawBackground(fullRow, appearance, header);
            }

            if (!isFolder || !fullRow.Contains(current.mousePosition))
                return;

            Rect paletteRect = new(fullRow.xMax - 26f, fullRow.y + 1f, 21f,
                fullRow.height - 2f);
            if (current.type == EventType.Repaint)
            {
                GUI.Box(paletteRect, new GUIContent(string.Empty, "Choose folder color"),
                    EditorStyles.miniButton);
                Color sample = own.HasColor ? own.Primary : Color.gray;
                EditorGUI.DrawRect(new Rect(paletteRect.x + 4f, paletteRect.y + 4f,
                    paletteRect.width - 8f, paletteRect.height - 8f), sample);
            }
            else if (current.button == 0 && paletteRect.Contains(current.mousePosition))
            {
                HierarchyFolderPalettePopup.Show(paletteRect, gameObject);
                current.Use();
            }
        }

        private static bool TryFindColor(Transform transform, bool isFolder,
            HierarchyFolderDatabase.Entry own, out FolderAppearance appearance,
            out bool header)
        {
            if (transform == null)
            {
                appearance = default;
                header = false;
                return false;
            }

            if (isFolder && own.HasColor)
            {
                appearance = own.Appearance;
                header = true;
                return true;
            }

            for (Transform parent = transform.parent; parent != null; parent = parent.parent)
            {
                if (HierarchyFolderDatabase.instance.TryGet(parent.gameObject,
                        out HierarchyFolderDatabase.Entry entry) &&
                    entry.HasColor && entry.TintChildren)
                {
                    appearance = entry.Appearance;
                    header = false;
                    return true;
                }
            }

            appearance = default;
            header = false;
            return false;
        }

        private static void DrawBackground(Rect row, FolderAppearance appearance,
            bool header)
        {
            float alpha = header ? 0.38f : 0.12f;
            if (!header || appearance.Fill == FolderFill.Solid)
            {
                Color color = !header && appearance.Fill != FolderFill.Solid
                    ? Color.Lerp(appearance.Primary, appearance.Secondary, 0.35f)
                    : appearance.Primary;
                color.a = alpha;
                EditorGUI.DrawRect(row, color);
            }
            else if (appearance.Fill == FolderFill.VerticalGradient)
            {
                const int bands = 8;
                for (int i = 0; i < bands; i++)
                {
                    float y0 = row.y + row.height * i / bands;
                    float y1 = row.y + row.height * (i + 1) / bands;
                    Color color = Color.Lerp(appearance.Primary, appearance.Secondary,
                        (i + 0.5f) / bands);
                    color.a = alpha;
                    EditorGUI.DrawRect(new Rect(row.x, y0, row.width, y1 - y0), color);
                }
            }
            else
            {
                const int bands = 32;
                for (int i = 0; i < bands; i++)
                {
                    float x0 = row.x + row.width * i / bands;
                    float x1 = row.x + row.width * (i + 1) / bands;
                    Color color = Color.Lerp(appearance.Primary, appearance.Secondary,
                        (i + 0.5f) / bands);
                    color.a = alpha;
                    EditorGUI.DrawRect(new Rect(x0, row.y, x1 - x0, row.height), color);
                }
            }

            if (header)
            {
                Color accent = appearance.Primary;
                accent.a = 0.95f;
                EditorGUI.DrawRect(new Rect(row.x, row.y, 3f, row.height), accent);
            }
        }
    }
}
