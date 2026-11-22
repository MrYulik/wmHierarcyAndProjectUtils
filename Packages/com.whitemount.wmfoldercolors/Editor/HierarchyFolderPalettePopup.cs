using System.Collections.Generic;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace Whitemount.WMFolderColors.Editor
{
    internal sealed class HierarchyFolderPalettePopup : PopupWindowContent
    {
        private const string StylePath =
            "Packages/com.whitemount.wmfoldercolors/Editor/FolderColorWindow.uss";

        private static readonly List<string> FillOptions = new()
        {
            "Solid", "Soft gradient", "Diagonal gradient"
        };

        private readonly List<GameObject> folders;
        private readonly FolderAppearance? currentAppearance;
        private readonly bool currentTintChildren;

        private ColorField primaryField;
        private ColorField secondaryField;
        private DropdownField fillField;
        private Toggle tintChildrenField;

        private HierarchyFolderPalettePopup(List<GameObject> folders)
        {
            this.folders = folders;
            currentTintChildren = true;
            if (folders.Count == 1 &&
                HierarchyFolderDatabase.instance.TryGet(folders[0],
                    out HierarchyFolderDatabase.Entry entry))
            {
                if (entry.HasColor)
                    currentAppearance = entry.Appearance;
                currentTintChildren = entry.TintChildren;
            }
        }

        internal static void Show(Rect anchor, GameObject clicked)
        {
            UnityEditor.PopupWindow.Show(anchor,
                new HierarchyFolderPalettePopup(HierarchyFolderColors.GetSelection(clicked)));
        }

        public override Vector2 GetWindowSize() => new(325f, 455f);

        public override VisualElement CreateGUI()
        {
            var root = new VisualElement();
            root.AddToClassList("wm-popup");
            root.AddToClassList(EditorGUIUtility.isProSkin ? "wm-dark" : "wm-light");
            StyleSheet sheet = AssetDatabase.LoadAssetAtPath<StyleSheet>(StylePath);
            if (sheet != null)
                root.styleSheets.Add(sheet);

            var scroll = new ScrollView();
            scroll.style.flexGrow = 1f;
            root.Add(scroll);

            var title = new Label(folders.Count == 1 ? "Color hierarchy folder" :
                $"Color {folders.Count} hierarchy folders");
            title.AddToClassList("wm-popup-title");
            scroll.Add(title);

            scroll.Add(MakeTitle("SOLID COLORS"));
            VisualElement solidRow = MakeRow(scroll);
            foreach (FolderColorPalette.Swatch swatch in FolderColorPalette.Swatches)
                solidRow.Add(MakeSwatch(FolderAppearance.Solid(swatch.Color), swatch.Name));

            scroll.Add(MakeTitle("GRADIENTS"));
            VisualElement gradientRow = MakeRow(scroll);
            foreach (FolderColorPalette.GradientSwatch swatch in FolderColorPalette.Gradients)
                gradientRow.Add(MakeSwatch(swatch.Appearance, swatch.Name));

            scroll.Add(MakeTitle("CUSTOM COLOR"));
            FolderAppearance initial = currentAppearance ??
                FolderAppearance.Solid(FolderColorPalette.Swatches[7].Color);
            fillField = new DropdownField("Finish", FillOptions, (int)initial.Fill);
            fillField.AddToClassList("wm-color-field");
            scroll.Add(fillField);
            primaryField = new ColorField("Top color")
            {
                value = initial.Primary,
                showAlpha = false
            };
            primaryField.AddToClassList("wm-color-field");
            scroll.Add(primaryField);
            secondaryField = new ColorField("Bottom color")
            {
                value = initial.Secondary,
                showAlpha = false
            };
            secondaryField.AddToClassList("wm-color-field");
            secondaryField.SetEnabled(initial.Fill != FolderFill.Solid);
            scroll.Add(secondaryField);
            fillField.RegisterValueChangedCallback(_ =>
                secondaryField.SetEnabled(fillField.index != (int)FolderFill.Solid));

            tintChildrenField = new Toggle("Color child rows")
            {
                value = currentTintChildren
            };
            tintChildrenField.style.marginBottom = 7f;
            scroll.Add(tintChildrenField);

            var applyCustom = new Button(ApplyCustom) { text = "Apply custom color" };
            applyCustom.AddToClassList("wm-popup-custom");
            scroll.Add(applyCustom);

            var reset = new Button(() => Apply(null)) { text = "Reset color" };
            reset.AddToClassList("wm-popup-reset");
            reset.style.marginTop = 7f;
            scroll.Add(reset);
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

        private void ApplyCustom()
        {
            var appearance = new FolderAppearance(primaryField.value, secondaryField.value,
                (FolderFill)fillField.index);
            Apply(appearance);
        }

        private void Apply(FolderAppearance? appearance)
        {
            HierarchyFolderColors.Apply(folders, appearance, tintChildrenField.value);
            editorWindow.Close();
        }

        private static Label MakeTitle(string text)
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
