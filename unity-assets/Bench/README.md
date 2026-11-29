# Research bench: Unity-ready files

Made 2026-11-29 from "Metal Table (FBX) 1K 10MB" by Combinators (CC BY 4.0, see CREDITS.md). The original is in `model-sources/Bench/`.

| File | What |
|---|---|
| `Bench.fbx` | One mesh with 732 triangles (736 in the original) and two materials, 0.95 x 0.67 x 1.00 m. It stands on the floor, with its pivot in the middle. `BundleBuilder.cs` turns it 90 degrees and stretches it to 0.66 x 1.1 x 1.0 m (width x depth x height). |
| `Textures/Bench_0_*.png` | The metal (1024 px). **This texture repeats**, so it can't share a picture with the feet. |
| `Textures/Bench_1_*.png` | The feet (256 px) |

Each material has a base colour, a normal map (OpenGL) and a small mask map. The original only has one number each for roughness and metal, so the mask maps are plain.

**Most of the original is inside out.** Sketchfab draws both sides of each face, but the game only draws the outside, so the top would be invisible and things would sink into it. `tools/blender_bench.py` turns every part the right way out, then checks that the tabletop is at the right height and faces up.

**Rebuild:** `blender -b --factory-startup --disable-autoexec -P tools/blender_bench.py -- build model-sources/Bench/metal-table.glb <folder> 1.0 1024,256`, then copy `Bench.fbx` and `Textures` here **and** into `unity-project/Assets/CompanyRnD/Bench`, and run `python tools/scrub_fbx.py` on both copies.
