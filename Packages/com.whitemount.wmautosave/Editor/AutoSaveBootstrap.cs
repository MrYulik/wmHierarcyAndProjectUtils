using UnityEditor;
using UnityEngine;
using Whitemount.WMAutoSave.Editor.Recovery;
using Whitemount.WMAutoSave.Editor.Services;
using Whitemount.WMAutoSave.Editor.Settings;
using Whitemount.WMAutoSave.Editor.Storage;

namespace Whitemount.WMAutoSave.Editor
{
    [InitializeOnLoad]
    internal static class AutoSaveBootstrap
    {
        private static readonly AutoSaveScheduler Scheduler =
            new AutoSaveScheduler(new SceneSnapshotStore(), AutoSaveSettings.instance);

        static AutoSaveBootstrap()
        {
            // CI and batch imports have no interactive recovery session.
            if (Application.isBatchMode) return;

            CrashSessionTracker.Initialize();
            NativeWatchdogLauncher.TryStart(AutoSaveSettings.instance.UseNativeWatchdog);

            EditorApplication.update -= OnEditorUpdate;
            EditorApplication.update += OnEditorUpdate;

            if (CrashSessionTracker.IsRecoveryPending &&
                AutoSaveSettings.instance.OpenRecoveryAfterCrash)
            {
                EditorApplication.delayCall -= SceneRecoveryWindow.Open;
                EditorApplication.delayCall += SceneRecoveryWindow.Open;
            }
        }

        [MenuItem("Tools/wmAutoSave/Save Now")]
        internal static void SaveNow()
        {
            Scheduler.SaveNow();
        }

        private static void OnEditorUpdate()
        {
            Scheduler.Tick();
        }
    }
}
