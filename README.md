# wmFolderColors

Цветные папки в **Project** и группы в **Hierarchy** для Unity 6.6.

![Папки Project в Unity](docs/images/project-folders.png)

## Установка

В Unity откройте **Window → Package Management → Package Manager**, нажмите **+ → Install package from git URL...** и вставьте:

```text
https://github.com/MrYulik/wmHierarcyAndProjectUtils.git?path=/Packages/com.whitemount.wmfoldercolors
```

## Project

Наведите курсор на папку внутри `Assets`, нажмите точку выбора цвета и выберите цвет или градиент.

![Быстрая палитра](docs/images/quick-palette.png)

Для своих цветов нажмите **Custom gradient...** или откройте **Tools → Whitemount → wmFolderColors → Palette...**. Выберите тип заливки, два цвета и нажмите **Apply color**.

![Редактор градиента](docs/images/gradient-editor.png)

## Hierarchy

- **GameObject → Create Hierarchy Folder** создаёт группу с иконкой папки.
- **GameObject → Group Selection in Folder** помещает выделенные объекты в новую группу.
- Нажмите цветной индикатор справа от группы, чтобы изменить её цвет. Число рядом показывает объекты внутри, в том числе во вложенных группах; сами папки не считаются.

Цвета хранятся в `ProjectSettings/WMFolderColors.asset` и `ProjectSettings/WMHierarchyFolders.asset`. Чтобы передать их другим участникам проекта, добавьте эти файлы в Git.

[Лицензия MIT](LICENSE).
