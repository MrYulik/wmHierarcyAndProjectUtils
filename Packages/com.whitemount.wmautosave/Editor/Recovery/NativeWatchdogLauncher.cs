using System;
using System.IO;
using UnityEditor.PackageManager;
using UnityEngine;
using Process = System.Diagnostics.Process;
using ProcessStartInfo = System.Diagnostics.ProcessStartInfo;

namespace Whitemount.WMAutoSave.Editor.Recovery
{
    internal static class NativeWatchdogLauncher
    {
        internal static void TryStart(bool enabled)
        {
#if UNITY_EDITOR_WIN
            if (!enabled || string.IsNullOrEmpty(CrashSessionTracker.SessionId)) return;

            try
            {
                PackageInfo package = PackageInfo.FindForAssetPath(
                    "Packages/com.whitemount.wmautosave/package.json");
                if (package == null) throw new FileNotFoundException("wmAutoSave package was not found.");

                string executable = Path.Combine(package.resolvedPath, "Editor", "Native", "Windows",
                    "wmAutoSave.Watchdog.exe");
                if (!File.Exists(executable))
                {
                    Debug.LogWarning("[wmAutoSave] Native watchdog is unavailable: " + executable);
                    return;
                }

                int processId;
                using (Process current = Process.GetCurrentProcess()) processId = current.Id;

                ProcessStartInfo startInfo = new ProcessStartInfo
                {
                    FileName = executable,
                    Arguments = processId + " " + CrashSessionTracker.SessionId + " " +
                        Quote(CrashSessionTracker.MarkerPath) + " " +
                        Quote(CrashSessionTracker.CrashRecordPath),
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    WindowStyle = System.Diagnostics.ProcessWindowStyle.Hidden
                };

                using (Process watchdog = Process.Start(startInfo)) { }
            }
            catch (Exception exception)
            {
                Debug.LogWarning("[wmAutoSave] Native watchdog could not start: " + exception.Message);
            }
#endif
        }

        private static string Quote(string path)
        {
            return "\"" + path + "\"";
        }
    }
}
