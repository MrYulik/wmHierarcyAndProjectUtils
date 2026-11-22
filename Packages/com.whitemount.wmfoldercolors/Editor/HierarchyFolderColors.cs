using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Whitemount.WMFolderColors.Editor
{
    internal static class HierarchyFolderColors
    {
        internal static List<GameObject> GetSelection(GameObject clicked)
        {
            var folders = new List<GameObject>();
            foreach (GameObject gameObject in Selection.gameObjects)
            {
                if (HierarchyFolderDatabase.instance.TryGet(gameObject, out _))
                    folders.Add(gameObject);
            }

            if (!folders.Contains(clicked))
                return new List<GameObject> { clicked };

            return folders;
        }

        internal static void Apply(IReadOnlyList<GameObject> folders,
            FolderAppearance? appearance, bool? tintChildren = null)
        {
            if (folders == null || folders.Count == 0)
                return;

            HierarchyFolderDatabase database = HierarchyFolderDatabase.instance;
            int undoGroup = Undo.GetCurrentGroup();
            Undo.SetCurrentGroupName("Color hierarchy folders");
            Undo.RecordObject(database, "Color hierarchy folders");

            foreach (GameObject gameObject in folders)
            {
                if (!database.TryGet(gameObject, out HierarchyFolderDatabase.Entry entry))
                    continue;

                if (appearance.HasValue)
                {
                    FolderAppearance value = appearance.Value;
                    entry.HasColor = true;
                    entry.Primary = value.Primary;
                    entry.Secondary = value.Secondary;
                    entry.Fill = value.Fill;
                }
                else
                {
                    entry.HasColor = false;
                }

                if (tintChildren.HasValue)
                    entry.TintChildren = tintChildren.Value;

                database.Set(gameObject, entry);
            }

            Undo.CollapseUndoOperations(undoGroup);
        }
    }
}
