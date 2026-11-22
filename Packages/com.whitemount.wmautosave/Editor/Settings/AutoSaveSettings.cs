using UnityEditor;
using UnityEngine;

namespace Whitemount.WMAutoSave.Editor.Settings
{
    [FilePath("ProjectSettings/AutoSaveSettings.asset", FilePathAttribute.Location.ProjectFolder)]
    internal sealed class AutoSaveSettings : ScriptableSingleton<AutoSaveSettings>
    {
        [SerializeField] private bool _isEnabled = true;
        [SerializeField] private int _intervalSeconds = 60;
        [SerializeField] private int _maxSnapshotsPerScene = 10;
        [SerializeField] private bool _saveOriginalScenes = true;
        [SerializeField] private bool _saveAssets = true;
        [SerializeField] private bool _openRecoveryAfterCrash = true;
        [SerializeField] private bool _useNativeWatchdog = true;

        internal bool IsEnabled => _isEnabled;
        internal int IntervalSeconds => Mathf.Clamp(_intervalSeconds, 10, 3600);
        internal int MaxSnapshotsPerScene => Mathf.Clamp(_maxSnapshotsPerScene, 1, 100);
        internal bool SaveOriginalScenes => _saveOriginalScenes;
        internal bool SaveAssets => _saveAssets;
        internal bool OpenRecoveryAfterCrash => _openRecoveryAfterCrash;
        internal bool UseNativeWatchdog => _useNativeWatchdog;

        internal void Configure(
            bool isEnabled,
            int intervalSeconds,
            int maxSnapshotsPerScene,
            bool saveOriginalScenes,
            bool saveAssets,
            bool openRecoveryAfterCrash,
            bool useNativeWatchdog)
        {
            _isEnabled = isEnabled;
            _intervalSeconds = Mathf.Clamp(intervalSeconds, 10, 3600);
            _maxSnapshotsPerScene = Mathf.Clamp(maxSnapshotsPerScene, 1, 100);
            _saveOriginalScenes = saveOriginalScenes;
            _saveAssets = saveAssets;
            _openRecoveryAfterCrash = openRecoveryAfterCrash;
            _useNativeWatchdog = useNativeWatchdog;
            Save(true);
        }
    }
}
