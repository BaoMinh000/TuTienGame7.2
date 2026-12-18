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
        void BuildAll()
        {
            s = settings; mu = s.metersPerUnit; vs = s.verticalScale;
            mats.Clear();
            var md = LoadMap();
            int res = md.res, nl = md.layers.Length;
            float w = md.world_w * mu, l = md.world_l * mu;
            float height = (md.hmax - md.hmin) * vs;

            DestroyByName(TerrainName);
            DestroyByName(ObjectsName);

            // heightmap: file hàng 0 = Bắc; Unity z=0 = Nam => lật
            byte[] raw = File.ReadAllBytes(Path.Combine(s.folder, "heightmap.raw"));
            var h = new float[res, res];
            for (int z = 0; z < res; z++)
            {
                int row = res - 1 - z;
                for (int x = 0; x < res; x++)
                {
                    int i = (row * res + x) * 2;
                    h[z, x] = (raw[i] | (raw[i + 1] << 8)) / 65535f;
                }
            }

            EnsureFolder(s.folder + "/Layers");
            EnsureFolder(s.folder + "/Materials");
            string tdPath = s.folder + "/IslandTerrainData.asset";
            AssetDatabase.DeleteAsset(tdPath);
            var td = new TerrainData();
            AssetDatabase.CreateAsset(td, tdPath);
            td.heightmapResolution = res;
            td.alphamapResolution = s.alphamapRes;
            td.size = new Vector3(w, height, l);
            td.SetHeights(0, 0, h);

            var layers = new TerrainLayer[nl];
            for (int i = 0; i < nl; i++) layers[i] = MakeLayer(md.layers[i]);
            td.terrainLayers = layers;

            byte[] sp = File.ReadAllBytes(Path.Combine(s.folder, "splat.raw"));
            int ar = s.alphamapRes;
            var a = new float[ar, ar, nl];
            for (int az = 0; az < ar; az++)
            {
                int row = res - 1 - Mathf.RoundToInt(az * (res - 1f) / (ar - 1f));
                for (int ax = 0; ax < ar; ax++)
                {
                    int sx = Mathf.RoundToInt(ax * (res - 1f) / (ar - 1f));
                    int b = (row * res + sx) * nl;
                    float sum = 0;
                    for (int k = 0; k < nl; k++) sum += sp[b + k];
                    if (sum < 1f) sum = 1f;
                    for (int k = 0; k < nl; k++) a[az, ax, k] = sp[b + k] / sum;
                }
            }
            td.SetAlphamaps(0, 0, a);

            GameObject tgo = Terrain.CreateTerrainGameObject(td);
            tgo.name = TerrainName;
            // gốc Blender (0,0) trùng gốc Unity; mực nước y = 0
            tgo.transform.position = new Vector3(-w / 2f, md.hmin * vs, -l / 2f);

            BuildObjects(md, tgo.GetComponent<Terrain>());
            AssetDatabase.SaveAssets();
            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
            Selection.activeGameObject = tgo;
            Debug.Log($"Island Map: dựng xong. Terrain {w:F0} x {l:F0} m, cao {height:F0} m, mực nước y=0.");
        }

        void RebuildObjectsOnly()
        {
            s = settings;
            mats.Clear();
            var tgo = GameObject.Find(TerrainName);
            if (tgo == null)
            {
                EditorUtility.DisplayDialog("Island Map", "Chưa có Terrain 'IslandTerrain' trong scene. Hãy bấm 'Dựng lại TẤT CẢ' trước.", "OK");
                return;
            }
            var terrain = tgo.GetComponent<Terrain>();
            var md = LoadMap();
            // lấy tỉ lệ từ Terrain đang có để khớp với địa hình đã dựng
            mu = terrain.terrainData.size.x / md.world_w;
            vs = terrain.terrainData.size.y / (md.hmax - md.hmin);
            EnsureFolder(s.folder + "/Materials");
            BuildObjects(md, terrain);
            AssetDatabase.SaveAssets();
            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
            Debug.Log("Island Map: đã dựng lại vật thể (giữ nguyên Terrain).");
        }

        void BuildObjects(MapData md, Terrain terrain)
        {
            DestroyByName(ObjectsName);
            Random.InitState(s.randomSeed);
            var root = new GameObject(ObjectsName);
            BuildSea(root.transform, md.world_w * mu, md.world_l * mu);
            BuildRivers(md, root.transform);

            var groups = new Dictionary<string, Transform>();
            bool clusterPrefab = s.archipelago.prefab != null;
            if (clusterPrefab) PlaceCluster(md, root.transform);
            foreach (var o in md.objects)
            {
                if (clusterPrefab && o.type == "rock") continue;   // đã có cả cụm
                PlaceObject(o, root.transform, groups, terrain);
            }
        }
    }
}
