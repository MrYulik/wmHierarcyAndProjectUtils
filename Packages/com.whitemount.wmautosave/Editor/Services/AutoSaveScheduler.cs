using System;
using System.Globalization;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Whitemount.WMAutoSave.Editor.Settings;
using Whitemount.WMAutoSave.Editor.Storage;

namespace Whitemount.WMAutoSave.Editor.Services
{
    internal sealed class AutoSaveScheduler
    {
        private const string NextSaveSessionKey = "wmAutoSave.NextSaveTime";
        private readonly ISceneSnapshotStorage _storage;
        private readonly AutoSaveSettings _settings;
        private double _nextSaveTime;
        private bool _isSaving;

        internal AutoSaveScheduler(ISceneSnapshotStorage storage, AutoSaveSettings settings)
        {
            _storage = storage;
            _settings = settings;
            double now = EditorApplication.timeSinceStartup;
            string previous = SessionState.GetString(NextSaveSessionKey, string.Empty);
            if (double.TryParse(previous, NumberStyles.Float, CultureInfo.InvariantCulture,
                    out double previousDeadline) && previousDeadline >= 0 &&
                previousDeadline <= now + 3600)
                _nextSaveTime = previousDeadline;
            else
                _nextSaveTime = now + settings.IntervalSeconds;
        }

        internal void Tick()
        {
            double now = EditorApplication.timeSinceStartup;
            if (!_settings.IsEnabled || now < _nextSaveTime) return;
            SaveNow();
        }

        internal void SaveNow()
        {
            if (_isSaving || EditorApplication.isCompiling || EditorApplication.isUpdating ||
                EditorApplication.isPlayingOrWillChangePlaymode) return;

            _isSaving = true;
            try
            {
                for (int i = 0; i < SceneManager.sceneCount; i++)
                    SaveSceneIfDirty(SceneManager.GetSceneAt(i));

                if (_settings.SaveAssets)
                    AssetDatabase.SaveAssets();
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
            }
            finally
            {
                _isSaving = false;
                _nextSaveTime = EditorApplication.timeSinceStartup + _settings.IntervalSeconds;
                SessionState.SetString(NextSaveSessionKey,
                    _nextSaveTime.ToString("R", CultureInfo.InvariantCulture));
            }
        }

        private void SaveSceneIfDirty(Scene scene)
        {
            if (!scene.IsValid() || !scene.isLoaded || !scene.isDirty ||
                scene.path.StartsWith(SceneSnapshotStore.SnapshotRoot + "/", StringComparison.OrdinalIgnoreCase) ||
                scene.path.StartsWith("Assets/Recovery/", StringComparison.OrdinalIgnoreCase)) return;

            if (!_storage.TryCreateSnapshot(scene, _settings.MaxSnapshotsPerScene,
                    out string snapshotPath, out string error))
            {
                Debug.LogError("[wmAutoSave] Could not copy '" + scene.name + "': " + error);
                return;
            }

            Debug.Log("[wmAutoSave] Checkpoint saved: " + snapshotPath);

            // A scene without a path can still have a recovery copy. Saving its
            // original would open a blocking Save As dialog, so leave that to the user.
            if (!_settings.SaveOriginalScenes || string.IsNullOrEmpty(scene.path)) return;

            try
            {
                if (!EditorSceneManager.SaveScene(scene))
                    Debug.LogError("[wmAutoSave] Could not save original scene: " + scene.path);
            }
            catch (Exception exception)
            {
                Debug.LogError("[wmAutoSave] Could not save original scene: " + scene.path);
                Debug.LogException(exception);
            }
        }
    }
}
