using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
using UnityEngine;

namespace CompanyRnD
{
    /// <summary>Paints robot colours in game, the first time each is needed, from the factory texture, a
    /// paint-area map (R = panels, G = trim, B = metal) and the colour list. Same maths as
    /// tools/robot_palettes.py, so colours match the previews. Keeps the mod small however many colours exist.
    /// The per-pixel work runs on a background thread; only the upload to the graphics card happens in game,
    /// one colour per frame, so landing doesn't hitch.
    /// The three source pictures' pixels (12 MB) are read when a colour is first asked for and let go when the last one
    /// is painted (they used to be held from the game's start to its end).</summary>
    internal static class PaintShop
    {
#pragma warning disable CS0649 // filled from JSON
        internal class Palette { public string name, body, accent, metal, texture; public double? metallic; }
#pragma warning restore CS0649

        class Job { public Palette P; public Task<(Color32[] baseCol, Color32[] mask)> Work; }

        static Material factory;
        static AssetBundle source;
        static Texture2D baseTex, maskTex;        // the factory robot's own textures: drawn, so they stay loaded
        static Color32[] basePx, paintPx, maskPx; // only while colours are being painted (ReadPixels, DropPixels)
        static int w, h;
        static Dictionary<string, float> refs;
        static List<Palette> list = new List<Palette>();
        static readonly Dictionary<string, Material> cache = new Dictionary<string, Material>();
        static readonly Dictionary<string, Job> jobs = new Dictionary<string, Job>();

        public static IReadOnlyList<Palette> All => list;

        public static void Load(AssetBundle bundle)
        {
            if (bundle == null) return;
            factory = bundle.LoadAsset<Material>("Robot_factory");
            var pal = bundle.LoadAsset<TextAsset>("palettes");
            var rf = bundle.LoadAsset<TextAsset>("paint_refs");
            baseTex = bundle.LoadAsset<Texture2D>("Robot_BaseColor_factory");
            maskTex = bundle.LoadAsset<Texture2D>("Robot_MaskMap");
            if (factory == null || pal == null || rf == null || baseTex == null || maskTex == null)
            { Plugin.Log.LogWarning("Robot paint data missing from the bundle; robots stay in factory colours."); return; }
            source = bundle;
            list = JsonConvert.DeserializeObject<List<Palette>>(pal.text) ?? new List<Palette>();
            refs = JsonConvert.DeserializeObject<Dictionary<string, float>>(rf.text);
            w = baseTex.width; h = baseTex.height;
            cache["factory"] = factory;
            AddPlayerColours();
            Plugin.Log.LogInfo($"Robot paint shop ready: {list.Count} colours");
        }

        /// <summary>The material for a colour if it's ready; otherwise starts painting it and returns null
        /// (the robot keeps its current look until then).</summary>
        public static Material Get(string name)
        {
            if (factory == null) return null;
            Stations.FixShaders(); // painted copies inherit the factory material's shader
            if (string.IsNullOrEmpty(name)) name = "factory";
            if (cache.TryGetValue(name, out var m)) return m;
            var p = list.FirstOrDefault(x => x.name == name);
            if (p == null) return factory;
            if (p.texture != null) return cache[name] = HandPainted(p);
            if (!jobs.ContainsKey(name))
            {
                if (!ReadPixels()) return cache[name] = factory;
                // the job keeps its own hold on the arrays, so letting go of ours never pulls them from under it
                Color32[] b = basePx, pt = paintPx, mk = maskPx;
                jobs[name] = new Job { P = p, Work = Task.Run(() => (PaintBase(p, b, pt), p.metallic != null && p.metal != null ? PaintMask((float)p.metallic.Value, mk, pt) : null)) };
            }
            return null;
        }

