# wmRuler

An Editor-only Scene View measuring tool for Unity 6.6.

## Use

1. Open the **wmRuler** Scene View overlay. Click **Measure**, then click two points in the Scene View. Move the pointer after the first click to preview the measurement. A third click starts a new measurement. Press **Esc** to leave the tool.
2. With **Show move distance** enabled, drag a selected object using the Move, Rect or Transform tool. A temporary line shows the distance traveled from its position at the start of the drag. For multiple selected objects, the line follows their average position.
3. Set **Meters / unit** if your project does not use one Unity unit per meter. This setting is saved in `ProjectSettings/WMRuler.asset`.

The ruler snaps to colliders when possible. On empty space, it uses a horizontal plane at the height of the first point, or the world XZ plane for the first point. Measurements are visual Editor overlays and do not add components or objects to scenes.
