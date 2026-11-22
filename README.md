# wmHierarcyAndProjectUtils

Набор инструментов для редактора Unity: автоматические контрольные копии сцен, цветные папки в Project и Hierarchy, а также рулетка в Scene View. Все три инструмента поставляются как отдельные UPM-пакеты: можно установить только нужные.

**Совместимость:** Unity 6.6 (6000.6) и новее для всего набора. `wmAutoSave` заявляет поддержку Unity 6.0, но совместное использование трёх пакетов рассчитано на 6.6. Инструменты работают в редакторе и не добавляют игровую логику в сборку.

![Иллюстрация: цветные папки, счётчики и рулетка](docs/images/editor-overview.png)

> Иллюстрация интерфейса создана для демонстрации возможностей. Реальные расположение панелей, значки и цвета зависят от версии и раскладки Unity.

## Что входит

- **wmFolderColors** — цвета и градиенты папок Project, цветные группы GameObject в Hierarchy, иконка папки, счётчик объектов внутри группы.
- **wmRuler** — измерение между двумя точками в Scene View и показ пройденного расстояния при перемещении объектов.
- **wmAutoSave** — периодические копии изменённых сцен, окно восстановления и обнаружение некорректного завершения редактора. На Windows доступен внешний C++ watchdog.

## Установка через Unity Package Manager

1. Установите Git и откройте проект в Unity 6.6.
2. Откройте **Window → Package Management → Package Manager**.
3. Нажмите **+ → Install package from git URL...**.
4. Вставьте один из адресов ниже. Повторите для остальных пакетов, если они нужны.

```text
https://github.com/MrYulik/wmHierarcyAndProjectUtils.git?path=/Packages/com.whitemount.wmfoldercolors
https://github.com/MrYulik/wmHierarcyAndProjectUtils.git?path=/Packages/com.whitemount.wmruler
https://github.com/MrYulik/wmHierarcyAndProjectUtils.git?path=/Packages/com.whitemount.wmautosave
```

[Unity Package Manager поддерживает параметр `?path=`](https://docs.unity3d.com/6000.0/Documentation/Manual/upm-git.html) для пакетов в подпапках репозитория. Чтобы закрепить конкретную версию, после пути можно добавить `#<commit>` или тег. Для локальной разработки можно скопировать нужную папку из `Packages/` в каталог `Packages/` своего проекта.

## Быстрый пример

1. В **Project** наведите курсор на папку `Assets/Art`, нажмите цветную точку справа и выберите градиент.
2. В **Hierarchy** выделите несколько соседних объектов и выберите **GameObject → Group Selection in Folder**. Появится группа с иконкой папки, цветом и числом обычных GameObject внутри неё. Вложенные группы учитываются, сами папки в счётчик не входят.
3. В **Scene View** включите overlay **wmRuler**, нажмите **Measure** и укажите две точки. При перетаскивании объекта включённый **Show move distance** показывает расстояние перемещения.
4. В **Project Settings → wmAutoSave** задайте интервал. После изменений сцены проверьте копии через **Tools → wmAutoSave → Recovery**.

Подробная пошаговая инструкция: [docs/USAGE.ru.md](docs/USAGE.ru.md).

## Восстановление после сбоя

![Иллюстрация окна восстановления wmAutoSave](docs/images/autosave-recovery.png)

> Это иллюстративный макет, а не снимок установленного пакета. Промпты изображений сохранены в [docs/images/PROMPTS.md](docs/images/PROMPTS.md).

`wmAutoSave` создаёт копии **до** сохранения исходной сцены. После сбоя можно открыть копию отдельно или восстановить исходную сцену через окно Recovery. При восстановлении текущая исходная сцена предварительно дублируется.

**Ограничение:** после падения Unity внешний процесс не может извлечь несохранённое содержимое памяти редактора. Восстанавливается последняя уже записанная контрольная копия. Windows watchdog обнаруживает аварийное завершение; он не выполняет сохранение сцены после краша.

Копии лежат в `Assets/wmAutoSave/Recovery`, настройки — в `ProjectSettings/AutoSaveSettings.asset`. Добавьте `/Assets/wmAutoSave/` в `.gitignore` своего проекта, если не хотите хранить контрольные копии в Git.

## Хранение настроек

- Цвета Project: `ProjectSettings/WMFolderColors.asset`.
- Группы Hierarchy и их цвета: `ProjectSettings/WMHierarchyFolders.asset`.
- Масштаб рулетки: `ProjectSettings/WMRuler.asset`.
- Параметры автосохранения: `ProjectSettings/AutoSaveSettings.asset`.

Для совместной работы сохраняйте нужные файлы `ProjectSettings` в репозитории проекта. Подробнее о каждом пакете: [wmFolderColors](Packages/com.whitemount.wmfoldercolors/README.md), [wmRuler](Packages/com.whitemount.wmruler/README.md), [wmAutoSave](Packages/com.whitemount.wmautosave/README.md).

## Исходный код и лицензия

Код пакетов, Windows watchdog и иллюстрации распространяются по [лицензии MIT](LICENSE). Copyright © 2026 Whitemount Studio.
