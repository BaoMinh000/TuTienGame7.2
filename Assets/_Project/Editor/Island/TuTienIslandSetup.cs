using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TuTien.EditorTools
{
    /// <summary>
    /// Menu "Tu Tien > Island": gắn gameplay vào Map.unity và tạo scene Bí Cảnh (Additive).
    /// Chỉ THÊM phần còn thiếu, không xoá gì trong Map.unity.
    /// </summary>
    public static class TuTienIslandSetup
    {
        const string Root = "Assets/_Project";
        const string ProtoPath = Root + "/Scenes/Prototype_Scene.unity";
        public const string BiCanhPath = Root + "/Scenes/BiCanh_Scene.unity";

        // ------------------------------------------------------------------ 1. Map.unity
        [MenuItem("Tu Tien/Island/1. Cài đặt Map.unity (gắn gameplay + colormap + Build Settings)")]
        public static void SetupMap()
        {
            var scene = SceneManager.GetActiveScene();
            if (string.IsNullOrEmpty(scene.path) || !scene.path.EndsWith("Map.unity"))
            {
                EditorUtility.DisplayDialog("Cài đặt Map.unity", "Hãy mở Map.unity (đang là scene active) rồi chạy lại lệnh này.", "OK");
                return;
            }
            var log = new StringBuilder();

            var boot = Object.FindFirstObjectByType<WorldBootstrap>();
            if (boot == null)
            {
                var go = new GameObject("WorldBootstrap");
                boot = go.AddComponent<WorldBootstrap>();
                Undo.RegisterCreatedObjectUndo(go, "Tạo WorldBootstrap");
                log.AppendLine("• Đã tạo WorldBootstrap");
                log.AppendLine(CopyPrefabsFromPrototype(boot, scene));
            }
            else log.AppendLine("• WorldBootstrap đã có: giữ nguyên prefab");

            // colormap làm nền bản đồ
            var cm = FindColormap();
            var so = new SerializedObject(boot);
            var prop = so.FindProperty("mapColormap");
            if (prop != null && cm != null) { prop.objectReferenceValue = cm; so.ApplyModifiedProperties(); log.AppendLine("• Đã gán colormap: " + AssetDatabase.GetAssetPath(cm)); }
            else log.AppendLine("• KHÔNG tìm thấy colormap.png (bản đồ sẽ dùng nền xanh đơn sắc)");

            var terrain = GameObject.Find("IslandTerrain");
            log.AppendLine(terrain != null ? "• Thấy IslandTerrain: OK" : "• CẢNH BÁO: không thấy object 'IslandTerrain' trong scene");

            AddToBuildSettings(scene.path);
            AddToBuildSettings(BiCanhPath);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            EditorUtility.DisplayDialog("Cài đặt Map.unity", log.ToString() + "\nĐã lưu scene và thêm Map + BiCanh_Scene vào Build Settings.", "OK");
        }

        static string CopyPrefabsFromPrototype(WorldBootstrap target, Scene mapScene)
        {
            if (!File.Exists(ProtoPath)) return "• Không có Prototype_Scene để sao chép prefab: hãy tự kéo prefab vào WorldBootstrap.";
            var ps = EditorSceneManager.OpenScene(ProtoPath, OpenSceneMode.Additive);
            string msg = "• Prototype_Scene không có WorldBootstrap: hãy tự kéo prefab vào WorldBootstrap.";
            foreach (var r in ps.GetRootGameObjects())
            {
                var src = r.GetComponentInChildren<WorldBootstrap>(true);
                if (src == null) continue;
                EditorUtility.CopySerialized(src, target);
                msg = "• Đã sao chép prefab (Player/NPC/Quái/Tài nguyên...) từ WorldBootstrap của Prototype_Scene";
                break;
            }
            EditorSceneManager.CloseScene(ps, true);
            SceneManager.SetActiveScene(mapScene);
            return msg;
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

        public static void AddToBuildSettings(string path)
        {
            if (!File.Exists(path)) return;
            foreach (var s in EditorBuildSettings.scenes) if (s.path == path) return;
            var list = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes) { new EditorBuildSettingsScene(path, true) };
            EditorBuildSettings.scenes = list.ToArray();
        }

        // ------------------------------------------------------------------ 2. BiCanh_Scene
        [MenuItem("Tu Tien/Island/2. Tạo BiCanh_Scene (Additive) - chỉ tạo nếu chưa có")]
        public static void CreateBiCanhScene()
        {
            if (File.Exists(BiCanhPath))
            {
                AddToBuildSettings(BiCanhPath);
                EditorUtility.DisplayDialog("BiCanh_Scene", "BiCanh_Scene đã có: giữ nguyên (đã bảo đảm nằm trong Build Settings).\nMuốn làm Bí Cảnh loại khác: nhân đôi scene này, đặt tên mới, rồi đổi 'Scene Name' trên BiCanhSystem.", "OK");
                return;
            }
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            var prev = SceneManager.GetActiveScene();
            Directory.CreateDirectory(Root + "/Scenes");
            var sc = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
            SceneManager.SetActiveScene(sc);

            var light = new GameObject("BiCanh Light");
            var l = light.AddComponent<Light>();
            l.type = LightType.Directional; l.intensity = 0.9f; l.color = new Color(0.8f, 0.7f, 1f);
            light.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

            var cfgGo = new GameObject("BiCanhConfig");
            var cfg = cfgGo.AddComponent<BiCanhSceneConfig>();
            var sp = new GameObject("SpawnPoint");
            sp.transform.SetParent(cfgGo.transform, false);
            cfg.spawnPoint = sp.transform;
            cfg.generateRooms = true;

            // ánh sáng / sương mù riêng của Bí Cảnh (chỉnh thoải mái trong Window > Rendering > Lighting)
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Exponential;
            RenderSettings.fogColor = new Color(0.12f, 0.08f, 0.2f);
            RenderSettings.fogDensity = 0.012f;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.35f, 0.3f, 0.45f);

            EditorSceneManager.SaveScene(sc, BiCanhPath);
            SceneManager.SetActiveScene(prev);
            EditorSceneManager.CloseScene(sc, true);
            AddToBuildSettings(BiCanhPath);
            AssetDatabase.SaveAssets();
            Debug.Log("[TuTien] Đã tạo " + BiCanhPath);
            EditorUtility.DisplayDialog("BiCanh_Scene", "Đã tạo " + BiCanhPath + " và thêm vào Build Settings.\nMở scene này để làm địa hình, ánh sáng, sương mù, nhạc riêng (kéo clip vào BiCanhConfig > Music).\nTắt 'Generate Rooms' nếu bạn tự làm địa hình/quái.", "OK");
        }
    }
}
