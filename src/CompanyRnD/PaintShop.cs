using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using UnityEngine;

namespace CompanyRnD
{
    /// <summary>Paints robot colours in game, the first time each is needed, from the factory texture, a
    /// paint-area map (R = panels, G = trim, B = metal) and the colour list. Same maths as
    /// tools/robot_palettes.py, so colours match the previews. Keeps the mod small however many colours exist.</summary>
    internal static class PaintShop
    {
#pragma warning disable CS0649 // filled from JSON
        internal class Palette { public string name, body, accent, metal; public double? metallic; }
#pragma warning restore CS0649

        static Material factory;
        static Color32[] basePx, paintPx, maskPx;
        static int w, h;
        static Dictionary<string, float> refs;
        static List<Palette> list = new List<Palette>();
        static readonly Dictionary<string, Material> cache = new Dictionary<string, Material>();

        public static IReadOnlyList<Palette> All => list;

        public static void Load(AssetBundle bundle)
        {
            if (bundle == null) return;
            factory = bundle.LoadAsset<Material>("Robot_factory");
            var pal = bundle.LoadAsset<TextAsset>("palettes");
            var rf = bundle.LoadAsset<TextAsset>("paint_refs");
            var bt = bundle.LoadAsset<Texture2D>("Robot_BaseColor_factory");
            var pt = bundle.LoadAsset<Texture2D>("Robot_PaintMask");
            var mt = bundle.LoadAsset<Texture2D>("Robot_MaskMap");
            if (factory == null || pal == null || rf == null || bt == null || pt == null || mt == null)
            { Plugin.Log.LogWarning("Robot paint data missing from the bundle; robots stay in factory colours."); return; }
            list = JsonConvert.DeserializeObject<List<Palette>>(pal.text) ?? new List<Palette>();
            refs = JsonConvert.DeserializeObject<Dictionary<string, float>>(rf.text);
            w = bt.width; h = bt.height;
            basePx = bt.GetPixels32(); paintPx = pt.GetPixels32(); maskPx = mt.GetPixels32();
            cache["factory"] = factory;
            Plugin.Log.LogInfo($"Robot paint shop ready: {list.Count} colours");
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
            if (n > 0) Plugin.Log.LogInfo($"Released {n} painted robot colours");
        }

        /// <summary>The material for a colour, painting it now if it hasn't been yet.</summary>
        public static Material Get(string name)
        {
            if (factory == null) return null;
            if (string.IsNullOrEmpty(name)) name = "factory";
            if (cache.TryGetValue(name, out var m)) return m;
            var p = list.FirstOrDefault(x => x.name == name);
            if (p == null) return factory;
            var t0 = Time.realtimeSinceStartup;
            m = new Material(factory) { name = "Robot_" + name };
            m.SetTexture("_BaseColorMap", PaintBase(p));
            if (p.metallic != null && p.metal != null) m.SetTexture("_MaskMap", PaintMask((float)p.metallic.Value));
            cache[name] = m;
            Plugin.Log.LogInfo($"Painted robot colour '{name}' in {(Time.realtimeSinceStartup - t0) * 1000f:0} ms");
            return m;
        }

        static Texture2D PaintBase(Palette p)
        {
            var groups = new[] { (ch: 0, hx: p.body, rf: refs["body"]), (ch: 1, hx: p.accent, rf: refs["accent"]), (ch: 2, hx: p.metal, rf: refs["metal"]) };
            var outPx = new Color32[basePx.Length];
            for (int i = 0; i < basePx.Length; i++)
            {
                var b = basePx[i];
                float r0 = b.r / 255f, g0 = b.g / 255f, b0 = b.b / 255f;
                float L = 0.2126f * r0 + 0.7152f * g0 + 0.0722f * b0;
                float r = r0, g = g0, bl = b0;
                var pm = paintPx[i];
                foreach (var gr in groups)
                {
                    if (gr.hx == null) continue;
                    float wt = (gr.ch == 0 ? pm.r : gr.ch == 1 ? pm.g : pm.b) / 255f;
                    if (wt <= 0f) continue;
                    float nr, ng, nb;
                    if (gr.hx.StartsWith("DARK:"))
                    {
                        // an overlay: desaturate and darken the original, keeping its shading and wear
                        float k = float.Parse(gr.hx.Substring(5), System.Globalization.CultureInfo.InvariantCulture);
                        nr = (L * 0.85f + r0 * 0.15f) * k; ng = (L * 0.85f + g0 * 0.15f) * k; nb = (L * 0.85f + b0 * 0.15f) * k;
                    }
                    else
                    {
                        Color tgt;
                        if (gr.hx == "RAINBOW")
                        {
                            int x = i % w, yTop = h - 1 - i / w; // the previews count rows from the top
                            tgt = Color.HSVToRGB((x + yTop) / (float)(w + h) * 2f % 1f, 0.85f, 1f);
                        }
                        else ColorUtility.TryParseHtmlString(gr.hx, out tgt);
                        float rel = Mathf.Clamp(Mathf.Sqrt(L / Mathf.Max(gr.rf, 1e-3f)), 0.6f, 1.35f);
                        nr = tgt.r * rel; ng = tgt.g * rel; nb = tgt.b * rel;
                    }
                    r = r * (1 - wt) + Mathf.Clamp01(nr) * wt;
                    g = g * (1 - wt) + Mathf.Clamp01(ng) * wt;
                    bl = bl * (1 - wt) + Mathf.Clamp01(nb) * wt;
                }
                outPx[i] = new Color32((byte)(r * 255f + 0.5f), (byte)(g * 255f + 0.5f), (byte)(bl * 255f + 0.5f), 255);
            }
            // RGB without alpha compresses to DXT1: about 0.7 MB on the graphics card instead of 5 MB
            var t = new Texture2D(w, h, TextureFormat.RGB24, true, false) { name = "Robot_BaseColor_" + p.name };
            t.SetPixels32(outPx); t.Apply(true, false);
            t.Compress(false); t.Apply(false, true);
            return t;
        }

        /// <summary>Metal palettes (gold, chrome...) get their own metal shine.</summary>
        static Texture2D PaintMask(float metallic)
        {
            var outPx = new Color32[maskPx.Length];
            for (int i = 0; i < maskPx.Length; i++)
            {
                var m = maskPx[i]; float wt = paintPx[i].b / 255f;
                float met = m.r / 255f * (1 - wt) + metallic * wt;
                float sm = m.a / 255f; sm = sm * (1 - wt) + Mathf.Max(sm, 0.55f) * wt;
                outPx[i] = new Color32((byte)(met * 255f + 0.5f), m.g, m.b, (byte)(sm * 255f + 0.5f));
            }
            var t = new Texture2D(w, h, TextureFormat.RGBA32, true, true) { name = "Robot_MaskMap_custom" };
            t.SetPixels32(outPx); t.Apply(true, false);
            t.Compress(false); t.Apply(false, true);
            return t;
        }
    }
}
