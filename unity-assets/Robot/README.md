# Robot: Unity-ready files

Made 2026-11-27 from the user's pick, "Robot M.A.N.U.L." by Andrei Milin (CC Attribution, see CREDITS.md). Source: `assets-source/robot/`.

| File | What |
|---|---|
| `Robot.fbx` | Mesh and rig (75 bones), 1.6 m tall, feet on the floor, pivot centred, Unity axes. No textures inside. |
| `Textures/Robot_BaseColor_<palette>.png` | Base colour, one per palette (1024 px) |
| `Textures/Robot_Normal.png` | Normal map (OpenGL, which is what Unity uses) |
| `Textures/Robot_MaskMap.png` | HDRP mask map: R = metallic, G = AO, B = unused, A = smoothness |
| `RobotAnimated.fbx` | Same robot plus 5 clips: Idle, Working, Sleep (loops), Wave, Celebrate (play once). 30 fps. **Use this one in Unity.** |
| `Textures/Robot_MaskMap_<palette>.png` | Own mask map for metal swaps (gilded, gunmetal, porcelain, copper, chrome) so the metal shines right |
| `Textures/palettes.json` | Palette names and colours (body, accent, metal) and which mask map each uses |
| `Previews/animations-sheet.png` | 4 frames from each clip |
| `Previews/palettes-sheet.png` | Renders of every palette |

In Unity: there's one prefab, plus one HDRP Lit material per palette. They share the normal map and mask map and differ only in base colour.

**Rebuild** (after changing palettes in `tools/robot_palettes.py`):
```
python tools/robot_palettes.py assets-source/robot/extracted/textures unity-assets/Robot/Textures
blender -b --factory-startup -P tools/blender_robot.py -- <abs src fbx> <abs Textures dir> <abs Robot.fbx> <abs preview dir> 1.6 front
```
The paths given to Blender must be absolute. The generated textures and FBX are kept out of git; the scripts rebuild them.

**Notes**
- The rest pose is a T-pose; every clip starts from arms-down.
- The animations are hand-keyed by script (`tools/blender_robot_anim.py`) and a bit janky. Known jank: Celebrate swings through a T-pose on the way up; Working's lean is small. Change the poses in the `ACTIONS` table and rerun.
- 22 palettes: the 12 originals, 5 paint swaps (blueprint, strawberry, cherry, lime, violet: silver metal, new paint) and 5 metal swaps (gilded, gunmetal, porcelain, copper, chrome: orange paint, new metal).
- The palette names are placeholders and show up as the broken robots' colours.

**Facing and bench offset (2026-11-27):** in Blender the robot faces **+Y**, so in Unity it faces **−Z**. Rotate the model 180° inside the prefab. The bench sits **0.62 m in front** of the robot, and "Working" puts its hands on the bench's front edge. Run `TABLE_FBX=<Bench.fbx> blender ... blender_robot_anim.py` to preview the clips with the bench in shot.

**In-game colouring (2026-11-27):** the bundle ships only the factory colours, `Robot_PaintMask.png` (R = panels, G = trim, B = metal) and the colour list (`palettes.json`, plus `paint_refs.json` with each area's typical brightness). The mod paints each colour the first time it's needed (`src/CompanyRnD/PaintShop.cs`), using the same maths as `tools/robot_palettes.py`. The per-colour PNGs that script makes are only for previews, and they aren't committed. To add colours, add them to `tools/robot_palettes.py` or import a list with `tools/import_palettes.py`, then rebuild.
