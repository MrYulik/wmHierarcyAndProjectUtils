using UnityEditor;
using UnityEditor.EditorTools;
using UnityEditor.Overlays;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace Whitemount.WMRuler.Editor
{
    [Overlay(typeof(SceneView), "wmRuler", true)]
    internal sealed class RulerOverlay : Overlay
    {
        public override VisualElement CreatePanelContent()
        {
            RulerSettings settings = RulerSettings.instance;
            var root = new VisualElement();
            root.style.minWidth = 238;
            root.style.paddingTop = 10;
            root.style.paddingBottom = 10;
            root.style.paddingLeft = 11;
            root.style.paddingRight = 11;
            root.style.borderTopLeftRadius = 9;
            root.style.borderTopRightRadius = 9;
            root.style.borderBottomLeftRadius = 9;
            root.style.borderBottomRightRadius = 9;
            root.style.backgroundColor = EditorGUIUtility.isProSkin
                ? new Color(0.10f, 0.12f, 0.16f, 0.97f)
                : new Color(0.94f, 0.95f, 0.97f, 0.97f);

            var heading = new Label("↔  W M   R U L E R");
            heading.style.unityFontStyleAndWeight = FontStyle.Bold;
            heading.style.fontSize = 11;
            heading.style.letterSpacing = 1;
            heading.style.color = new Color(1f, 0.72f, 0.38f);
            heading.style.marginBottom = 8;
            root.Add(heading);

            var actions = new VisualElement();
            actions.style.flexDirection = FlexDirection.Row;
            actions.style.marginBottom = 7;
            root.Add(actions);

            var measure = new Button(() => ToolManager.SetActiveTool<SceneRulerTool>())
            {
                text = "Measure"
            };
            measure.tooltip = "Click two points in Scene View to measure distance";
            measure.style.flexGrow = 1;
            measure.style.height = 26;
            measure.style.unityFontStyleAndWeight = FontStyle.Bold;
            measure.style.backgroundColor = new Color(0.82f, 0.44f, 0.16f);
            measure.style.color = Color.white;
            actions.Add(measure);

            var clear = new Button(SceneRulerTool.Clear) { text = "Clear" };
            clear.tooltip = "Clear the current ruler measurement";
            clear.style.height = 26;
            clear.style.marginLeft = 5;
            actions.Add(clear);

            var showMove = new Toggle("Show move distance")
            {
                value = settings.ShowMoveDistance
            };
            showMove.style.marginBottom = 5;
            showMove.RegisterValueChangedCallback(change =>
                settings.SetShowMoveDistance(change.newValue));
            root.Add(showMove);

            var scale = new FloatField("Meters / unit")
            {
                value = settings.MetersPerUnit,
                isDelayed = true
            };
            scale.tooltip = "How many meters one Unity world unit represents";
            scale.RegisterValueChangedCallback(change =>
            {
                settings.SetMetersPerUnit(change.newValue);
                scale.SetValueWithoutNotify(settings.MetersPerUnit);
            });
            root.Add(scale);

            var hint = new Label("Click A → B  •  Esc to exit ruler");
            hint.style.fontSize = 10;
            hint.style.opacity = 0.65f;
            hint.style.marginTop = 7;
            root.Add(hint);
            return root;
        }
    }
}