        /// <summary>Reads the three source pictures' pixels unless they're held already. The paint-area map is never drawn,
        /// so its texture is unloaded again straight away; the open bundle gives it back next time.</summary>
        static bool ReadPixels()
        {
            if (basePx != null) return true;
            var t0 = Time.realtimeSinceStartup;
            Texture2D paintTex = null;
            try
            {
                paintTex = source.LoadAsset<Texture2D>("Robot_PaintMask");
                if (paintTex == null) throw new Exception("Robot_PaintMask is not in the bundle");
                var b = baseTex.GetPixels32(); var pt = paintTex.GetPixels32(); var mk = maskTex.GetPixels32();
                if (pt.Length != b.Length || mk.Length != b.Length) throw new Exception("the three pictures aren't the same size");
                basePx = b; paintPx = pt; maskPx = mk;
            }
            catch (Exception e)
            {
                Plugin.Log.LogWarning($"Couldn't read the robot paint data ({e.Message}); robots stay in factory colours.");
                return false;
            }
            finally { if (paintTex != null) Resources.UnloadAsset(paintTex); }
            Plugin.Log.LogInfo($"Robot paint data read: {w}x{h}, {(basePx.Length * 12L) >> 20} MB held while painting ({(Time.realtimeSinceStartup - t0) * 1000f:0} ms)");
            return true;
        }

        static void DropPixels() { basePx = paintPx = maskPx = null; }

        /// <summary>Called every frame: uploads at most one finished colour to the graphics card.</summary>
        public static void Pump()
        {
            if (jobs.Count == 0) return;
            Job done = null;
            foreach (var j in jobs.Values) if (j.Work.IsCompleted) { done = j; break; }
            if (done == null) return;
            jobs.Remove(done.P.name);
            if (jobs.Count == 0) DropPixels(); // nothing left to paint
            if (done.Work.IsFaulted) { Plugin.Log.LogError($"Painting '{done.P.name}' failed: {done.Work.Exception?.InnerException}"); cache[done.P.name] = factory; return; }
            var t0 = Time.realtimeSinceStartup;
            var (bc, mk) = done.Work.Result;
            var m = new Material(factory) { name = "Robot_" + done.P.name };
            var gameShader = Shader.Find(factory.shader.name);
            if (gameShader != null) m.shader = gameShader;
            // RGB without alpha compresses to DXT1: about 0.7 MB on the graphics card instead of 5 MB
            var bt = new Texture2D(w, h, TextureFormat.RGB24, true, false) { name = "Robot_BaseColor_" + done.P.name };
            bt.SetPixels32(bc); bt.Apply(true, false); bt.Compress(false); bt.Apply(false, true);
            m.SetTexture("_BaseColorMap", bt);
            if (mk != null)
            {
                var mt = new Texture2D(w, h, TextureFormat.RGBA32, true, true) { name = "Robot_MaskMap_" + done.P.name };
                mt.SetPixels32(mk); mt.Apply(true, false); mt.Compress(false); mt.Apply(false, true);
                m.SetTexture("_MaskMap", mt);
            }
            cache[done.P.name] = m;
            Plugin.Log.LogInfo($"Robot colour '{done.P.name}' ready (upload {(Time.realtimeSinceStartup - t0) * 1000f:0} ms)");
        }

        // ---------------- colours players and other mods add (see README: "Making your own robot colours") ----------------
        /// <summary>Colour lists: BepInEx/config/CompanyRnD/colours.json, and any CompanyRnD.colours.json shipped in a
        /// plugin folder. Hand-painted textures: PNGs in BepInEx/config/CompanyRnD/colours/ (the file name is the colour name).</summary>
        static void AddPlayerColours()
        {
            var dir = System.IO.Path.Combine(BepInEx.Paths.ConfigPath, "CompanyRnD");
            var jsons = new List<string>();
            var own = System.IO.Path.Combine(dir, "colours.json");
            if (System.IO.File.Exists(own)) jsons.Add(own);
            try { jsons.AddRange(System.IO.Directory.GetFiles(BepInEx.Paths.PluginPath, "CompanyRnD.colours.json", System.IO.SearchOption.AllDirectories)); } catch { /* a plugin folder that can't be read: only its extra colours are missed */ }
            foreach (var f in jsons)
            {
                try
                {
                    var extra = JsonConvert.DeserializeObject<List<Palette>>(System.IO.File.ReadAllText(f)) ?? new List<Palette>();
                    int n = 0;
                    foreach (var p in extra)
                    {
                        if (string.IsNullOrWhiteSpace(p.name) || p.texture != null) continue;
                        if (!Valid(p.body) || !Valid(p.accent) || !Valid(p.metal)) { Plugin.Log.LogWarning($"Colour '{p.name}' in {f} has a colour I can't read; skipped."); continue; }
                        p.name = p.name.Trim().ToLowerInvariant();
                        list.RemoveAll(x => x.name == p.name); list.Add(p); n++;
                    }
                    Plugin.Log.LogInfo($"Added {n} robot colours from {f}");
                }
                catch (Exception e) { Plugin.Log.LogWarning($"Couldn't read robot colours from {f}: {e.Message}"); }
            }
            var pngDir = System.IO.Path.Combine(dir, "colours");
            if (System.IO.Directory.Exists(pngDir))
                foreach (var png in System.IO.Directory.GetFiles(pngDir, "*.png"))
                {
                    var name = System.IO.Path.GetFileNameWithoutExtension(png).Trim().ToLowerInvariant();
                    list.RemoveAll(x => x.name == name);
                    list.Add(new Palette { name = name, texture = png });
                    Plugin.Log.LogInfo($"Added hand-painted robot colour '{name}'");
                }
        }

