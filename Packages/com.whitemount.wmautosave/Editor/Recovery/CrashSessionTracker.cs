using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using Process = System.Diagnostics.Process;

namespace Whitemount.WMAutoSave.Editor.Recovery
{
    internal static class CrashSessionTracker
    {
        [Serializable]
        private sealed class SessionMarker
        {
            public string sessionId;
            public int processId;
            public long processStartTicks;
            public bool recoveryPending;
        }

        private static string _markerPath;
        private static string _crashRecordPath;
        private static SessionMarker _current;

        internal static bool IsRecoveryPending => _current != null && _current.recoveryPending;
        internal static string SessionId => _current == null ? string.Empty : _current.sessionId;
        internal static string MarkerPath => _markerPath;
        internal static string CrashRecordPath => _crashRecordPath;

        internal static void Initialize()
        {
            string projectRoot = Directory.GetParent(Application.dataPath).FullName;
            string folder = Path.Combine(projectRoot, "Library", "wmAutoSave");
            _markerPath = Path.Combine(folder, "session.json");
            _crashRecordPath = Path.Combine(folder, "last-crash.txt");

            try
            {
                Directory.CreateDirectory(folder);
                int processId;
                long startTicks;
                using (Process process = Process.GetCurrentProcess())
                {
                    processId = process.Id;
                    try { startTicks = process.StartTime.ToUniversalTime().Ticks; }
                    catch { startTicks = 0; }
                }

                SessionMarker previous = ReadMarker();
                bool sameProcess = previous != null &&
                    previous.processId == processId &&
                    (previous.processStartTicks == 0 || startTicks == 0 ||
                     previous.processStartTicks == startTicks);

                _current = new SessionMarker
                {
                    sessionId = sameProcess && !string.IsNullOrEmpty(previous.sessionId)
                        ? previous.sessionId : Guid.NewGuid().ToString("N"),
                    processId = processId,
                    processStartTicks = startTicks,
                    recoveryPending = sameProcess
                        ? previous.recoveryPending || File.Exists(_crashRecordPath)
                        : previous != null || File.Exists(_crashRecordPath)
                };

                WriteMarker();
                EditorApplication.quitting -= OnEditorQuitting;
                EditorApplication.quitting += OnEditorQuitting;
            }
            catch (Exception exception)
            {
                Debug.LogError("[wmAutoSave] Session tracking failed: " + exception);
            }
        }

        internal static void MarkRecoveryHandled()
        {
            if (_current == null) return;
            _current.recoveryPending = false;
            try
            {
                if (File.Exists(_crashRecordPath)) File.Delete(_crashRecordPath);
                WriteMarker();
            }
            catch (Exception exception)
            {
                Debug.LogWarning("[wmAutoSave] Could not clear recovery state: " + exception);
            }
        }

        private static SessionMarker ReadMarker()
        {
            if (!File.Exists(_markerPath)) return null;
            try
            {
                SessionMarker marker = JsonUtility.FromJson<SessionMarker>(File.ReadAllText(_markerPath));
                if (marker != null && !string.IsNullOrEmpty(marker.sessionId)) return marker;
            }
            catch (Exception exception)
            {
                Debug.LogWarning("[wmAutoSave] Previous session marker is damaged: " + exception.Message);
            }
            // A damaged marker still indicates an unclean previous session.
            return new SessionMarker();
        }

        private static void WriteMarker()
        {
            string temporaryPath = _markerPath + ".tmp";
            File.WriteAllText(temporaryPath, JsonUtility.ToJson(_current, true));
            if (File.Exists(_markerPath))
            {
                try { File.Replace(temporaryPath, _markerPath, null); }
                catch
                {
                    File.Copy(temporaryPath, _markerPath, true);
                    File.Delete(temporaryPath);
                }
            }
            else
            {
                File.Move(temporaryPath, _markerPath);
            }
        }

        private static void OnEditorQuitting()
        {
            try
            {
                if (File.Exists(_markerPath)) File.Delete(_markerPath);
            }
            catch (Exception exception)
            {
                Debug.LogWarning("[wmAutoSave] Could not clear session marker: " + exception.Message);
            }
        }
    }
}
