# Research bench: Unity-ready files

Made 2026-11-27 from "Tool Table" by Percy (CC BY-NC-SA, see CREDITS.md). Source: `assets-source/research-bench/`.

| File | What |
|---|---|
| `Bench.fbx` | Static mesh, simplified from 69,678 to 5,999 triangles. **Narrowed to 0.42** × 0.63 × 0.95 m (width × depth × height), so benches can sit side by side, sitting on the floor, pivot centred, Unity axes. |
| `Textures/Bench_BaseColor.png` | Base colour (1024 px) |
| `Textures/Bench_Normal.png` | Normal map (OpenGL) |
| `Textures/Bench_MaskMap.png` | HDRP mask map, repacked from the model's glTF-style ORM texture (R = AO, G = roughness, B = metallic) |
| `Previews/bench.png` | Render |

**Rebuild:** run `tools/blender_prop.py` (the usage line is at the top of the script) with 6000 triangles, 0.95 m tall and 0.42 m wide. The texture repack is the one-liner noted in the commit history.
