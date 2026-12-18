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
        // ------------------------------------------------------------------ quần đảo (cả cụm)
        void PlaceCluster(MapData md, Transform parent)
        {
            var c = s.archipelago;
            // khung cụm = hình chữ nhật bao quanh các khối đá quần đảo trong map.json
            float minX = float.MaxValue, maxX = float.MinValue, minY = float.MaxValue, maxY = float.MinValue;
            int n = 0;
            foreach (var o in md.objects)
            {
                if (o.type != "rock") continue;
                minX = Mathf.Min(minX, o.x - o.sx); maxX = Mathf.Max(maxX, o.x + o.sx);
                minY = Mathf.Min(minY, o.y - o.sx); maxY = Mathf.Max(maxY, o.y + o.sx);
                n++;
            }
            if (n == 0) { Debug.LogWarning("Island Map: map.json không có khối quần đảo."); return; }
            minX -= c.padding; maxX += c.padding; minY -= c.padding; maxY += c.padding;

            float cx = (minX + maxX) * 0.5f * mu, cz = (minY + maxY) * 0.5f * mu;
            float tw = (maxX - minX) * mu, tl = (maxY - minY) * mu;

            var go = (GameObject)PrefabUtility.InstantiatePrefab(c.prefab);
            go.name = "Archipelago";
            go.transform.SetParent(parent);
            go.transform.position = Vector3.zero;
            go.transform.rotation = Quaternion.Euler(0, c.yaw, 0);

            Bounds b = GetBounds(go);
            float kx = b.size.x > 1e-4f ? tw / b.size.x : 1f;
            float kz = b.size.z > 1e-4f ? tl / b.size.z : 1f;
            Vector3 k = Vector3.one;
            switch (c.fit)
            {
                case ClusterFit.FitWidth: k = Vector3.one * kx; break;
                case ClusterFit.FitLength: k = Vector3.one * kz; break;
                case ClusterFit.FitBoth: k = Vector3.one * Mathf.Min(kx, kz); break;
                case ClusterFit.Stretch: k = new Vector3(kx, (kx + kz) * 0.5f, kz); break;
            }
            go.transform.localScale = Vector3.Scale(go.transform.localScale, k * c.scale);

            b = GetBounds(go);
            float dy = c.bottomAtSea ? (-c.seaDepth + c.offset.y - b.min.y) : c.offset.y;
            go.transform.position += new Vector3(cx + c.offset.x - b.center.x, dy, cz + c.offset.z - b.center.z);

            Debug.Log($"Island Map: quần đảo — khung {tw:F0} x {tl:F0} m, scale cuối {go.transform.localScale}.");
        }

        // ------------------------------------------------------------------ vật thể
        ObjectSetting CfgFor(string type)
        {
            switch (type)
            {
                case "city": return s.city;
                case "fort": return s.fort;
                case "tree": return s.tree;
                case "rock": return s.rock;
                case "islet": return s.islet;
                case "boat": return s.boat;
                case "crystal":
                case "diamond": return s.crystal;
                case "pier": return s.pier;
                default: return null;
            }
        }

        float GroundY(Terrain t, float wx, float wz)
        {
            return t.SampleHeight(new Vector3(wx, 0, wz)) + t.transform.position.y;
        }

        void PlaceObject(MapObj o, Transform parent, Dictionary<string, Transform> groups, Terrain terrain)
        {
            float wx = o.x * mu, wz = o.y * mu;
            float gy = LandTypes.Contains(o.type) ? GroundY(terrain, wx, wz) : 0f;   // đất: theo Terrain, biển: y = 0
            var cfg = CfgFor(o.type);

            GameObject go = (cfg != null && cfg.prefab != null)
                ? PlacePrefab(cfg, o, wx, gy, wz)
                : PlacePlaceholder(o, wx, gy, wz);
            if (go == null) return;
            go.name = o.name;

            Transform grp;
            if (!groups.TryGetValue(o.type, out grp))
            {
                grp = new GameObject(o.type + "s").transform;
                grp.SetParent(parent);
                groups[o.type] = grp;
            }
            go.transform.SetParent(grp);
        }

        GameObject PlacePrefab(ObjectSetting cfg, MapObj o, float wx, float gy, float wz)
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(cfg.prefab);
            go.transform.position = Vector3.zero;
            go.transform.rotation = Quaternion.Euler(0, cfg.randomYaw ? Random.Range(0f, 360f) : cfg.yaw, 0);

            float k = Random.Range(Mathf.Min(cfg.scaleMin, cfg.scaleMax), Mathf.Max(cfg.scaleMin, cfg.scaleMax));
            Bounds b = GetBounds(go);
            if (cfg.fit == FitMode.ToRadius && o.sx > 0f)
            {
                float cur = Mathf.Max(b.size.x, b.size.z);
                if (cur > 1e-4f) k *= (2f * o.sx * mu) / cur;
            }
            else if (cfg.fit == FitMode.ToFootprint && o.sx > 0f && o.sy > 0f && b.size.x > 1e-4f && b.size.z > 1e-4f)
            {
                k *= Mathf.Min(o.sx * mu / b.size.x, o.sy * mu / b.size.z);
            }
            go.transform.localScale *= k;

            b = GetBounds(go);
            float dy = cfg.alignBottom ? (gy + cfg.yOffset - b.min.y)
                                       : (gy + cfg.yOffset - go.transform.position.y);
            go.transform.position += new Vector3(wx - b.center.x, dy, wz - b.center.z);
            return go;
        }

        GameObject PlacePlaceholder(MapObj o, float wx, float gy, float wz)
        {
            PrimitiveType prim = PrimitiveType.Cube;
            Vector3 scale = Vector3.one;
            Color col = Color.gray;
            float lift = 0f;
            bool randYaw = false;
            switch (o.type)
            {
                case "city":
                    scale = new Vector3(o.sx * mu, 10f, o.sy * mu); col = new Color(0.85f, 0.72f, 0.48f); lift = 5f; break;
                case "fort":
                    scale = new Vector3(o.sx * mu, 20f, o.sy * mu); col = new Color(0.78f, 0.13f, 0.1f); lift = 10f; break;
                case "pier":
                    scale = new Vector3(o.sx * mu, 2f, o.sy * mu); col = new Color(0.48f, 0.32f, 0.19f); lift = 1f; break;
                case "tree":
                    prim = PrimitiveType.Sphere; scale = Vector3.one * o.sx * mu * 2f;
                    col = new Color(0.45f, 0.56f, 0.45f); lift = o.sx * mu * 0.5f; randYaw = true; break;
                case "rock":
                    prim = PrimitiveType.Sphere;
                    scale = new Vector3(o.sx * mu * 2f, o.sx * mu * 1.2f, o.sx * mu * 2f);
                    col = new Color(0.42f, 0.48f, 0.43f); lift = o.sx * mu * 0.3f; randYaw = true; break;
                case "islet":
                    prim = PrimitiveType.Sphere;
                    scale = new Vector3(o.sx * mu * 2f, o.sx * mu * 0.7f, o.sx * mu * 2f);
                    col = new Color(0.37f, 0.66f, 0.23f); randYaw = true; break;
                case "boat":
                    scale = new Vector3(6f, 4f, 14f); col = new Color(0.95f, 0.95f, 0.95f); lift = 2f; randYaw = true; break;
                case "crystal":
                case "diamond":
                    prim = PrimitiveType.Capsule; scale = new Vector3(8f, 18f, 8f);
                    col = o.name == "CrystalPurple" ? new Color(0.6f, 0.42f, 1f)
                        : o.type == "diamond" ? new Color(0.36f, 0.78f, 1f) : new Color(0.23f, 0.63f, 1f);
                    lift = 18f; break;
                case "lake":
                case "oasis":
                    prim = PrimitiveType.Cylinder; scale = new Vector3(o.sx * mu * 2f, 0.3f, o.sy * mu * 2f);
                    col = new Color(0.18f, 0.7f, 0.9f); lift = 0.4f; break;
                default:
                    return null;
            }
            var go = GameObject.CreatePrimitive(prim);
            go.transform.position = new Vector3(wx, gy + lift, wz);
            go.transform.localScale = scale;
            bool water = o.type == "lake" || o.type == "oasis";
            go.GetComponent<Renderer>().sharedMaterial = water
                ? Mat("Water", col, 0.9f)
                : Mat("Obj_" + o.type + (o.name == "CrystalPurple" ? "P" : ""), col, 0.3f);
            if (randYaw) go.transform.rotation = Quaternion.Euler(0, Random.Range(0f, 360f), 0);
            return go;
        }

        static Bounds GetBounds(GameObject go)
        {
            var rs = go.GetComponentsInChildren<Renderer>();
            if (rs.Length == 0) return new Bounds(go.transform.position, Vector3.zero);
            Bounds b = rs[0].bounds;
            for (int i = 1; i < rs.Length; i++) b.Encapsulate(rs[i].bounds);
            return b;
        }
    }
}
