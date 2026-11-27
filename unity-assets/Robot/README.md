# Robot: Unity-ready files

Made 2026-11-27 from the user's pick, "Robot M.A.N.U.L." by Andrei Milin (CC Attribution, see CREDITS.md). Source: `assets-source/robot/`.

| File | What |
|---|---|
| `Robot.fbx` | Mesh and rig (75 bones), 1.6 m tall, feet on the floor, pivot centred, Unity axes. No textures inside. |
| `Textures/Robot_BaseColor_<palette>.png` | Base colour, one per palette (1024 px) |
| `Textures/Robot_Normal.png` | Normal map (OpenGL, which is what Unity uses) |
| `Textures/Robot_MaskMap.png` | HDRP mask map: R = metallic, G = AO, B = unused, A = smoothness |
| `Textures/palettes.json` | Palette names and colours (body, accent) |
| `Previews/palettes-sheet.png` | Renders of every palette |

In Unity: there's one prefab, plus one HDRP Lit material per palette. They share the normal map and mask map and differ only in base colour.

**Rebuild** (after changing palettes in `tools/robot_palettes.py`):
```
python tools/robot_palettes.py assets-source/robot/extracted/textures unity-assets/Robot/Textures
blender -b --factory-startup -P tools/blender_robot.py -- <abs src fbx> <abs Textures dir> <abs Robot.fbx> <abs preview dir> 1.6 front
```
The paths given to Blender must be absolute. The generated textures and FBX are kept out of git; the scripts rebuild them.

**Notes**
- The model's rest pose has its arms raised. An idle animation (arms lowered, working at the screen) is still to make.
- The palette names are placeholders and show up as the broken robots' colours.
