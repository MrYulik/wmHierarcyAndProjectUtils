using System.Collections.Generic;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace Whitemount.WMFolderColors.Editor
{
    internal sealed class FolderColorWindow : EditorWindow
    {
        private const string StylePath =
            "Packages/com.whitemount.wmfoldercolors/Editor/FolderColorWindow.uss";
        private static readonly List<string> FillOptions = new()
        {
            "Solid", "Soft gradient", "Diagonal gradient"
        };

        private readonly List<Button> swatchButtons = new();
        private readonly List<FolderAppearance> swatchAppearances = new();
        private List<string> selectedGuids = new();
        private FolderAppearance candidateAppearance =
            FolderAppearance.Solid(FolderColorPalette.Swatches[5].Color);

        private Label selectionTitle;
        private Label selectionDetails;
        private Image previewIcon;
        private ColorField primaryField;
        private ColorField secondaryField;
        private DropdownField fillField;
        private Button applyButton;
        private Button resetButton;

        internal static void Open()
        {
            var window = GetWindow<FolderColorWindow>();
            window.titleContent = new GUIContent("wmFolderColors");
            window.minSize = new Vector2(340f, 540f);
            window.Show();
        }

        private void OnEnable()
        {
            Selection.selectionChanged += RefreshSelection;
        }

        private void OnDisable()
        {
            Selection.selectionChanged -= RefreshSelection;
        }

        public void CreateGUI()
        {
            VisualElement root = rootVisualElement;
            root.Clear();
            swatchButtons.Clear();
            swatchAppearances.Clear();
            root.AddToClassList("wm-root");
            root.AddToClassList(EditorGUIUtility.isProSkin ? "wm-dark" : "wm-light");

            StyleSheet sheet = AssetDatabase.LoadAssetAtPath<StyleSheet>(StylePath);
            if (sheet != null)
                root.styleSheets.Add(sheet);

            var scroll = new ScrollView();
            scroll.AddToClassList("wm-scroll");
            root.Add(scroll);

            var header = new VisualElement();
            header.AddToClassList("wm-header");
            scroll.Add(header);
            header.Add(MakeLabel("WM  /  PROJECT TOOLS", "wm-eyebrow"));
            header.Add(MakeLabel("Folder colors", "wm-heading"));
            header.Add(MakeLabel("Give your project a visual map.", "wm-subtitle"));

            var selectionCard = MakeCard(scroll);
            selectionCard.Add(MakeLabel("SELECTED FOLDERS", "wm-section-title"));
            selectionTitle = MakeLabel(string.Empty, "wm-selection-title");
            selectionCard.Add(selectionTitle);
            selectionDetails = MakeLabel(string.Empty, "wm-selection-details");
            selectionCard.Add(selectionDetails);

            var colorCard = MakeCard(scroll);
            colorCard.Add(MakeLabel("PREVIEW & FINISH", "wm-section-title"));
            var previewRow = new VisualElement();
            previewRow.AddToClassList("wm-preview-row");
            colorCard.Add(previewRow);
            previewIcon = new Image();
            previewIcon.AddToClassList("wm-folder-preview");
            previewRow.Add(previewIcon);
            previewRow.Add(MakeLabel("Tune the color, choose a finish, then apply.", "wm-preview-help"));

            fillField = new DropdownField("Finish", FillOptions, 0);
            fillField.AddToClassList("wm-color-field");
            fillField.RegisterValueChangedCallback(_ => SetCandidate(new FolderAppearance(
                candidateAppearance.Primary, candidateAppearance.Secondary,
                (FolderFill)fillField.index), false));
            colorCard.Add(fillField);

            primaryField = new ColorField("Top color") { showAlpha = false };
            primaryField.AddToClassList("wm-color-field");
            primaryField.RegisterValueChangedCallback(evt => SetCandidate(new FolderAppearance(
                evt.newValue, candidateAppearance.Secondary, candidateAppearance.Fill), false));
            colorCard.Add(primaryField);

            secondaryField = new ColorField("Bottom color") { showAlpha = false };
            secondaryField.AddToClassList("wm-color-field");
            secondaryField.RegisterValueChangedCallback(evt => SetCandidate(new FolderAppearance(
                candidateAppearance.Primary, evt.newValue, candidateAppearance.Fill), false));
            colorCard.Add(secondaryField);

            var paletteCard = MakeCard(scroll);
            paletteCard.Add(MakeLabel("SOLID COLORS", "wm-section-title"));
            var swatchGrid = new VisualElement();
            swatchGrid.AddToClassList("wm-swatch-grid");
            paletteCard.Add(swatchGrid);

            for (int i = 0; i < FolderColorPalette.Swatches.Length; i++)
            {
                FolderColorPalette.Swatch swatch = FolderColorPalette.Swatches[i];
                FolderAppearance appearance = FolderAppearance.Solid(swatch.Color);
                swatchGrid.Add(MakeSwatch(appearance, swatch.Name));
            }

            paletteCard.Add(MakeLabel("GRADIENTS", "wm-section-title"));
            var gradientGrid = new VisualElement();
            gradientGrid.AddToClassList("wm-swatch-grid");
            paletteCard.Add(gradientGrid);
            foreach (FolderColorPalette.GradientSwatch swatch in FolderColorPalette.Gradients)
                gradientGrid.Add(MakeSwatch(swatch.Appearance, swatch.Name));

            paletteCard.Add(MakeLabel("Choose a swatch and click Apply color.", "wm-help"));

            var actions = new VisualElement();
            actions.AddToClassList("wm-actions");
            scroll.Add(actions);
            applyButton = new Button(ApplyColor) { text = "Apply color" };
            applyButton.AddToClassList("wm-apply");
            actions.Add(applyButton);
            resetButton = new Button(ResetColor) { text = "Reset" };
            resetButton.AddToClassList("wm-reset");
            actions.Add(resetButton);

            scroll.Add(MakeLabel("Colors are stored per project and follow folders when they move or are renamed.",
                "wm-footer"));

            SetCandidate(candidateAppearance, true);
            RefreshSelection();
        }

        private Button MakeSwatch(FolderAppearance appearance, string tooltip)
        {
            var button = new Button(() => SetCandidate(appearance, true)) { tooltip = tooltip };
            button.AddToClassList("wm-swatch");
            var image = new Image { image = FolderSwatchTextureFactory.Get(appearance) };
            image.AddToClassList("wm-swatch-image");
            button.Add(image);
            swatchButtons.Add(button);
            swatchAppearances.Add(appearance);
            return button;
        }

        private static VisualElement MakeCard(VisualElement parent)
        {
            var card = new VisualElement();
            card.AddToClassList("wm-card");
            parent.Add(card);
            return card;
        }

        private static Label MakeLabel(string text, string className)
        {
            var label = new Label(text);
            label.AddToClassList(className);
            return label;
        }

        private void RefreshSelection()
        {
            selectedGuids = FolderSelection.GetSelectedFolderGuids();
            if (selectionTitle == null)
                return;

            bool hasSelection = selectedGuids.Count > 0;
            applyButton.SetEnabled(hasSelection);
            resetButton.SetEnabled(hasSelection);

            if (!hasSelection)
            {
                selectionTitle.text = "Select a folder in Project";
                selectionDetails.text = "You can select several folders at once.";
                return;
            }

            selectionTitle.text = selectedGuids.Count == 1
                ? "1 folder selected"
                : $"{selectedGuids.Count} folders selected";

            var paths = new List<string>();
            for (int i = 0; i < selectedGuids.Count && i < 3; i++)
                paths.Add(AssetDatabase.GUIDToAssetPath(selectedGuids[i]));
            selectionDetails.text = string.Join("\n", paths);
            if (selectedGuids.Count > 3)
                selectionDetails.text += $"\n+{selectedGuids.Count - 3} more";

            if (selectedGuids.Count == 1 &&
                FolderColorDatabase.instance.TryGet(selectedGuids[0], out FolderAppearance current))
            {
                SetCandidate(current, true);
            }
        }

        private void SetCandidate(FolderAppearance appearance, bool updateFields)
        {
            candidateAppearance = appearance;
            if (previewIcon != null)
                previewIcon.image = FolderIconFactory.Get(appearance);
            if (secondaryField != null)
                secondaryField.SetEnabled(appearance.Fill != FolderFill.Solid);
            if (updateFields)
            {
                primaryField?.SetValueWithoutNotify(appearance.Primary);
                secondaryField?.SetValueWithoutNotify(appearance.Secondary);
                fillField?.SetValueWithoutNotify(FillOptions[(int)appearance.Fill]);
            }

            for (int i = 0; i < swatchButtons.Count; i++)
            {
                bool selected = swatchAppearances[i].Equals(appearance);
                swatchButtons[i].EnableInClassList("wm-swatch-selected", selected);
            }
        }

        private void ApplyColor()
        {
            FolderColorDatabase.instance.SetMany(selectedGuids, candidateAppearance);
        }

        private void ResetColor()
        {
            FolderColorDatabase.instance.SetMany(selectedGuids, null);
        }
    }
}
