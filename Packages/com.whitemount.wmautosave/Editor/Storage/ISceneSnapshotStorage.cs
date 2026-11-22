using UnityEngine.SceneManagement;

namespace Whitemount.WMAutoSave.Editor.Storage
{
    internal interface ISceneSnapshotStorage
    {
        bool TryCreateSnapshot(
            Scene scene,
            int retentionCount,
            out string snapshotPath,
            out string error);
    }
}
