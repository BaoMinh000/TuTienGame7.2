using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace IslandMap
{
    public partial class IslandMapImporter
    {
        // ------------------------------------------------------------------ layer / material
        TerrainLayer MakeLayer(string name)
        {
            Color c;
            switch (name)
            {
                case "snow": c = new Color(0.95f, 0.97f, 1f); break;
                case "sand": c = new Color(0.88f, 0.63f, 0.29f); break;
                case "redrock": c = new Color(0.76f, 0.32f, 0.12f); break;
                case "grass": c = new Color(0.5f, 0.78f, 0.3f); break;
                default: c = new Color(0.55f, 0.57f, 0.58f); break;
            }
            string lp = $"{s.folder}/Layers/{name}.terrainlayer";
            // nếu bạn đã thay texture cho layer này thì giữ nguyên, không ghi đè
            var existing = AssetDatabase.LoadAssetAtPath<TerrainLayer>(lp);
            if (existing != null) return existing;

            const int S = 128;
            var tex = new Texture2D(S, S, TextureFormat.RGB24, false);
            for (int y = 0; y < S; y++)
                for (int x = 0; x < S; x++)
                {
                    float n = 0.9f + 0.07f * Mathf.Sin(x * Mathf.PI * 2f / S * 3f) * Mathf.Sin(y * Mathf.PI * 2f / S * 2f)
                              + Random.Range(-0.04f, 0.04f);
                    tex.SetPixel(x, y, new Color(c.r * n, c.g * n, c.b * n, 1f));
                }
            string texPath = $"{s.folder}/Layers/{name}.png";
            File.WriteAllBytes(texPath, tex.EncodeToPNG());
            DestroyImmediate(tex);
            AssetDatabase.ImportAsset(texPath);
            var layer = new TerrainLayer
            {
                diffuseTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(texPath),
                tileSize = new Vector2(30, 30)
            };
            AssetDatabase.CreateAsset(layer, lp);
            return layer;
        }

        Material Mat(string name, Color c, float smooth)
        {
            Material cached;
            if (mats.TryGetValue(name, out cached) && cached != null) return cached;
            string p = $"{s.folder}/Materials/{name}.mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(p);     // dùng lại, giữ chỉnh sửa của bạn
            if (m == null)
            {
                Shader sh = Shader.Find("Universal Render Pipeline/Lit");
                if (sh == null) sh = Shader.Find("HDRP/Lit");
                if (sh == null) sh = Shader.Find("Standard");
                m = new Material(sh) { name = name };
                if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", c);
                if (m.HasProperty("_Color")) m.SetColor("_Color", c);
                if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", smooth);
                if (m.HasProperty("_Glossiness")) m.SetFloat("_Glossiness", smooth);
                AssetDatabase.CreateAsset(m, p);
            }
            mats[name] = m;
            return m;
        }

        static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            string parent = Path.GetDirectoryName(path).Replace('\\', '/');
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
        }
    }
}
