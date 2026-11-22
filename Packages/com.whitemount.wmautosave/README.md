# wmAutoSave

Editor autosave and crash recovery for Unity 6.

## Use

Open **Edit > Project Settings > wmAutoSave**. Changed scenes are copied to
`Assets/wmAutoSave/Recovery` at the configured interval. The copy is made before
the original scene is saved. Modified assets are then saved with
`AssetDatabase.SaveAssets` when that option is enabled. New scenes without an
asset path receive a recovery copy but still need a manual **Save As**.

Use **Tools > wmAutoSave > Save Now** for an immediate save. Use
**Tools > wmAutoSave > Recovery** to inspect copies. **Restore original** first
duplicates the current original scene, then replaces it with the selected copy.
**Open copy** opens the recovery scene without replacing the original.

The recovery folder is ignored by the host project's `.gitignore`. If the
package is used elsewhere, add `/Assets/wmAutoSave/` to that project's
ignore file or intentionally version the recovery copies.

## Crash detection

`Library/wmAutoSave/session.json` identifies a running Editor process. A normal
quit removes it; an unclean exit leaves it for the next launch. A native Windows
watchdog also waits for the Editor process to exit and records unclean exits in
`Library/wmAutoSave/last-crash.txt`. Other platforms use the C# session marker.
Changing the native watchdog option takes effect on the next Editor launch.

The watchdog is an external process. It cannot save in-memory Unity data after
a crash. The latest checkpoint is the recoverable state. Native C++ source is
in `Native/Windows`; the shipped Windows executable is in `Editor/Native/Windows`.
