# Whitemount Unity editor tools

Color folders in **Project** and **Hierarchy**, and measure distances in **Scene View**. Requires Unity 6.6.

## Install

Use **Window → Package Management → Package Manager → + → Install package from git URL...**. Install either tool with its URL:

```text
https://github.com/MrYulik/wmHierarcyAndProjectUtils.git?path=/Packages/com.whitemount.wmfoldercolors
https://github.com/MrYulik/wmHierarcyAndProjectUtils.git?path=/Packages/com.whitemount.wmruler
```

## wmFolderColors

![Colored Project folders in Unity](docs/images/project-folders.png)

## Project folders

Hover over a folder under `Assets`, click the color button, and choose a solid color or gradient.

![Quick color palette](docs/images/quick-palette.png)

For custom colors, click **Custom gradient...** or open **Tools → Whitemount → wmFolderColors → Palette...**. Choose a fill, set the colors, and click **Apply color**.

![Custom gradient editor](docs/images/gradient-editor.png)

## Hierarchy folders

![Colored Hierarchy folders and their object counts](docs/images/hierarchy-folders.png)

- **GameObject → Create Hierarchy Folder** creates an empty folder group.
- **GameObject → Group Selection in Folder** wraps selected objects in a folder group.
- Click the color button on a folder row to choose a color or gradient. The number beside it counts regular GameObjects in the group, including objects in nested folders. Folder GameObjects themselves are excluded.

Colors are stored in `ProjectSettings/WMFolderColors.asset` and `ProjectSettings/WMHierarchyFolders.asset`. Commit these files to share colors with your team.

## wmRuler

Open the **wmRuler** overlay in Scene View and click **Measure**. Click two points to see their distance; press **Esc** to exit. When **Show move distance** is enabled, moving a selected object shows how far it traveled. Set **Meters / unit** in the overlay if your scale differs from one meter per Unity unit.

[MIT License](LICENSE).
