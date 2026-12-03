using UnityEditor;
using UnityEditor.EditorTools;
using UnityEngine;

namespace Whitemount.WMRuler.Editor
{
    [EditorTool("wmRuler · Measure")]
    internal sealed class SceneRulerTool : EditorTool
    {
        private const int ControlHash = 0x574D5255;

        private static Vector3? start;
        private static Vector3? end;
        private static Vector3 preview;

        private GUIContent icon;

        public override GUIContent toolbarIcon => icon ??=
            new GUIContent(RulerDrawing.ToolIcon,
                "wmRuler: click two points to measure distance");

        internal static void Clear()
        {
            start = null;
            end = null;
            SceneView.RepaintAll();
        }

        [MenuItem("Tools/Whitemount/wmRuler/Measure Distance")]
        private static void Activate() => ToolManager.SetActiveTool<SceneRulerTool>();

        public override void OnToolGUI(EditorWindow window)
        {
            if (window is not SceneView sceneView)
                return;

            Event current = Event.current;
            int controlId = GUIUtility.GetControlID(ControlHash, FocusType.Passive);
            if (current.type == EventType.Layout)
                HandleUtility.AddDefaultControl(controlId);

            if (current.type == EventType.KeyDown && current.keyCode == KeyCode.Escape)
            {
                Clear();
                ToolManager.RestorePreviousTool();
                current.Use();
                return;
            }

            if (!current.alt && current.button == 0 &&
                current.type == EventType.MouseDown)
            {
                Vector3 point = PickPoint(sceneView, current.mousePosition);
                if (!start.HasValue || end.HasValue)
                {
                    start = point;
                    end = null;
                }
                else
                {
                    end = point;
                }

                preview = point;
                current.Use();
                sceneView.Repaint();
            }
            else if (start.HasValue && !end.HasValue &&
                     (current.type == EventType.MouseMove ||
                      current.type == EventType.MouseDrag))
            {
                preview = PickPoint(sceneView, current.mousePosition);
                sceneView.Repaint();
            }

            if (start.HasValue)
            {
                Vector3 finish = end ?? preview;
                RulerDrawing.Draw(sceneView, start.Value, finish,
                    RulerDrawing.RulerColor,
                    RulerDrawing.DistanceText(Vector3.Distance(start.Value, finish)));
                DrawPoint(start.Value);
                if (end.HasValue)
                    DrawPoint(end.Value);
            }
        }

        private static Vector3 PickPoint(SceneView sceneView, Vector2 guiPoint)
        {
            if (HandleUtility.PlaceObject(guiPoint, out Vector3 hit, out _))
                return hit;

            Ray ray = HandleUtility.GUIPointToWorldRay(guiPoint);
            float height = start?.y ?? 0f;
            var horizontal = new Plane(Vector3.up, new Vector3(0f, height, 0f));
            if (horizontal.Raycast(ray, out float distance) && distance < 100000f)
                return ray.GetPoint(distance);

            Vector3 center = start ?? sceneView.pivot;
            var facing = new Plane(sceneView.camera.transform.forward, center);
            return facing.Raycast(ray, out distance) ? ray.GetPoint(distance) : center;
        }

        private static void DrawPoint(Vector3 point)
        {
            if (Event.current.type != EventType.Repaint)
                return;

            Color previous = Handles.color;
            Handles.color = RulerDrawing.RulerColor;
            Handles.SphereHandleCap(0, point, Quaternion.identity,
                HandleUtility.GetHandleSize(point) * 0.075f, EventType.Repaint);
            Handles.color = previous;
        }
    }
}
