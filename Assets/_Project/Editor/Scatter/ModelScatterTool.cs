using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace TuTien.EditorTools
{
    /// <summary>
    /// Menu: Tu Tien > Island > 4. Rải model ngẫu nhiên.
    /// Rải bằng thông số; kết quả là các object thật nằm cố định trong scene (lưu cùng scene, không đổi mỗi lần vào game).
    /// "Rải lại" chỉ xoá và tạo lại đúng object gốc của công cụ này (Scatter_DaoChinh / Scatter_QuanDao), không đụng địa hình.
    /// </summary>
    public class ModelScatterTool : EditorWindow
    {
        const string PrefKey = "TuTien.ScatterSettings";
        const string DefaultPath = "Assets/_Project/IslandMap/ScatterSettings.asset";

        ScatterSettings settings;
        SerializedObject so;
        int tab;
        Vector2 scroll;

        // dữ liệu Terrain đọc một lần mỗi lần rải
        Terrain terrain; TerrainData td; float[,,] alpha; string[] layerNames;

        [MenuItem("Tu Tien/Island/4. Rải model ngẫu nhiên")]
        static void Open() { GetWindow<ModelScatterTool>("Rải model"); }

        void OnEnable()
        {
            string p = EditorPrefs.GetString(PrefKey, DefaultPath);
            settings = AssetDatabase.LoadAssetAtPath<ScatterSettings>(p);
        }

        // ------------------------------------------------------------------ GUI
        void OnGUI()
        {
            EditorGUI.BeginChangeCheck();
            settings = (ScatterSettings)EditorGUILayout.ObjectField("Settings", settings, typeof(ScatterSettings), false);
            if (EditorGUI.EndChangeCheck()) { so = null; if (settings != null) EditorPrefs.SetString(PrefKey, AssetDatabase.GetAssetPath(settings)); }

            if (settings == null)
            {
                EditorGUILayout.HelpBox("Chưa có Settings. Tạo asset để lưu danh sách model và thông số.", MessageType.Info);
                if (GUILayout.Button("Tạo Settings mới", GUILayout.Height(28)))
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(DefaultPath));
                    var st = CreateInstance<ScatterSettings>();
                    AssetDatabase.CreateAsset(st, AssetDatabase.GenerateUniqueAssetPath(DefaultPath));
                    AssetDatabase.SaveAssets();
                    settings = st;
                    EditorPrefs.SetString(PrefKey, AssetDatabase.GetAssetPath(st));
                }
                return;
            }
            if (so == null || so.targetObject != settings) so = new SerializedObject(settings);
            so.Update();

            tab = GUILayout.Toolbar(tab, new[] { "Đảo chính", "Quần đảo" });
            string listName = tab == 0 ? "mainIsland" : "archipelago";
            string rootName = tab == 0 ? "mainRoot" : "archipelagoRoot";

            scroll = EditorGUILayout.BeginScrollView(scroll);
            EditorGUILayout.PropertyField(so.FindProperty(rootName), new GUIContent("Tên object gốc trong scene"));
            EditorGUILayout.PropertyField(so.FindProperty(listName), new GUIContent(tab == 0 ? "Các nhóm của đảo chính" : "Các nhóm của quần đảo"), true);
            EditorGUILayout.EndScrollView();
            so.ApplyModifiedProperties();

            EditorGUILayout.Space();
            if (tab == 1 && GUILayout.Button("Lấy khung quần đảo từ map.json cho mọi nhóm (Hình chữ nhật)")) FitArchipelagoRect();
            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("Rải lại (" + (tab == 0 ? "đảo chính" : "quần đảo") + ")", GUILayout.Height(32))) Scatter(tab == 0);
            if (GUILayout.Button("Xoá đã rải", GUILayout.Height(32))) Clear(tab == 0);
            EditorGUILayout.EndHorizontal();
            EditorGUILayout.HelpBox("Nút Rải lại chỉ thay các vật thể do công cụ này tạo. Địa hình giữ nguyên. Nhớ lưu scene (Ctrl+S) để kết quả cố định.", MessageType.None);
        }

        void FitArchipelagoRect()
        {
            string path = null;
            foreach (var g in AssetDatabase.FindAssets("map t:TextAsset"))
            {
                string p = AssetDatabase.GUIDToAssetPath(g);
                if (p.EndsWith("map.json") && p.Contains("IslandMap")) { path = p; break; }
            }
            if (path == null) { Debug.LogWarning("Không thấy IslandMap/map.json"); return; }
            var md = JsonUtility.FromJson<IslandMap.MapData>(File.ReadAllText(path));
            float mu = IslandWorld.Width / md.world_w;
            float minX = float.MaxValue, maxX = float.MinValue, minY = float.MaxValue, maxY = float.MinValue; int n = 0;
            foreach (var o in md.objects)
            {
                if (o.type != "rock" && o.type != "islet") continue;
                minX = Mathf.Min(minX, o.x - o.sx); maxX = Mathf.Max(maxX, o.x + o.sx);
                minY = Mathf.Min(minY, o.y - o.sx); maxY = Mathf.Max(maxY, o.y + o.sx); n++;
            }
            if (n == 0) { Debug.LogWarning("map.json không có rock/islet."); return; }
            Undo.RecordObject(settings, "Khung quần đảo");
            foreach (var g in settings.archipelago)
            {
                g.area = ScatterArea.Rect;
                g.rectMin = new Vector2(minX * mu, minY * mu);
                g.rectMax = new Vector2(maxX * mu, maxY * mu);
            }
            EditorUtility.SetDirty(settings);
            so = null;
        }

        // ------------------------------------------------------------------ rải
        void Clear(bool main)
        {
            string name = main ? settings.mainRoot : settings.archipelagoRoot;
            GameObject g;
            while ((g = GameObject.Find(name)) != null) Undo.DestroyObjectImmediate(g);
            EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
        }

        void LoadTerrain()
        {
            terrain = null; td = null; alpha = null; layerNames = new string[0];
            var go = GameObject.Find("IslandTerrain");
            if (go != null) terrain = go.GetComponent<Terrain>();
            if (terrain == null) terrain = Terrain.activeTerrain;
            if (terrain == null) return;
            td = terrain.terrainData;
            alpha = td.GetAlphamaps(0, 0, td.alphamapWidth, td.alphamapHeight);
            var ls = td.terrainLayers;
            layerNames = new string[ls.Length];
            for (int i = 0; i < ls.Length; i++) layerNames[i] = ls[i] != null ? ls[i].name : "";
        }

        class Placed { public Vector2 p; public float r; }

        void Scatter(bool main)
        {
            LoadTerrain();
            if (terrain == null) { EditorUtility.DisplayDialog("Rải model", "Không tìm thấy IslandTerrain trong scene. Hãy mở Map.unity.", "OK"); return; }
            var groups = main ? settings.mainIsland : settings.archipelago;
            string rootName = main ? settings.mainRoot : settings.archipelagoRoot;

            Clear(main);
            var root = new GameObject(rootName);
            Undo.RegisterCreatedObjectUndo(root, "Rải model");

            var grid = new Dictionary<Vector2Int, List<Placed>>();
            const float cell = 16f;
            int total = 0;
            {
                for (int gi = 0; gi < groups.Count; gi++)
                {
                    var g = groups[gi];
                    if (!g.enabled || g.count <= 0) continue;
                    var entries = ValidEntries(g);
                    if (entries.Count == 0) { Debug.LogWarning("[Rải model] Nhóm '" + g.name + "' chưa có model."); continue; }

                    var parent = new GameObject(string.IsNullOrEmpty(g.name) ? "Nhóm" + gi : g.name).transform;
                    parent.SetParent(root.transform);
                    var rng = new System.Random(g.seed);
                    var allowed = ParseLayers(g.allowedLayers);
                    float totalW = 0f; foreach (var e in entries) totalW += Mathf.Max(0f, e.weight);
                    if (totalW <= 0f) totalW = entries.Count;

                    int made = 0, tries = 0, maxTries = g.count * 40;
                    while (made < g.count && tries++ < maxTries)
                    {
                        if ((tries & 255) == 0 && EditorUtility.DisplayCancelableProgressBar("Rải model", g.name + ": " + made + "/" + g.count, (gi + made / (float)g.count) / groups.Count)) goto done;

                        Vector2 pt = SamplePoint(g, rng);
                        if (pt.x < IslandWorld.MinX || pt.x > IslandWorld.MaxX || pt.y < IslandWorld.MinZ || pt.y > IslandWorld.MaxZ) continue;
                        float nx = (pt.x - terrain.transform.position.x) / td.size.x, nz = (pt.y - terrain.transform.position.z) / td.size.z;
                        float h = td.GetInterpolatedHeight(nx, nz) + terrain.transform.position.y;     // độ cao mặt đất so với mực nước 0
                        if (h < g.heightMin || h > g.heightMax) continue;
                        if (g.space == ScatterSpace.Land && h <= IslandWorld.SeaLevel + 0.2f) continue;
                        if (g.space == ScatterSpace.Sea && h > IslandWorld.SeaLevel) continue;        // quần đảo: chỉ ở chỗ là biển
                        float slope = td.GetSteepness(nx, nz);
                        if (slope < g.slopeMin || slope > g.slopeMax) continue;
                        if (g.space == ScatterSpace.Land && allowed.Count > 0 && !allowed.Contains(DominantLayer(nx, nz))) continue;
                        if (Crowded(grid, cell, pt, g.minDistance)) continue;

                        var prefab = Pick(entries, totalW, rng);
                        var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
                        float y = g.space == ScatterSpace.Sea ? IslandWorld.SeaLevel : h;
                        go.transform.rotation = Quaternion.Euler(0f, g.randomYaw ? (float)rng.NextDouble() * 360f : 0f, 0f) * prefab.transform.rotation;
                        float k = Mathf.Lerp(Mathf.Min(g.scaleMin, g.scaleMax), Mathf.Max(g.scaleMin, g.scaleMax), (float)rng.NextDouble());
                        go.transform.localScale = prefab.transform.localScale * k;
                        go.transform.position = new Vector3(pt.x, y, pt.y);
                        if (g.alignBottom)
                        {
                            var b = GetBounds(go);
                            go.transform.position += new Vector3(pt.x - b.center.x, y + g.yOffset - b.min.y, pt.y - b.center.z);
                        }
                        else go.transform.position += Vector3.up * g.yOffset;

                        AddPlaced(grid, cell, new Placed { p = pt, r = g.minDistance });
                        made++; total++;
                    }
                    if (made < g.count) Debug.LogWarning("[Rải model] Nhóm '" + g.name + "' chỉ đặt được " + made + "/" + g.count + " (điều kiện quá chặt hoặc vùng quá nhỏ).");
                }
            }
        done:
            EditorUtility.ClearProgressBar();
            EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
            Debug.Log("[Rải model] " + rootName + ": đã đặt " + total + " vật thể.");
        }

        static List<ScatterEntry> ValidEntries(ScatterGroup g)
        {
            var l = new List<ScatterEntry>();
            if (g.models != null) foreach (var e in g.models) if (e != null && e.prefab != null && e.weight > 0f) l.Add(e);
            return l;
        }

        static HashSet<string> ParseLayers(string csv)
        {
            var set = new HashSet<string>();
            if (string.IsNullOrWhiteSpace(csv)) return set;
            foreach (var s in csv.Split(',')) { var t = s.Trim(); if (t.Length > 0) set.Add(t); }
            return set;
        }

        static GameObject Pick(List<ScatterEntry> entries, float totalW, System.Random rng)
        {
            float r = (float)rng.NextDouble() * totalW;
            foreach (var e in entries)
            {
                r -= e.weight;
                if (r <= 0f) return e.prefab;
            }
            return entries[entries.Count - 1].prefab;
        }

        Vector2 SamplePoint(ScatterGroup g, System.Random rng)
        {
            switch (g.area)
            {
                case ScatterArea.Circle:
                {
                    double a = rng.NextDouble() * System.Math.PI * 2.0;
                    float d = Mathf.Sqrt((float)rng.NextDouble()) * g.radius;
                    return new Vector2(g.center.x + (float)System.Math.Cos(a) * d, g.center.y + (float)System.Math.Sin(a) * d);
                }
                case ScatterArea.Rect:
                    return new Vector2(Mathf.Lerp(g.rectMin.x, g.rectMax.x, (float)rng.NextDouble()), Mathf.Lerp(g.rectMin.y, g.rectMax.y, (float)rng.NextDouble()));
                default:
                    return new Vector2(Mathf.Lerp(IslandWorld.MinX, IslandWorld.MaxX, (float)rng.NextDouble()), Mathf.Lerp(IslandWorld.MinZ, IslandWorld.MaxZ, (float)rng.NextDouble()));
            }
        }

        string DominantLayer(float nx, float nz)
        {
            int ax = Mathf.Clamp((int)(nx * td.alphamapWidth), 0, td.alphamapWidth - 1);
            int az = Mathf.Clamp((int)(nz * td.alphamapHeight), 0, td.alphamapHeight - 1);
            int best = 0; float bv = -1f;
            for (int k = 0; k < layerNames.Length; k++)
                if (alpha[az, ax, k] > bv) { bv = alpha[az, ax, k]; best = k; }
            return layerNames.Length > 0 ? layerNames[best] : "";
        }

        static Vector2Int Key(float cell, Vector2 p) { return new Vector2Int(Mathf.FloorToInt(p.x / cell), Mathf.FloorToInt(p.y / cell)); }

        static void AddPlaced(Dictionary<Vector2Int, List<Placed>> grid, float cell, Placed pl)
        {
            var k = Key(cell, pl.p);
            List<Placed> l;
            if (!grid.TryGetValue(k, out l)) { l = new List<Placed>(); grid[k] = l; }
            l.Add(pl);
        }

        static bool Crowded(Dictionary<Vector2Int, List<Placed>> grid, float cell, Vector2 p, float minDist)
        {
            if (minDist <= 0f) return false;
            var k = Key(cell, p);
            int span = Mathf.CeilToInt(Mathf.Max(minDist, 1f) / cell) + 1;
            for (int dx = -span; dx <= span; dx++)
                for (int dz = -span; dz <= span; dz++)
                {
                    List<Placed> l;
                    if (!grid.TryGetValue(new Vector2Int(k.x + dx, k.y + dz), out l)) continue;
                    foreach (var o in l)
                        if ((o.p - p).sqrMagnitude < Mathf.Max(minDist, o.r) * Mathf.Max(minDist, o.r)) return true;
                }
            return false;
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
