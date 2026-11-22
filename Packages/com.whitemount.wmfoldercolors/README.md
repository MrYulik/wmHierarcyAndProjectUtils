# wmFolderColors

Color folders in the Project window and organize scene objects with colored groups in the Hierarchy. Requires Unity 6.6. Hierarchy groups are plain GameObjects; no component is added to them.

## Use

1. Hover over a folder under `Assets` in the Project window and click the small palette dot. The popup offers solid colors and gradients; clicking a swatch applies it immediately.
2. For custom colors, click **Custom gradient...** in the popup or open **Tools > Whitemount > wmFolderColors > Palette...**.
3. In the full palette, choose **Solid**, **Soft gradient**, or **Diagonal gradient**, adjust the top and bottom colors, and click **Apply color**. **Reset** restores Unity's default folder icon.

The Project window context menu also contains **wmFolderColors > Quick colors** for one-click solid colors. Selecting several folders applies a swatch to all of them.

Colors are saved in `ProjectSettings/WMFolderColors.asset`, so they are shared with the project when that file is committed. Entries use folder GUIDs; moving or renaming a folder preserves its color as long as its `.meta` file is preserved.

Older saved solid colors are loaded automatically. Only folders under `Assets` are editable. Deleted folder entries do not affect other folders.

## Hierarchy folders

1. Use **GameObject > 📁 Create Hierarchy Folder** or the same top-level item in the Hierarchy create/context menu. This creates an empty GameObject. Children can be dragged beneath it like any other GameObject.
2. Select sibling objects and use **GameObject > 🗂 Group Selection in Folder** to wrap them in a new folder. The two folder commands appear at the top of the Unity 6.6 Hierarchy context menu. The group command supports Undo and keeps world transforms. Selected objects must share one parent and one scene. Grouping a single existing folder is disabled to prevent accidental chains of nested folders.
3. Use **GameObject > wmFolderColors > Mark Selection as Folders** to color existing group GameObjects without changing their children.
4. Hover over a hierarchy folder and click its small color swatch on the right. Choose a solid color, a gradient, or custom colors. **Reset color** removes the tint while keeping the group.

Each hierarchy folder shows the number of regular GameObjects in its subtree. Objects inside nested folders are included; the folder GameObjects themselves are excluded. The count updates when the Hierarchy changes, including Undo and Redo.

Hierarchy colors are stored in `ProjectSettings/WMHierarchyFolders.asset` using Unity global object IDs. Commit that file with the project to share colors. For a new unsaved scene, colors remain in memory until the scene is saved. Moving a GameObject to a different scene changes its ID, so its color must be set again. Child rows inherit the nearest colored folder tint by default; disable **Color child rows** in the palette if you only want the header colored. Folder groups display Unity's built-in open or closed folder icon in the Hierarchy, tinted to match the group color; other objects retain their normal icons.

Groups created by earlier versions with a `HierarchyFolder` component are migrated automatically when the scene opens. The component is removed and the color is copied to the project settings. Save the scene afterward to retain the component removal. The legacy component type remains in the package for migration compatibility.
