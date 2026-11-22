using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Whitemount.WMFolderColors.Editor
{
    [InitializeOnLoad]
    internal static class HierarchyFolderMigration
    {
        static HierarchyFolderMigration()
        {
            EditorApplication.delayCall += MigrateLoadedScenes;
            EditorSceneManager.sceneOpened += (scene, _) => MigrateScene(scene);
            EditorSceneManager.sceneSaved += HierarchyFolderDatabase.instance.FlushScene;
            Undo.undoRedoPerformed += HierarchyFolderDatabase.instance.OnUndo;
        }

        private static void MigrateLoadedScenes()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                return;

            for (int i = 0; i < SceneManager.sceneCount; i++)
                MigrateScene(SceneManager.GetSceneAt(i));
        }

        private static void MigrateScene(Scene scene)
        {
            if (!scene.IsValid() || !scene.isLoaded ||
                EditorApplication.isPlayingOrWillChangePlaymode)
                return;

            int undoGroup = Undo.GetCurrentGroup();
            Undo.SetCurrentGroupName("Migrate hierarchy folder colors");
            bool changed = false;
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                foreach (HierarchyFolder oldFolder in
                    root.GetComponentsInChildren<HierarchyFolder>(true))
                {
                    if (oldFolder == null)
                        continue;

                    var entry = new HierarchyFolderDatabase.Entry
                    {
                        HasColor = oldFolder.HasColor,
                        Primary = oldFolder.PrimaryColor,
                        Secondary = oldFolder.SecondaryColor,
                        Fill = (FolderFill)oldFolder.Fill,
                        TintChildren = oldFolder.TintChildren
                    };
                    HierarchyFolderDatabase.instance.Set(oldFolder.gameObject, entry);
                    Undo.DestroyObjectImmediate(oldFolder);
                    changed = true;
                }
            }

            if (changed)
            {
                Undo.CollapseUndoOperations(undoGroup);
                EditorApplication.RepaintHierarchyWindow();
            }
        }
    }
}
