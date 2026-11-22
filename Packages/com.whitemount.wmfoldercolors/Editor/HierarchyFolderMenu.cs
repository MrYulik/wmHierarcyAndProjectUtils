using System.Collections.Generic;
using Unity.Hierarchy;
using Unity.Hierarchy.Editor;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UIElements;

namespace Whitemount.WMFolderColors.Editor
{
    internal static class HierarchyFolderMenu
    {
        private const string CreateMenuPath = "GameObject/📁 Create Hierarchy Folder";
        private const string GroupMenuPath = "GameObject/🗂 Group Selection in Folder";
        private const string CreateActionName = "📁 Create Hierarchy Folder";
        private const string GroupActionName = "🗂 Group Selection in Folder";

        [InitializeOnLoadMethod]
        private static void Initialize() =>
            HierarchyWindow.PopulateContextMenu += OnPopulateContextMenu;

        private static void OnPopulateContextMenu(HierarchyWindow window, HierarchyView view,
            HierarchyViewItem item, DropdownMenu menu)
        {
            GameObject clicked = item?.Handler is HierarchyGameObjectHandler handler
                ? handler.GetGameObject(item.Node)
                : null;
            List<Transform> roots = GetSelectedRoots(GetContextSelection(clicked));

            // GameObject MenuItems are also copied into the Hierarchy menu. Move our
            // commands instead of showing each command twice.
            for (int index = menu.MenuItems().Count - 1; index >= 0; index--)
            {
                if (menu.MenuItems()[index] is not DropdownMenuAction action)
                    continue;
                if (action.name == CreateActionName || action.name == CreateMenuPath ||
                    action.name == GroupActionName || action.name == GroupMenuPath)
                    menu.RemoveItemAt(index);
            }

            menu.InsertAction(0, CreateActionName, _ => Create(new MenuCommand(clicked)));
            menu.InsertAction(1, GroupActionName, _ => GroupSelection(roots),
                CanGroup(roots) ? DropdownMenuAction.Status.Normal :
                    DropdownMenuAction.Status.Disabled);
            menu.InsertSeparator("", 2);
        }

        [MenuItem(CreateMenuPath, false, 10)]
        private static void Create(MenuCommand command)
        {
            int undoGroup = Undo.GetCurrentGroup();
            Undo.SetCurrentGroupName("Create hierarchy folder");
            var folder = new GameObject("Folder");
            StageUtility.PlaceGameObjectInCurrentStage(folder);
            GameObjectUtility.SetParentAndAlign(folder, command.context as GameObject);
            Undo.RegisterCreatedObjectUndo(folder, "Create hierarchy folder");
            Undo.RecordObject(HierarchyFolderDatabase.instance, "Create hierarchy folder");
            HierarchyFolderDatabase.instance.Set(folder, HierarchyFolderDatabase.Entry.Default);
            Undo.CollapseUndoOperations(undoGroup);
            Selection.activeGameObject = folder;
            EditorApplication.RepaintHierarchyWindow();
        }

        [MenuItem(GroupMenuPath, false, 11)]
        private static void GroupSelection() =>
            GroupSelection(GetSelectedRoots(Selection.gameObjects));

        private static void GroupSelection(List<Transform> roots)
        {
            if (!CanGroup(roots))
                return;

            roots.Sort((left, right) => left.GetSiblingIndex().CompareTo(right.GetSiblingIndex()));
            Transform parent = roots[0].parent;
            int firstIndex = roots[0].GetSiblingIndex();
            int undoGroup = Undo.GetCurrentGroup();
            Undo.SetCurrentGroupName("Group selection in hierarchy folder");

            var folder = new GameObject("Folder");
            StageUtility.PlaceGameObjectInCurrentStage(folder);
            Undo.RegisterCreatedObjectUndo(folder, "Create hierarchy folder");
            if (folder.scene != roots[0].gameObject.scene)
                Undo.MoveGameObjectToScene(folder, roots[0].gameObject.scene,
                    "Move hierarchy folder to selected scene");
            if (parent != null)
                folder.transform.SetParent(parent, false);
            Undo.SetSiblingIndex(folder.transform, firstIndex, "Position hierarchy folder");

            foreach (Transform root in roots)
                Undo.SetTransformParent(root, folder.transform, true,
                    "Group in hierarchy folder");

            Undo.RecordObject(HierarchyFolderDatabase.instance, "Group in hierarchy folder");
            HierarchyFolderDatabase.instance.Set(folder, HierarchyFolderDatabase.Entry.Default);
            Undo.CollapseUndoOperations(undoGroup);
            Selection.activeGameObject = folder;
            EditorApplication.RepaintHierarchyWindow();
        }

        [MenuItem(GroupMenuPath, true)]
        private static bool ValidateGroupSelection() =>
            CanGroup(GetSelectedRoots(Selection.gameObjects));

        [MenuItem("GameObject/wmFolderColors/Mark Selection as Folders", false, 12)]
        private static void MarkSelection()
        {
            int undoGroup = Undo.GetCurrentGroup();
            Undo.SetCurrentGroupName("Mark hierarchy folders");
            Undo.RecordObject(HierarchyFolderDatabase.instance, "Mark hierarchy folders");
            foreach (GameObject gameObject in Selection.gameObjects)
            {
                if (CanMark(gameObject))
                    HierarchyFolderDatabase.instance.Set(gameObject,
                        HierarchyFolderDatabase.Entry.Default);
            }

            Undo.CollapseUndoOperations(undoGroup);
            EditorApplication.RepaintHierarchyWindow();
        }

        [MenuItem("GameObject/wmFolderColors/Mark Selection as Folders", true)]
        private static bool ValidateMarkSelection()
        {
            foreach (GameObject gameObject in Selection.gameObjects)
            {
                if (CanMark(gameObject))
                    return true;
            }

            return false;
        }

        private static bool CanMark(GameObject gameObject) =>
            gameObject != null && !EditorUtility.IsPersistent(gameObject) &&
            gameObject.scene.IsValid() &&
            !HierarchyFolderDatabase.instance.TryGet(gameObject, out _);

        private static GameObject[] GetContextSelection(GameObject clicked)
        {
            GameObject[] selected = Selection.gameObjects;
            if (clicked == null)
                return selected;

            foreach (GameObject gameObject in selected)
            {
                if (gameObject == clicked)
                    return selected;
            }

            return new[] { clicked };
        }

        private static List<Transform> GetSelectedRoots(IEnumerable<GameObject> gameObjects)
        {
            var selected = new HashSet<Transform>();
            foreach (GameObject gameObject in gameObjects)
            {
                if (gameObject != null && !EditorUtility.IsPersistent(gameObject) &&
                    gameObject.scene.IsValid())
                    selected.Add(gameObject.transform);
            }

            var roots = new List<Transform>();
            foreach (Transform transform in selected)
            {
                bool ancestorSelected = false;
                for (Transform parent = transform.parent; parent != null; parent = parent.parent)
                {
                    if (selected.Contains(parent))
                    {
                        ancestorSelected = true;
                        break;
                    }
                }

                if (!ancestorSelected)
                    roots.Add(transform);
            }

            return roots;
        }

        private static bool CanGroup(List<Transform> roots)
        {
            if (roots.Count == 0 ||
                roots.Count == 1 &&
                HierarchyFolderDatabase.instance.TryGet(roots[0].gameObject, out _))
                return false;

            Transform parent = roots[0].parent;
            foreach (Transform root in roots)
            {
                if (root.parent != parent || root.gameObject.scene != roots[0].gameObject.scene)
                    return false;
            }

            return true;
        }
    }
}
