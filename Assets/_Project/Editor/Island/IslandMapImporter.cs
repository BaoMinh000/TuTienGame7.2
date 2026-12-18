// Đặt vào: Assets/_Project/Editor/Island/IslandMapImporter.cs  (cùng IslandMapSettings.cs)
// Menu: Tools > Island Map > Build Terrain
#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace IslandMap
{
    public partial class IslandMapImporter : EditorWindow
    {
        const string PrefKey = "IslandMap.settingsPath";
        const string TerrainName = "IslandTerrain";
        const string ObjectsName = "IslandObjects";

        IslandMapSettings settings;
        Vector2 scroll;

        // giá trị đang dùng khi dựng
        IslandMapSettings s;
        float mu, vs;
        readonly Dictionary<string, Material> mats = new Dictionary<string, Material>();
        static readonly HashSet<string> LandTypes = new HashSet<string>
            { "city", "fort", "tree", "crystal", "diamond", "lake", "oasis" };

        [MenuItem("Tools/Island Map/Build Terrain")]
        static void Open() { GetWindow<IslandMapImporter>("Island Map"); }

        void OnEnable()
        {
            string p = EditorPrefs.GetString(PrefKey, "");
            if (!string.IsNullOrEmpty(p)) settings = AssetDatabase.LoadAssetAtPath<IslandMapSettings>(p);
        }

        // ------------------------------------------------------------------ GUI
        void OnGUI()
        {
            scroll = EditorGUILayout.BeginScrollView(scroll);
            EditorGUI.BeginChangeCheck();
            settings = (IslandMapSettings)EditorGUILayout.ObjectField("Settings", settings, typeof(IslandMapSettings), false);
            if (EditorGUI.EndChangeCheck() && settings != null)
                EditorPrefs.SetString(PrefKey, AssetDatabase.GetAssetPath(settings));

            if (settings == null)
            {
                EditorGUILayout.HelpBox("Chưa có Settings. Tạo một asset để lưu prefab và các hệ số.", MessageType.Info);
                if (GUILayout.Button("Tạo Settings mới", GUILayout.Height(28))) CreateSettings();
                EditorGUILayout.EndScrollView();
                return;
            }

            var so = new SerializedObject(settings);
            so.Update();
            var it = so.GetIterator();
            bool enterChildren = true;
            while (it.NextVisible(enterChildren))
            {
                enterChildren = false;
                if (it.propertyPath == "m_Script") continue;
                EditorGUILayout.PropertyField(it, true);
            }
            so.ApplyModifiedProperties();

            EditorGUILayout.Space();
            if (GUILayout.Button("Dựng lại TẤT CẢ (Terrain + vật thể)", GUILayout.Height(32))) BuildAll();
            if (GUILayout.Button("Chỉ dựng lại VẬT THỂ (giữ nguyên Terrain đã sculpt)", GUILayout.Height(28))) RebuildObjectsOnly();
            EditorGUILayout.HelpBox(
                "Chỉnh prefab/kích thước/xoay xong chỉ cần bấm nút thứ hai: Terrain, layer và cây bạn đã vẽ sẽ không bị đụng tới.",
                MessageType.None);
            EditorGUILayout.EndScrollView();
        }

        void CreateSettings()
        {
            EnsureFolder("Assets/_Project/IslandMap");
            var st = CreateInstance<IslandMapSettings>();
            string path = "Assets/_Project/IslandMap/IslandMapSettings.asset";
            AssetDatabase.DeleteAsset(path);
            AssetDatabase.CreateAsset(st, path);
            AssetDatabase.SaveAssets();
            settings = st;
            EditorPrefs.SetString(PrefKey, path);
        }

        // ------------------------------------------------------------------ build
        MapData LoadMap()
        {
            return JsonUtility.FromJson<MapData>(File.ReadAllText(Path.Combine(s.folder, "map.json")));
        }

        static void DestroyByName(string name)
        {
            GameObject g;
            while ((g = GameObject.Find(name)) != null) DestroyImmediate(g);
        }

    }
}
#endif
