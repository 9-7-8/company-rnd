// Builds the Company R&D asset bundle: robot (22 palette materials, animator) and bench, as prefabs.
// Run: Unity.exe -batchmode -projectPath <this project> -executeMethod BundleBuilder.Build -quit -logFile <log>
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

public static class BundleBuilder
{
    const string Root = "Assets/CompanyRnD";
    const string Gen = Root + "/Generated";
    const string BundleName = "companyrnd";
    static readonly string[] Loops = { "Idle", "Working", "Sleep" };
    const float RobotScale = 1.25f;                                   // 1.6 m model -> about 2 m
    static readonly Vector3 BenchSize = new Vector3(0.66f, 1.0f, 1.1f); // width, height, depth (front to back)
    const float BenchOffset = 0.9f;                                   // bench centre in front of the robot
    const float EyeGlow = 6f;                                         // eye emission strength
    const float BrokenScale = 0.6f;                                   // curled robot as scrap, about 0.55 m
    const float BenchTurn = 90f;                                      // degrees; its long side runs front to back
    static readonly List<string> report = new List<string>();

    [Serializable] class Palette { public string name, file, maskmap; }
    [Serializable] class PaletteList { public Palette[] items; }

    public static void Build()
    {
        try { BuildInner(); }
        catch (Exception e) { Debug.LogError("BUNDLE FAILED: " + e); EditorApplication.Exit(1); }
    }

