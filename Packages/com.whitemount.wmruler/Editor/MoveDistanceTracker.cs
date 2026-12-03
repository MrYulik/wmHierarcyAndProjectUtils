using UnityEditor;
using UnityEngine;

namespace Whitemount.WMRuler.Editor
{
    [InitializeOnLoad]
    internal static class MoveDistanceTracker
    {
        private const double HoldSeconds = 1.4;
        private const float MinimumDistanceSqr = 0.000001f;

        private static Transform[] transforms;
        private static Vector3 startCenter;
        private static Vector3 lastCenter;
        private static double holdUntil;
        private static bool moved;

        static MoveDistanceTracker()
        {
            SceneView.duringSceneGui += OnSceneGUI;
            Selection.selectionChanged += Cancel;
            EditorApplication.update += Update;
        }

        private static void OnSceneGUI(SceneView view)
        {
            if (!RulerSettings.instance.ShowMoveDistance)
                return;

            Event current = Event.current;
            if (current.type == EventType.MouseDown && current.button == 0 &&
                !current.alt && IsMoveTool())
                Begin();

            if (transforms != null)
            {
                if (!TryGetCenter(transforms, out Vector3 center))
                {
                    Cancel();
                }
                else if ((center - startCenter).sqrMagnitude > MinimumDistanceSqr)
                {
                    lastCenter = center;
                    moved = true;
                }
            }

            if (current.type == EventType.MouseUp && current.button == 0 &&
                transforms != null)
            {
                holdUntil = moved ? EditorApplication.timeSinceStartup + HoldSeconds : 0;
                transforms = null;
            }

            if (moved && (transforms != null ||
                          EditorApplication.timeSinceStartup < holdUntil))
            {
                RulerDrawing.Draw(view, startCenter, lastCenter,
                    RulerDrawing.MoveColor,
                    RulerDrawing.DistanceText(Vector3.Distance(startCenter, lastCenter)));
            }
        }

        private static void Begin()
        {
            transforms = Selection.transforms;
            moved = false;
            holdUntil = 0;
            if (transforms.Length == 0 || !TryGetCenter(transforms, out startCenter))
            {
                transforms = null;
                return;
            }

            lastCenter = startCenter;
        }

        private static bool TryGetCenter(Transform[] selection, out Vector3 center)
        {
            center = Vector3.zero;
            if (selection == null || selection.Length == 0)
                return false;

            foreach (Transform transform in selection)
            {
                if (transform == null)
                    return false;
                center += transform.position;
            }

            center /= selection.Length;
            return true;
        }

        private static bool IsMoveTool() =>
            Tools.current == Tool.Move || Tools.current == Tool.Rect ||
            Tools.current == Tool.Transform;

        private static void Cancel()
        {
            transforms = null;
            moved = false;
            holdUntil = 0;
        }

        private static void Update()
        {
            if (transforms != null || EditorApplication.timeSinceStartup < holdUntil)
                SceneView.RepaintAll();
        }
    }
}
