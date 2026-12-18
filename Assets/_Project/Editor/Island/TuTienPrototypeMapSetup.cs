using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TuTien.EditorTools
{
    /// <summary>
    /// Cài đặt Prototype_Scene (hoặc scene bất kỳ có WorldBootstrap) dùng map đảo:
    ///  - lưu IslandObjects thành prefab, gán prefab Terrain + Objects vào WorldBootstrap,
    ///  - ghi vị trí Terrain, gán colormap cho minimap,
    ///  - tắt cube Ground tạm,
    ///  - bật chế độ "luôn dựng map từ prefab khi Play".
    /// Chạy lại được nhiều lần (mỗi lần dựng lại vật thể bằng IslandMapImporter thì chạy lại để cập nhật prefab IslandObjects).
    /// </summary>
    public static class TuTienPrototypeMapSetup
    {
        [MenuItem("Tu Tien/Island/5. Cài đặt Prototype_Scene dùng map (prefab + tắt Ground + colormap)")]
        public static void Setup()
        {
            var scene = SceneManager.GetActiveScene();
            var boot = Object.FindFirstObjectByType<WorldBootstrap>();
            if (boot == null)
            {
                EditorUtility.DisplayDialog("Thiếu WorldBootstrap", "Hãy mở Prototype_Scene (scene có object WorldBootstrap) rồi chạy lại.", "OK");
                return;
            }

            var log = new StringBuilder("[Island] Cài đặt map cho scene '" + scene.name + "':\n");
            var so = new SerializedObject(boot);

            // 1) prefab Terrain
            var terrainGo = GameObject.Find("IslandTerrain");
            var terrainPrefab = FindTerrainPrefab(terrainGo);
            if (terrainPrefab != null)
            {
                so.FindProperty("mapTerrainPrefab").objectReferenceValue = terrainPrefab;
                log.AppendLine("• Prefab Terrain: " + AssetDatabase.GetAssetPath(terrainPrefab));
            }
            else log.AppendLine("• CẢNH BÁO: không tìm thấy prefab Terrain (IslandMap/Prefab/Terrain.prefab) - kéo tay vào WorldBootstrap > Map Terrain Prefab.");

            // 2) vị trí terrain
            if (terrainGo != null)
            {
                so.FindProperty("mapTerrainPosition").vector3Value = terrainGo.transform.position;
                log.AppendLine("• Vị trí Terrain: " + terrainGo.transform.position);
            }

            // 3) prefab IslandObjects (lưu từ scene; nếu scene không có thì dùng file đã lưu trước đó)
            string dir = terrainPrefab != null ? System.IO.Path.GetDirectoryName(AssetDatabase.GetAssetPath(terrainPrefab)).Replace('\\', '/') : null;
            if (dir == null) dir = FindIslandMapPrefabDir();
            var objectsGo = GameObject.Find("IslandObjects");
            GameObject objectsPrefab = null;
            if (dir != null)
            {
                string objPath = dir + "/IslandObjects.prefab";
                if (objectsGo != null)
                {
                    objectsPrefab = PrefabUtility.SaveAsPrefabAsset(objectsGo, objPath);
                    log.AppendLine("• Đã lưu IslandObjects thành prefab: " + objPath);
                }
                else
                {
                    objectsPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(objPath);
                    log.AppendLine(objectsPrefab != null ? "• Dùng prefab IslandObjects đã có: " + objPath : "• CẢNH BÁO: scene không có IslandObjects và chưa có prefab.");
                }
            }
            if (objectsPrefab != null) so.FindProperty("mapObjectsPrefab").objectReferenceValue = objectsPrefab;

            // 4) colormap cho minimap
            var cm = FindColormap();
            if (cm != null) { so.FindProperty("mapColormap").objectReferenceValue = cm; log.AppendLine("• Colormap: " + AssetDatabase.GetAssetPath(cm)); }

            // 5) luôn dựng từ prefab khi Play
            if (terrainPrefab != null && objectsPrefab != null)
            {
                so.FindProperty("mapFromPrefab").boolValue = true;
                log.AppendLine("• Bật 'Map From Prefab': mỗi lần Play sẽ tự dựng lại map từ prefab.");
            }
            so.ApplyModifiedProperties();

            // 6) tắt Ground tạm (kể cả khi đang ẩn: bảo đảm không bật lại)
            foreach (var root in scene.GetRootGameObjects())
                if (root.name == "Ground" && root.activeSelf) { root.SetActive(false); log.AppendLine("• Đã tắt cube Ground."); }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            Debug.Log(log.ToString());
            EditorUtility.DisplayDialog("Xong", log.ToString(), "OK");
        }

        static GameObject FindTerrainPrefab(GameObject sceneTerrain)
        {
            if (sceneTerrain != null)
            {
                var src = PrefabUtility.GetCorrespondingObjectFromOriginalSource(sceneTerrain);
                if (src != null) return src;
            }
            foreach (var g in AssetDatabase.FindAssets("Terrain t:Prefab"))
            {
                string p = AssetDatabase.GUIDToAssetPath(g);
                if (p.Contains("IslandMap") && System.IO.Path.GetFileNameWithoutExtension(p) == "Terrain")
                    return AssetDatabase.LoadAssetAtPath<GameObject>(p);
            }
            return null;
        }

        static string FindIslandMapPrefabDir()
        {
            foreach (var g in AssetDatabase.FindAssets("t:Prefab"))
            {
                string p = AssetDatabase.GUIDToAssetPath(g);
                if (p.Contains("IslandMap/Prefab")) return System.IO.Path.GetDirectoryName(p).Replace('\\', '/');
            }
            return null;
        }

        static Texture2D FindColormap()
        {
            foreach (var g in AssetDatabase.FindAssets("colormap t:Texture2D"))
            {
                string p = AssetDatabase.GUIDToAssetPath(g);
                if (p.Contains("IslandMap")) return AssetDatabase.LoadAssetAtPath<Texture2D>(p);
            }
            return null;
        }
    }
}
