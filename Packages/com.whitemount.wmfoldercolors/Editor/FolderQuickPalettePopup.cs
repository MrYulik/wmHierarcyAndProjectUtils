using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace Whitemount.WMFolderColors.Editor
{
    internal sealed class FolderQuickPalettePopup : PopupWindowContent
    {
        private const string StylePath =
            "Packages/com.whitemount.wmfoldercolors/Editor/FolderColorWindow.uss";

        private readonly List<string> guids;
        private readonly FolderAppearance? currentAppearance;

        private FolderQuickPalettePopup(List<string> guids)
        {
            this.guids = guids;
            if (guids.Count == 1 &&
                FolderColorDatabase.instance.TryGet(guids[0], out FolderAppearance appearance))
            {
                currentAppearance = appearance;
            }
        }

        internal static void Show(Rect anchor, string clickedGuid)
        {
            List<string> selected = FolderSelection.GetSelectedFolderGuids();
            if (!selected.Contains(clickedGuid))
                selected = new List<string> { clickedGuid };

            UnityEditor.PopupWindow.Show(anchor, new FolderQuickPalettePopup(selected));
        }

        public override VisualElement CreateGUI()
        {
            var root = new VisualElement();
            root.AddToClassList("wm-popup");
            root.AddToClassList(EditorGUIUtility.isProSkin ? "wm-dark" : "wm-light");
            StyleSheet sheet = AssetDatabase.LoadAssetAtPath<StyleSheet>(StylePath);
            if (sheet != null)
                root.styleSheets.Add(sheet);

            var title = new Label(guids.Count == 1 ? "Color folder" : $"Color {guids.Count} folders");
            title.AddToClassList("wm-popup-title");
            root.Add(title);

            root.Add(MakeSectionTitle("SOLID COLORS"));
            var solidRow = MakeRow(root);
            foreach (FolderColorPalette.Swatch swatch in FolderColorPalette.Swatches)
            {
                FolderAppearance appearance = FolderAppearance.Solid(swatch.Color);
                solidRow.Add(MakeSwatch(appearance, swatch.Name));
            }

            root.Add(MakeSectionTitle("GRADIENTS"));
            var gradientRow = MakeRow(root);
            foreach (FolderColorPalette.GradientSwatch swatch in FolderColorPalette.Gradients)
                gradientRow.Add(MakeSwatch(swatch.Appearance, swatch.Name));

            var footer = new VisualElement();
            footer.AddToClassList("wm-popup-footer");
            root.Add(footer);

            var reset = new Button(() => Apply(null)) { text = "Reset" };
            reset.AddToClassList("wm-popup-reset");
            footer.Add(reset);

            var custom = new Button(() =>
            {
                if (guids.Count == 1)
                {
                    string path = AssetDatabase.GUIDToAssetPath(guids[0]);
                    Selection.activeObject = AssetDatabase.LoadAssetAtPath<DefaultAsset>(path);
                }
                editorWindow.Close();
                FolderColorWindow.Open();
            }) { text = "Custom gradient..." };
            custom.AddToClassList("wm-popup-custom");
            footer.Add(custom);

            return root;
        }

        private Button MakeSwatch(FolderAppearance appearance, string tooltip)
        {
            var button = new Button(() => Apply(appearance)) { tooltip = tooltip };
            button.AddToClassList("wm-popup-swatch");
            if (currentAppearance.HasValue && currentAppearance.Value.Equals(appearance))
                button.AddToClassList("wm-popup-swatch-selected");
            var image = new Image { image = FolderSwatchTextureFactory.Get(appearance) };
            image.AddToClassList("wm-popup-swatch-image");
            button.Add(image);
            return button;
        }

        private void Apply(FolderAppearance? appearance)
        {
            FolderColorDatabase.instance.SetMany(guids, appearance);
            editorWindow.Close();
        }

        private static Label MakeSectionTitle(string text)
        {
            var label = new Label(text);
            label.AddToClassList("wm-popup-section");
            return label;
        }

        private static VisualElement MakeRow(VisualElement parent)
        {
            var row = new VisualElement();
            row.AddToClassList("wm-popup-row");
            parent.Add(row);
            return row;
        }
    }
}
