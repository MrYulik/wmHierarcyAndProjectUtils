# wmFolderColors

Color folders in **Project** and organize scene objects with colored groups in **Hierarchy**. Requires Unity 6.6.

![Colored Project folders in Unity](docs/images/project-folders.png)

## Install

In Unity, open **Window → Package Management → Package Manager**, choose **+ → Install package from git URL...**, and paste:

```text
https://github.com/MrYulik/wmHierarcyAndProjectUtils.git?path=/Packages/com.whitemount.wmfoldercolors
```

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

[MIT License](LICENSE).
