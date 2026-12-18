using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace TuTien.EditorTools
{
    /// <summary>
    /// Menu: Tu Tien > Island > 3. Chuẩn bị địa hình 5 vùng.
    /// San phẳng (Bắc Địa), sơn cỏ (Đông Đại Lục), thêm ao nước (Nam Đầm Lầy). Cây/rừng rải bằng công cụ rải model.
    /// Mọi thao tác chỉ ảnh hưởng trong vòng tròn của vùng, hỗ trợ Ctrl+Z. Nhớ lưu scene và Terrain Data (Ctrl+S).
    /// </summary>
    public class IslandRegionTerrainTool : EditorWindow
    {
        Terrain terrain;
        Vector2 scroll;

        // san phẳng
        float flatStrength = 0.85f, flatInner = 0.55f, flatDetail = 0.15f, flatMinWorldH = 3f;
        // sơn
        string paintLayer = "grass"; float paintOpacity = 0.9f, paintInner = 0.6f, paintMaxSlope = 32f;
        // ao nước
        int pondCount = 8, pondSeed = 7; float pondMinR = 14f, pondMaxR = 34f, pondDepth = 2.2f;

        [MenuItem("Tu Tien/Island/3. Chuẩn bị địa hình 5 vùng")]
        static void Open() { GetWindow<IslandRegionTerrainTool>("Địa hình vùng"); }

        // ------------------------------------------------------------------ GUI
        void OnGUI()
        {
            scroll = EditorGUILayout.BeginScrollView(scroll);
            if (terrain == null)
            {
                var go = GameObject.Find("IslandTerrain");
                if (go != null) terrain = go.GetComponent<Terrain>();
            }
            terrain = (Terrain)EditorGUILayout.ObjectField("Terrain", terrain, typeof(Terrain), true);
            if (terrain == null) { EditorGUILayout.HelpBox("Mở Map.unity (có IslandTerrain).", MessageType.Warning); EditorGUILayout.EndScrollView(); return; }

            var db = LoadRegions();
            if (db.Count == 0) { EditorGUILayout.HelpBox("Không tìm thấy RegionData. Kiểm tra ScriptableObjects/Regions.", MessageType.Warning); EditorGUILayout.EndScrollView(); return; }

            EditorGUILayout.LabelField("Tâm / bán kính lấy từ RegionData (ScriptableObjects/Regions)", EditorStyles.miniLabel);
            foreach (var r in db)
                EditorGUILayout.LabelField("  " + r.tenVung + "  (" + r.id + ")", "(" + r.center.x + ", " + r.center.z + ")  R=" + r.radius);

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("San phẳng", EditorStyles.boldLabel);
            flatStrength = EditorGUILayout.Slider(new GUIContent("Mức san", "1 = phẳng hoàn toàn trong lõi"), flatStrength, 0f, 1f);
            flatInner = EditorGUILayout.Slider(new GUIContent("Bán kính lõi (tỉ lệ)", "Trong lõi san hết mức; ngoài lõi mờ dần ra rìa vùng"), flatInner, 0.1f, 1f);
            flatDetail = EditorGUILayout.Slider(new GUIContent("Giữ lại nhấp nhô", "0 = phẳng lì, 0.15 = còn chút gợn tự nhiên"), flatDetail, 0f, 0.6f);
            flatMinWorldH = EditorGUILayout.FloatField(new GUIContent("Độ cao tối thiểu (m)", "Không san xuống thấp hơn mức này (tránh ngập nước)"), flatMinWorldH);
            DrawPerRegion(db, "San phẳng", Flatten);

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Sơn nền (cỏ...)", EditorStyles.boldLabel);
            paintLayer = EditorGUILayout.TextField(new GUIContent("Tên layer", "rock, snow, sand, redrock, grass"), paintLayer);
            paintOpacity = EditorGUILayout.Slider("Độ đậm", paintOpacity, 0f, 1f);
            paintInner = EditorGUILayout.Slider("Bán kính lõi (tỉ lệ)", paintInner, 0.1f, 1f);
            paintMaxSlope = EditorGUILayout.Slider("Không sơn chỗ dốc hơn (độ)", paintMaxSlope, 5f, 80f);
            DrawPerRegion(db, "Sơn", PaintLayer);

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Ao / đầm nước", EditorStyles.boldLabel);
            pondCount = EditorGUILayout.IntSlider("Số ao", pondCount, 1, 40);
            pondMinR = EditorGUILayout.FloatField("Bán kính nhỏ nhất (m)", pondMinR);
            pondMaxR = EditorGUILayout.FloatField("Bán kính lớn nhất (m)", pondMaxR);
            pondDepth = EditorGUILayout.FloatField("Độ sâu (m)", pondDepth);
            pondSeed = EditorGUILayout.IntField("Seed", pondSeed);
            DrawPerRegion(db, "Thêm ao", Ponds);
            if (GUILayout.Button("Xoá object nước đã tạo (địa hình đã đào giữ nguyên, dùng Ctrl+Z để hoàn tác)")) ClearPondObjects();

            EditorGUILayout.Space();
            EditorGUILayout.HelpBox("Gợi ý theo bản chốt: Bắc Địa -> San phẳng; Đông Đại Lục -> Sơn 'grass' rồi rải cây bằng công cụ rải model; Nam Đầm Lầy -> Thêm ao + sơn 'grass' + rải cây.", MessageType.None);
            EditorGUILayout.EndScrollView();
        }

        void DrawPerRegion(List<RegionData> db, string verb, System.Action<RegionData> action)
        {
            EditorGUILayout.BeginHorizontal();
            foreach (var r in db)
                if (GUILayout.Button(verb + ": " + ShortName(r))) action(r);
            EditorGUILayout.EndHorizontal();
        }

        static string ShortName(RegionData r)
        {
            switch (r.id)
            {
                case "trung_chau": return "Trung Châu";
                case "bac_mang_hoang": return "Bắc";
                case "tay_thach_hoang_mac": return "Tây";
                case "dong_thuong_manh": return "Đông";
                case "nam_cuong_dam_lay": return "Nam";
            }
            return r.id;
        }

        static List<RegionData> LoadRegions()
        {
            var list = new List<RegionData>();
            foreach (var g in AssetDatabase.FindAssets("t:RegionData"))
            {
                var r = AssetDatabase.LoadAssetAtPath<RegionData>(AssetDatabase.GUIDToAssetPath(g));
                if (r != null) list.Add(r);
            }
            list.Sort((a, b) => string.CompareOrdinal(a.id, b.id));
            return list;
        }

        // ------------------------------------------------------------------ chung
        static float Smooth(float t) { t = Mathf.Clamp01(t); return t * t * (3f - 2f * t); }

        /// <summary>Trọng số 1 trong lõi, giảm mượt về 0 ở rìa vùng.</summary>
        static float Falloff(float d01, float inner)
        {
            if (d01 >= 1f) return 0f;
            if (d01 <= inner) return 1f;
            return 1f - Smooth((d01 - inner) / (1f - inner));
        }

        // ------------------------------------------------------------------ san phẳng
        void Flatten(RegionData r)
        {
            var td = terrain.terrainData;
            Vector3 tp = terrain.transform.position;
            int res = td.heightmapResolution;
            float R = r.radius;
            int x0 = Mathf.Clamp(Mathf.FloorToInt((r.center.x - R - tp.x) / td.size.x * (res - 1)), 0, res - 1);
            int x1 = Mathf.Clamp(Mathf.CeilToInt((r.center.x + R - tp.x) / td.size.x * (res - 1)), 0, res - 1);
            int z0 = Mathf.Clamp(Mathf.FloorToInt((r.center.z - R - tp.z) / td.size.z * (res - 1)), 0, res - 1);
            int z1 = Mathf.Clamp(Mathf.CeilToInt((r.center.z + R - tp.z) / td.size.z * (res - 1)), 0, res - 1);
            int w = x1 - x0 + 1, h = z1 - z0 + 1;
            var hs = td.GetHeights(x0, z0, w, h);

            // độ cao trung bình trong lõi (chỉ phần đất, bỏ qua biển)
            double sum = 0; int n = 0;
            for (int j = 0; j < h; j++)
                for (int i = 0; i < w; i++)
                {
                    float wx = tp.x + (x0 + i) / (float)(res - 1) * td.size.x, wz = tp.z + (z0 + j) / (float)(res - 1) * td.size.z;
                    float d01 = Vector2.Distance(new Vector2(wx, wz), new Vector2(r.center.x, r.center.z)) / R;
                    float worldH = hs[j, i] * td.size.y + tp.y;
                    if (d01 <= flatInner && worldH > flatMinWorldH * 0.5f) { sum += hs[j, i]; n++; }
                }
            if (n == 0) { EditorUtility.DisplayDialog("San phẳng", "Vùng " + r.tenVung + " không có đất trong lõi.", "OK"); return; }
            float target = (float)(sum / n);
            float minNorm = (flatMinWorldH - tp.y) / td.size.y;
            if (target < minNorm) target = minNorm;

            Undo.RegisterCompleteObjectUndo(td, "San phẳng " + r.tenVung);
            for (int j = 0; j < h; j++)
                for (int i = 0; i < w; i++)
                {
                    float wx = tp.x + (x0 + i) / (float)(res - 1) * td.size.x, wz = tp.z + (z0 + j) / (float)(res - 1) * td.size.z;
                    float d01 = Vector2.Distance(new Vector2(wx, wz), new Vector2(r.center.x, r.center.z)) / R;
                    float wgt = Falloff(d01, flatInner) * flatStrength;
                    if (wgt <= 0f) continue;
                    float cur = hs[j, i];
                    if (cur * td.size.y + tp.y < flatMinWorldH * 0.5f) continue;   // giữ nguyên biển / bờ thấp
                    float flat = target + (cur - target) * flatDetail;
                    hs[j, i] = Mathf.Lerp(cur, flat, wgt);
                }
            td.SetHeights(x0, z0, hs);
            MarkDirty(td);
            Debug.Log("[Địa hình vùng] Đã san phẳng " + r.tenVung + " về cao ~" + (target * td.size.y + tp.y).ToString("F1") + " m.");
        }

        // ------------------------------------------------------------------ sơn nền
        void PaintLayer(RegionData r)
        {
            var td = terrain.terrainData;
            int layer = -1;
            var layers = td.terrainLayers;
            for (int i = 0; i < layers.Length; i++)
                if (layers[i] != null && layers[i].name == paintLayer) { layer = i; break; }
            if (layer < 0) { EditorUtility.DisplayDialog("Sơn nền", "Không có layer tên '" + paintLayer + "' trong Terrain.", "OK"); return; }

            Vector3 tp = terrain.transform.position;
            int aw = td.alphamapWidth, ah = td.alphamapHeight, nl = td.alphamapLayers;
            float R = r.radius;
            int x0 = Mathf.Clamp(Mathf.FloorToInt((r.center.x - R - tp.x) / td.size.x * aw), 0, aw - 1);
            int x1 = Mathf.Clamp(Mathf.CeilToInt((r.center.x + R - tp.x) / td.size.x * aw), 0, aw - 1);
            int z0 = Mathf.Clamp(Mathf.FloorToInt((r.center.z - R - tp.z) / td.size.z * ah), 0, ah - 1);
            int z1 = Mathf.Clamp(Mathf.CeilToInt((r.center.z + R - tp.z) / td.size.z * ah), 0, ah - 1);
            int w = x1 - x0 + 1, h = z1 - z0 + 1;
            var a = td.GetAlphamaps(x0, z0, w, h);

            Undo.RegisterCompleteObjectUndo(td, "Sơn " + paintLayer + " " + r.tenVung);
            for (int j = 0; j < h; j++)
                for (int i = 0; i < w; i++)
                {
                    float nx = (x0 + i + 0.5f) / aw, nz = (z0 + j + 0.5f) / ah;
                    float wx = tp.x + nx * td.size.x, wz = tp.z + nz * td.size.z;
                    float d01 = Vector2.Distance(new Vector2(wx, wz), new Vector2(r.center.x, r.center.z)) / R;
                    float wgt = Falloff(d01, paintInner) * paintOpacity;
                    if (wgt <= 0f) continue;
                    float worldH = td.GetInterpolatedHeight(nx, nz) + tp.y;
                    if (worldH <= IslandWorld.SeaLevel + 0.4f) continue;                 // không sơn dưới nước
                    if (td.GetSteepness(nx, nz) > paintMaxSlope) continue;             // dốc đứng giữ đá
                    for (int k = 0; k < nl; k++)
                        a[j, i, k] = k == layer ? Mathf.Lerp(a[j, i, k], 1f, wgt) : a[j, i, k] * (1f - wgt);
                }
            td.SetAlphamaps(x0, z0, a);
            MarkDirty(td);
            Debug.Log("[Địa hình vùng] Đã sơn '" + paintLayer + "' cho " + r.tenVung + ".");
        }

        // ------------------------------------------------------------------ ao nước
        Material WaterMat()
        {
            foreach (var g in AssetDatabase.FindAssets("Water t:Material"))
            {
                string p = AssetDatabase.GUIDToAssetPath(g);
                if (p.Contains("IslandMap")) return AssetDatabase.LoadAssetAtPath<Material>(p);
            }
            return null;
        }

        void Ponds(RegionData r)
        {
            var td = terrain.terrainData;
            Vector3 tp = terrain.transform.position;
            int res = td.heightmapResolution;
            var rng = new System.Random(pondSeed + r.id.GetHashCode());
            string rootName = "Ponds_" + r.id;
            var old = GameObject.Find(rootName);
            if (old != null) Undo.DestroyObjectImmediate(old);
            var root = new GameObject(rootName);
            Undo.RegisterCreatedObjectUndo(root, "Ao nước " + r.tenVung);
            var mat = WaterMat();

            Undo.RegisterCompleteObjectUndo(td, "Ao nước " + r.tenVung);
            int made = 0;
            for (int tries = 0; tries < pondCount * 40 && made < pondCount; tries++)
            {
                double ang = rng.NextDouble() * System.Math.PI * 2.0;
                float dist = Mathf.Sqrt((float)rng.NextDouble()) * r.radius * 0.8f;
                float cx = r.center.x + (float)System.Math.Cos(ang) * dist, cz = r.center.z + (float)System.Math.Sin(ang) * dist;
                float rad = Mathf.Lerp(pondMinR, pondMaxR, (float)rng.NextDouble());
                float nx = (cx - tp.x) / td.size.x, nz = (cz - tp.z) / td.size.z;
                if (nx < 0f || nx > 1f || nz < 0f || nz > 1f) continue;
                float h0 = td.GetInterpolatedHeight(nx, nz) + tp.y;
                if (h0 < 2.5f || td.GetSteepness(nx, nz) > 10f) continue;       // chỉ đào chỗ đất khá bằng, không sát biển

                int x0 = Mathf.Clamp(Mathf.FloorToInt((cx - rad - tp.x) / td.size.x * (res - 1)), 0, res - 1);
                int x1 = Mathf.Clamp(Mathf.CeilToInt((cx + rad - tp.x) / td.size.x * (res - 1)), 0, res - 1);
                int z0 = Mathf.Clamp(Mathf.FloorToInt((cz - rad - tp.z) / td.size.z * (res - 1)), 0, res - 1);
                int z1 = Mathf.Clamp(Mathf.CeilToInt((cz + rad - tp.z) / td.size.z * (res - 1)), 0, res - 1);
                int w = x1 - x0 + 1, h = z1 - z0 + 1;
                var hs = td.GetHeights(x0, z0, w, h);
                for (int j = 0; j < h; j++)
                    for (int i = 0; i < w; i++)
                    {
                        float wx = tp.x + (x0 + i) / (float)(res - 1) * td.size.x, wz = tp.z + (z0 + j) / (float)(res - 1) * td.size.z;
                        float t = Vector2.Distance(new Vector2(wx, wz), new Vector2(cx, cz)) / rad;
                        if (t >= 1f) continue;
                        float bowl = h0 - pondDepth * (1f - t * t);                  // lòng chảo
                        float cur = hs[j, i] * td.size.y + tp.y;
                        if (bowl < cur) hs[j, i] = (bowl - tp.y) / td.size.y;
                    }
                td.SetHeights(x0, z0, hs);

                var water = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                water.name = "Pond" + made;
                Object.DestroyImmediate(water.GetComponent<Collider>());
                water.transform.SetParent(root.transform);
                water.transform.position = new Vector3(cx, h0 - pondDepth * 0.4f, cz);
                water.transform.localScale = new Vector3(rad * 2f, 0.02f, rad * 2f);
                if (mat != null) water.GetComponent<Renderer>().sharedMaterial = mat;
                made++;
            }
            MarkDirty(td);
            Debug.Log("[Địa hình vùng] Đã tạo " + made + "/" + pondCount + " ao ở " + r.tenVung + ".");
        }

        void ClearPondObjects()
        {
            foreach (var r in LoadRegions())
            {
                var g = GameObject.Find("Ponds_" + r.id);
                if (g != null) Undo.DestroyObjectImmediate(g);
            }
        }

        void MarkDirty(TerrainData td)
        {
            EditorUtility.SetDirty(td);
            terrain.Flush();
            EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
        }
    }
}