        static bool Valid(string hx) =>
            hx == null || hx == "RAINBOW" || (hx.StartsWith("DARK:") && float.TryParse(hx.Substring(5), NumberStyles.Float, CultureInfo.InvariantCulture, out _))
            || (hx.StartsWith("#") && hx.Length == 7 && int.TryParse(hx.Substring(1), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out _));

        /// <summary>A hand-painted colour: the PNG is the robot's whole base-colour texture.</summary>
        static Material HandPainted(Palette p)
        {
            var m = new Material(factory) { name = "Robot_" + p.name };
            var gameShader = Shader.Find(factory.shader.name);
            if (gameShader != null) m.shader = gameShader;
            try
            {
                var t = new Texture2D(2, 2, TextureFormat.RGB24, true, false) { name = "Robot_BaseColor_" + p.name };
                if (!ImageConversion.LoadImage(t, System.IO.File.ReadAllBytes(p.texture), false)) throw new Exception("not a readable PNG");
                if (t.width != w || t.height != h) Plugin.Log.LogWarning($"'{p.name}' is {t.width}x{t.height}; the template is {w}x{h}. It will still work if it's the same layout.");
                t.Compress(false); t.Apply(true, true);
                m.SetTexture("_BaseColorMap", t);
            }
            catch (Exception e) { Plugin.Log.LogError($"Couldn't load hand-painted colour '{p.name}': {e.Message}"); return factory; }
            return m;
        }

        /// <summary>Points colours painted before the shader fix at the game's own shader.</summary>
        public static void FixPaintedShaders()
        {
            foreach (var m in cache.Values)
            {
                if (m == null || m == factory) continue;
                var game = Shader.Find(m.shader.name);
                if (game != null && m.shader != game) { m.shader = game; Plugin.Log.LogInfo($"Fixed shader on early-painted {m.name}"); }
            }
        }

        /// <summary>Frees every painted colour (they're only needed while robots are on screen at the Company).
        /// Called when leaving the Company; colours are repainted next time they're needed.</summary>
        public static void ReleaseAll()
        {
            int n = 0;
            foreach (var kv in cache.ToList())
            {
                if (kv.Value == factory) continue;
                var bt = kv.Value.GetTexture("_BaseColorMap"); var mt = kv.Value.GetTexture("_MaskMap");
                if (bt != null && bt != factory.GetTexture("_BaseColorMap")) UnityEngine.Object.Destroy(bt);
                if (mt != null && mt != factory.GetTexture("_MaskMap")) UnityEngine.Object.Destroy(mt);
                UnityEngine.Object.Destroy(kv.Value);
                cache.Remove(kv.Key); n++;
            }
            jobs.Clear();
            DropPixels();
            if (n > 0) Plugin.Log.LogInfo($"Released {n} painted robot colours");
        }

        // ---------------- background work: plain arrays and maths only (no Unity objects) ----------------
        static (float r, float g, float b) Hex(string hx)
        {
            var s = hx.TrimStart('#');
            return (int.Parse(s.Substring(0, 2), NumberStyles.HexNumber) / 255f,
                    int.Parse(s.Substring(2, 2), NumberStyles.HexNumber) / 255f,
                    int.Parse(s.Substring(4, 2), NumberStyles.HexNumber) / 255f);
        }