    static void BuildInner()
    {
        AssetDatabase.Refresh();
        Directory.CreateDirectory(Gen);

        // ---- textures ----
        foreach (var path in Directory.GetFiles(Root, "*.png", SearchOption.AllDirectories).Select(p => p.Replace('\\', '/')))
        {
            var ti = (TextureImporter)AssetImporter.GetAtPath(path);
            bool normal = path.Contains("_Normal"), linear = normal || path.Contains("_MaskMap");
            ti.textureType = normal ? TextureImporterType.NormalMap : TextureImporterType.Default;
            ti.sRGBTexture = !linear && !path.Contains("_PaintMask");
            ti.maxTextureSize = 1024;
            // the mod paints robot colours in game from these, so it must be able to read their pixels exactly
            bool paintSource = path.EndsWith("Robot_BaseColor_factory.png") || path.Contains("Robot_PaintMask") || path.EndsWith("Robot_MaskMap.png");
            ti.isReadable = paintSource;
            if (paintSource) { ti.textureCompression = TextureImporterCompression.Uncompressed; ti.mipmapEnabled = false; }
            ti.SaveAndReimport();
        }

        // ---- models ----
        var robotPath = Root + "/Robot/RobotAnimated.fbx";
        var mi = (ModelImporter)AssetImporter.GetAtPath(robotPath);
        mi.materialImportMode = ModelImporterMaterialImportMode.None;
        mi.animationType = ModelImporterAnimationType.Generic;
        mi.SaveAndReimport();
        var clipsIn = mi.defaultClipAnimations;
        foreach (var c in clipsIn)
        {
            c.name = c.name.Contains("|") ? c.name.Substring(c.name.LastIndexOf('|') + 1) : c.name;
            c.loopTime = Loops.Contains(c.name);
        }
        mi.clipAnimations = clipsIn;
        mi.SaveAndReimport();
        report.Add("clips: " + string.Join(", ", clipsIn.Select(c => c.name)));

        var benchPath = Root + "/Bench/Bench.fbx";
        var bi = (ModelImporter)AssetImporter.GetAtPath(benchPath);
        bi.materialImportMode = ModelImporterMaterialImportMode.None;
        bi.animationType = ModelImporterAnimationType.None;
        bi.SaveAndReimport();

        // ---- materials ----
        var lit = Shader.Find("HDRP/Lit");
        if (lit == null) throw new Exception("HDRP/Lit shader not found");
        Material MakeMat(string name, string baseTex, string normalTex, string maskTex, string emissionTex = null)
        {
            var m = new Material(lit) { name = name };
            m.SetTexture("_BaseColorMap", AssetDatabase.LoadAssetAtPath<Texture2D>(baseTex));
            m.SetTexture("_NormalMap", AssetDatabase.LoadAssetAtPath<Texture2D>(normalTex));
            m.SetTexture("_MaskMap", AssetDatabase.LoadAssetAtPath<Texture2D>(maskTex));
            m.SetFloat("_Metallic", 1f);
            m.EnableKeyword("_NORMALMAP"); m.EnableKeyword("_NORMALMAP_TANGENT_SPACE"); m.EnableKeyword("_MASKMAP");
            if (emissionTex != null && File.Exists(emissionTex))
            {
                // glowing white eye dots (white where the mask is, black elsewhere)
                m.SetTexture("_EmissiveColorMap", AssetDatabase.LoadAssetAtPath<Texture2D>(emissionTex));
                m.SetColor("_EmissiveColor", Color.white * EyeGlow);
                m.SetColor("_EmissiveColorLDR", Color.white);
                m.SetFloat("_EmissiveIntensity", EyeGlow);
                m.SetFloat("_UseEmissiveIntensity", 1f);
                m.EnableKeyword("_EMISSIVE_COLOR_MAP");
                m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
            }
            try { UnityEditor.Rendering.HighDefinition.HDShaderUtils.ResetMaterialKeywords(m); } catch (Exception e) { report.Add("keyword reset skipped: " + e.Message); }
            var p = $"{Gen}/{name}.mat";
            AssetDatabase.CreateAsset(m, p);
            return AssetDatabase.LoadAssetAtPath<Material>(p);
        }

        var tex = Root + "/Robot/Textures/";
        var pals = JsonUtility.FromJson<PaletteList>("{\"items\":" + File.ReadAllText(tex + "palettes.json") + "}").items;
        // one robot material; the mod paints every other colour in game from the factory colours,
        // the paint-area map and the colour list (2026-11-27: keeps the mod small however many colours there are)
        var factory = MakeMat("Robot_factory", tex + "Robot_BaseColor_factory.png", tex + "Robot_Normal.png", tex + "Robot_MaskMap.png", tex + "Robot_Emission.png");
        foreach (var f in new[] { "palettes.json", "paint_refs.json" })
        {
            File.Copy(tex + f, Gen + "/" + Path.GetFileNameWithoutExtension(f) + ".txt", true);
            AssetDatabase.ImportAsset(Gen + "/" + Path.GetFileNameWithoutExtension(f) + ".txt");
        }
        foreach (var f in new[] { "Robot_BaseColor_factory.png", "Robot_PaintMask.png", "Robot_MaskMap.png" })
            AssetImporter.GetAtPath(tex + f).SetAssetBundleNameAndVariant(BundleName, "");
        report.Add($"colours in list: {pals.Length} (painted in game)");
        // the bench keeps its own materials, in the order tools/blender_bench.py numbered them
        var benchMats = new List<Material>();
        for (int i = 0; File.Exists($"{Root}/Bench/Textures/Bench_{i}_BaseColor.png"); i++)
            benchMats.Add(MakeMat("Bench" + i, $"{Root}/Bench/Textures/Bench_{i}_BaseColor.png", $"{Root}/Bench/Textures/Bench_{i}_Normal.png", $"{Root}/Bench/Textures/Bench_{i}_MaskMap.png"));

        // ---- animator ----
        var clips = AssetDatabase.LoadAllAssetsAtPath(robotPath).OfType<AnimationClip>().Where(c => !c.name.StartsWith("__preview")).ToList();
        var ac = AnimatorController.CreateAnimatorControllerAtPath(Gen + "/Robot.controller");
        var sm = ac.layers[0].stateMachine;
        foreach (var c in clips)
        {
            var st = sm.AddState(c.name); st.motion = c;
            if (c.name == "Idle") sm.defaultState = st;
        }

        // ---- robot prefab: model rotated so it faces +Z ----
        var robotModel = AssetDatabase.LoadAssetAtPath<GameObject>(robotPath);
        var robotRoot = new GameObject("CompanyRnD_Robot");
        var model = (GameObject)PrefabUtility.InstantiatePrefab(robotModel);
        model.transform.SetParent(robotRoot.transform, false);
        foreach (var r in model.GetComponentsInChildren<Renderer>()) r.sharedMaterial = factory;
        var anim = model.GetComponent<Animator>();
        if (anim == null) anim = model.AddComponent<Animator>(); // Unity's fake-null breaks '??'
        anim.runtimeAnimatorController = ac;
        anim.applyRootMotion = false;

        // which way do the hands reach in "Working"? that's the robot's front
        var work = clips.First(c => c.name == "Working");
        var torso = model.GetComponentsInChildren<Transform>().First(t => t.name == "Torso1");
        var hand = model.GetComponentsInChildren<Transform>().First(t => t.name == "Hand2_l");
        var idle = clips.First(c => c.name == "Idle");
        idle.SampleAnimation(model, 0); var h0 = hand.position - torso.position;
        work.SampleAnimation(model, 0); var h1 = hand.position - torso.position;
        var front = Vector3.ProjectOnPlane(h1 - h0, Vector3.up).normalized;
        float yaw = Vector3.SignedAngle(front, Vector3.forward, Vector3.up);
        yaw = Mathf.Round(yaw / 90f) * 90f;
        model.transform.localRotation = Quaternion.Euler(0, yaw, 0);
        model.transform.localScale = Vector3.one * RobotScale; // about 2 m tall
        idle.SampleAnimation(model, 0);
        report.Add($"robot front before turn: {front}, turned by {yaw} deg");
        var robotBounds = Bounds(model);
        report.Add($"robot bounds: {robotBounds.size}");

        // ---- bench prefab: narrow side along X, collider ----
        var benchModel = AssetDatabase.LoadAssetAtPath<GameObject>(benchPath);
        var benchRoot = new GameObject("CompanyRnD_Bench");
        // the imported model carries its own axis-conversion rotation, so stretch a plain holder instead
        var holder = new GameObject("Model");
        holder.transform.SetParent(benchRoot.transform, false);
        var bm = (GameObject)PrefabUtility.InstantiatePrefab(benchModel);
        bm.transform.SetParent(holder.transform, false);
        foreach (var r in bm.GetComponentsInChildren<Renderer>())
        {
            if (r.sharedMaterials.Length != benchMats.Count) throw new Exception($"the bench has {r.sharedMaterials.Length} materials, but there are textures for {benchMats.Count}");
            r.sharedMaterials = benchMats.ToArray();
        }
        // turn the table so its long side runs from the robot towards you
        bm.transform.rotation = Quaternion.Euler(0, BenchTurn, 0) * bm.transform.rotation;
        var bb = BoundsFresh(holder);
        // stretch to a long, narrow table (holder's axes are the station's axes)
        holder.transform.localScale = new Vector3(BenchSize.x / bb.size.x, BenchSize.y / bb.size.y, BenchSize.z / bb.size.z);
        bb = BoundsFresh(holder);
        // box = what you look at (a trigger, so it doesn't block); mesh = the real solid shape items rest on
        var col = benchRoot.AddComponent<BoxCollider>();
        col.center = bb.center; col.size = bb.size; col.isTrigger = true;
        foreach (var mf in bm.GetComponentsInChildren<MeshFilter>())
        {
            var mc = mf.gameObject.AddComponent<MeshCollider>();
            mc.sharedMesh = mf.sharedMesh; mc.convex = false;
        }
        // the real tabletop: cast down at the middle (the rails stick up above it)
        Physics.SyncTransforms();
        float topY = bb.max.y;
        var origin = benchRoot.transform.position + new Vector3(bb.center.x, bb.max.y + 1f, bb.center.z);
        var tops = Physics.RaycastAll(origin, Vector3.down, bb.size.y + 2f).Where(h => h.collider is MeshCollider).OrderBy(h => h.distance).ToArray();
        if (tops.Length > 0) topY = tops[0].point.y - benchRoot.transform.position.y;
        report.Add($"bench tabletop at {topY:0.000} (bounds top {bb.max.y:0.000}, mesh hits {tops.Length})");
        var top = new GameObject("ScrapSpot").transform; // where the researched scrap rests
        top.SetParent(benchRoot.transform, false);
        top.localPosition = new Vector3(bb.center.x, topY + 0.005f, bb.center.z);
        report.Add($"bench bounds: {bb.size}, top at {bb.max.y}");

        // ---- station: robot + bench as one movable unit ----
        var station = new GameObject("CompanyRnD_Station");
        var rs = UnityEngine.Object.Instantiate(robotRoot, station.transform); rs.name = "Robot";
        var bs = UnityEngine.Object.Instantiate(benchRoot, station.transform); bs.name = "Bench";
        bs.transform.localPosition = new Vector3(0, 0, BenchOffset);

        // ---- broken robot (scrap): the curled-up robot as a plain mesh; the mod adds the item parts ----
        var brokenRoot = new GameObject("CompanyRnD_BrokenRobotModel");
        var brokenPath = Root + "/BrokenRobot/BrokenRobot.fbx";
        if (File.Exists(brokenPath))
        {
            var bri = (ModelImporter)AssetImporter.GetAtPath(brokenPath);
            bri.materialImportMode = ModelImporterMaterialImportMode.None; bri.animationType = ModelImporterAnimationType.None;
            bri.SaveAndReimport();
            var bmod = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(brokenPath));
            bmod.transform.SetParent(brokenRoot.transform, false);
            bmod.transform.localScale = Vector3.one * BrokenScale;
            foreach (var r in bmod.GetComponentsInChildren<Renderer>()) r.sharedMaterial = factory;
            report.Add($"broken robot size: {BoundsFresh(brokenRoot).size}");
        }
        else report.Add("broken robot model missing");

