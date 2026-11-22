using UnityEditor;
using UnityEngine;

namespace Whitemount.WMRuler.Editor
{
    [FilePath("ProjectSettings/WMRuler.asset", FilePathAttribute.Location.ProjectFolder)]
    internal sealed class RulerSettings : ScriptableSingleton<RulerSettings>
    {
        [SerializeField] private float metersPerUnit = 1f;
        [SerializeField] private bool showMoveDistance = true;

        internal float MetersPerUnit => Mathf.Max(0.0001f, metersPerUnit);
        internal bool ShowMoveDistance => showMoveDistance;

        internal void SetMetersPerUnit(float value)
        {
            value = Mathf.Clamp(value, 0.0001f, 100000f);
            if (Mathf.Approximately(metersPerUnit, value))
                return;

            metersPerUnit = value;
            Save(true);
            SceneView.RepaintAll();
        }

        internal void SetShowMoveDistance(bool value)
        {
            if (showMoveDistance == value)
                return;

            showMoveDistance = value;
            Save(true);
            SceneView.RepaintAll();
        }
    }
}