        static (float r, float g, float b) Hsv(float hue, float s, float v)
        {
            float h6 = hue * 6f; int i = (int)Math.Floor(h6) % 6; float f = h6 - (float)Math.Floor(h6);
            float p = v * (1 - s), q = v * (1 - s * f), t = v * (1 - s * (1 - f));
            switch (i) { case 0: return (v, t, p); case 1: return (q, v, p); case 2: return (p, v, t); case 3: return (p, q, v); case 4: return (t, p, v); default: return (v, p, q); }
        }

        static float Clamp01(float x) => x < 0 ? 0 : x > 1 ? 1 : x;

        static Color32[] PaintBase(Palette p, Color32[] basePx, Color32[] paintPx)
        {
            var groups = new[] { (hx: p.body, rf: refs["body"]), (hx: p.accent, rf: refs["accent"]), (hx: p.metal, rf: refs["metal"]) };
            var fixedCol = groups.Select(g => g.hx != null && g.hx.StartsWith("#") ? Hex(g.hx) : (0f, 0f, 0f)).ToArray();
            var outPx = new Color32[basePx.Length];
            for (int i = 0; i < basePx.Length; i++)
            {
                var b = basePx[i];
                float r0 = b.r / 255f, g0 = b.g / 255f, b0 = b.b / 255f;
                float L = 0.2126f * r0 + 0.7152f * g0 + 0.0722f * b0;
                float r = r0, g = g0, bl = b0;
                var pm = paintPx[i];
                for (int gi = 0; gi < 3; gi++)
                {
                    var gr = groups[gi];
                    if (gr.hx == null) continue;
                    float wt = (gi == 0 ? pm.r : gi == 1 ? pm.g : pm.b) / 255f;
                    if (wt <= 0f) continue;
                    float nr, ng, nb;
                    if (gr.hx.StartsWith("DARK:"))
                    {
                        // an overlay: desaturate and darken the original, keeping its shading and wear
                        float k = float.Parse(gr.hx.Substring(5), CultureInfo.InvariantCulture);
                        nr = (L * 0.85f + r0 * 0.15f) * k; ng = (L * 0.85f + g0 * 0.15f) * k; nb = (L * 0.85f + b0 * 0.15f) * k;
                    }
                    else
                    {
                        (float r, float g, float b) tgt;
                        if (gr.hx == "RAINBOW")
                        {
                            int x = i % w, yTop = h - 1 - i / w; // the previews count rows from the top
                            tgt = Hsv((x + yTop) / (float)(w + h) * 2f % 1f, 0.85f, 1f);
                        }
                        else tgt = fixedCol[gi];
                        float rel = (float)Math.Sqrt(L / Math.Max(gr.rf, 1e-3f));
                        rel = rel < 0.6f ? 0.6f : rel > 1.35f ? 1.35f : rel;
                        nr = tgt.r * rel; ng = tgt.g * rel; nb = tgt.b * rel;
                    }
                    r = r * (1 - wt) + Clamp01(nr) * wt;
                    g = g * (1 - wt) + Clamp01(ng) * wt;
                    bl = bl * (1 - wt) + Clamp01(nb) * wt;
                }
                outPx[i] = new Color32((byte)(r * 255f + 0.5f), (byte)(g * 255f + 0.5f), (byte)(bl * 255f + 0.5f), 255);
            }
            return outPx;
        }

        /// <summary>Metal palettes (gold, chrome...) get their own metal shine.</summary>
        static Color32[] PaintMask(float metallic, Color32[] maskPx, Color32[] paintPx)
        {
            var outPx = new Color32[maskPx.Length];
            for (int i = 0; i < maskPx.Length; i++)
            {
                var m = maskPx[i]; float wt = paintPx[i].b / 255f;
                float met = m.r / 255f * (1 - wt) + metallic * wt;
                float sm = m.a / 255f; sm = sm * (1 - wt) + Math.Max(sm, 0.55f) * wt;
                outPx[i] = new Color32((byte)(met * 255f + 0.5f), m.g, m.b, (byte)(sm * 255f + 0.5f));
            }
            return outPx;
        }
    }
}