        foreach (var (go, name) in new[] { (robotRoot, "CompanyRnD_Robot"), (benchRoot, "CompanyRnD_Bench"), (station, "CompanyRnD_Station"), (brokenRoot, "CompanyRnD_BrokenRobotModel") })
        {
            PrefabUtility.SaveAsPrefabAsset(go, $"{Gen}/{name}.prefab");
            UnityEngine.Object.DestroyImmediate(go);
        }

        // ---- small props (gear and new scrap): Props/<Name>/<Name>.fbx + <Name>.png, made by tools/blender_bake_prop.py ----
        // one mesh, one material with one small baked texture each; a glow.txt in the folder (a colour, e.g. 0.4 0.9 1 3) makes it glow
        var propsDir = Root + "/Props";
        if (Directory.Exists(propsDir))
            foreach (var dir in Directory.GetDirectories(propsDir))
            {
                var name = Path.GetFileName(dir);
                var fbx = $"{propsDir}/{name}/{name}.fbx"; var png = $"{propsDir}/{name}/{name}.png";
                if (!File.Exists(fbx) || !File.Exists(png)) { report.Add($"prop {name}: missing fbx or png"); continue; }
                var ti = (TextureImporter)AssetImporter.GetAtPath(png);
                ti.textureType = TextureImporterType.Default; ti.sRGBTexture = true; ti.maxTextureSize = 256;
                ti.textureCompression = TextureImporterCompression.Compressed; ti.SaveAndReimport();
                var mi2 = (ModelImporter)AssetImporter.GetAtPath(fbx);
                mi2.materialImportMode = ModelImporterMaterialImportMode.None; mi2.animationType = ModelImporterAnimationType.None;
                mi2.isReadable = true; // the mod reads it for its collider
                mi2.SaveAndReimport();
                var m = new Material(lit) { name = "Prop_" + name };
                m.SetTexture("_BaseColorMap", AssetDatabase.LoadAssetAtPath<Texture2D>(png));
                m.SetFloat("_Metallic", 0f); m.SetFloat("_Smoothness", 0.35f);
                var glow = $"{propsDir}/{name}/glow.txt";
                if (File.Exists(glow))
                {
                    var g = File.ReadAllText(glow).Split(new[] { ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries).Select(s => float.Parse(s, System.Globalization.CultureInfo.InvariantCulture)).ToArray();
                    var glowCol = new Color(g[0], g[1], g[2]);
                    m.SetTexture("_EmissiveColorMap", AssetDatabase.LoadAssetAtPath<Texture2D>(png));
                    m.SetColor("_EmissiveColor", glowCol * g[3]); m.SetColor("_EmissiveColorLDR", glowCol);
                    m.SetFloat("_EmissiveIntensity", g[3]); m.SetFloat("_UseEmissiveIntensity", 1f);
                    m.EnableKeyword("_EMISSIVE_COLOR_MAP");
                }
                try { UnityEditor.Rendering.HighDefinition.HDShaderUtils.ResetMaterialKeywords(m); } catch { }
                AssetDatabase.CreateAsset(m, $"{Gen}/Prop_{name}.mat");
                var root = new GameObject("CompanyRnD_Prop_" + name);
                var inst = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(fbx));
                inst.transform.SetParent(root.transform, false);
                foreach (var r in inst.GetComponentsInChildren<Renderer>()) r.sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>($"{Gen}/Prop_{name}.mat");
                report.Add($"prop {name}: {BoundsFresh(inst).size}");
                PrefabUtility.SaveAsPrefabAsset(root, $"{Gen}/CompanyRnD_Prop_{name}.prefab");
                UnityEngine.Object.DestroyImmediate(root);
            }

        // ---- bundle ----
        foreach (var p in AssetDatabase.FindAssets("", new[] { Gen }).Select(AssetDatabase.GUIDToAssetPath))
            AssetImporter.GetAtPath(p).SetAssetBundleNameAndVariant(BundleName, "");
        var outDir = "Build";
        Directory.CreateDirectory(outDir);
        var manifest = BuildPipeline.BuildAssetBundles(outDir, BuildAssetBundleOptions.ChunkBasedCompression, BuildTarget.StandaloneWindows64);
        if (manifest == null) throw new Exception("BuildAssetBundles returned null");
        report.Add("bundle assets: " + string.Join(", ", AssetDatabase.GetAssetPathsFromAssetBundle(BundleName).Select(Path.GetFileName)));
        File.WriteAllLines(Path.Combine(outDir, "build-report.txt"), report);
        Debug.Log("BUNDLE OK\n" + string.Join("\n", report));
    }

    /// <summary>Bounds from mesh vertices through the current transforms (renderer bounds can be stale in batch mode).</summary>
    static Bounds BoundsFresh(GameObject go)
    {
        Bounds? b = null;
        var origin = go.transform.parent != null ? go.transform.parent.position : Vector3.zero;
        foreach (var mf in go.GetComponentsInChildren<MeshFilter>())
            foreach (var v in mf.sharedMesh.vertices)
            {
                var w = mf.transform.TransformPoint(v) - origin;
                if (b == null) b = new Bounds(w, Vector3.zero); else { var x = b.Value; x.Encapsulate(w); b = x; }
            }
        return b ?? new Bounds();
    }

    static Bounds Bounds(GameObject go)
    {
        var rs = go.GetComponentsInChildren<Renderer>();
        var b = rs[0].bounds;
        foreach (var r in rs) b.Encapsulate(r.bounds);
        b.center -= go.transform.parent != null ? go.transform.parent.position : Vector3.zero;
        return b;
    }
}
