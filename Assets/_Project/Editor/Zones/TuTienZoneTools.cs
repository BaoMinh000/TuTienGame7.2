using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace TuTien.EditorTools
{
    /// <summary>
    /// Công cụ dựng / thêm các khu (zone) trong Hierarchy:
    ///  - Tu Tien/Zone/Tạo khung...: dựng Regions/Region_x/{Monsters, LinhThu, Mines, Items, LinhKhi} và các khu theo RegionData hiện có.
    ///  - GameObject/Tu Tien/Zone/...: thêm nhanh một khu mới (chuột phải trong Hierarchy) tại điểm Scene view đang nhìn.
    /// Khu tạo từ RegionData mặc định phủ cả vùng (giống cách rải cũ) nên chưa đổi gameplay cho tới khi bạn kéo / thu nhỏ khu.
    /// </summary>
    public static class TuTienZoneTools
    {
        [MenuItem("Tu Tien/Zone/Tạo khung Zone từ dữ liệu vùng (chỉ thêm phần còn thiếu)")]
        public static void BuildSkeleton()
        {
            var db = GameDatabase.Instance;
            if (db == null || db.regions == null || db.regions.Length == 0)
            {
                EditorUtility.DisplayDialog("Chưa có dữ liệu vùng", "Chạy 'Tu Tien/0. Setup All' để tạo GameDatabase trước.", "OK");
                return;
            }
            foreach (var r in db.regions)
                if (r != null && !EditorUtility.IsPersistent(r))
                {
                    EditorUtility.DisplayDialog("Dữ liệu vùng chưa lưu thành asset",
                        "Vùng '" + r.id + "' đang là dữ liệu mặc định trong bộ nhớ. Chạy 'Tu Tien/0. Setup All' (hoặc '2. Tạo lại dữ liệu ScriptableObject') để có asset trước, vì RegionZone cần tham chiếu tới asset.", "OK");
                    return;
                }

            Undo.IncrementCurrentGroup();
            int created = 0;
            var root = GetOrCreate(null, RegionZone.RootName, ref created);
            foreach (var r in db.regions)
            {
                if (r == null) continue;
                // bản cũ đặt tên "Region_x" trùng với object màu lãnh thổ của TerritoryManager -> đổi sang "Area_x"
                var old = root.transform.Find("Region_" + r.id);
                if (old != null && old.GetComponent<RegionZone>() != null && root.transform.Find(RegionZone.NamePrefix + r.id) == null)
                {
                    Undo.RecordObject(old.gameObject, "Đổi tên vùng");
                    old.name = RegionZone.NamePrefix + r.id;
                }
                var regionT = GetOrCreate(root.transform, RegionZone.NamePrefix + r.id, ref created);
                var rz = regionT.GetComponent<RegionZone>();
                if (rz == null) rz = Undo.AddComponent<RegionZone>(regionT.gameObject);
                rz.regionData = r;
                regionT.transform.position = new Vector3(r.center.x, 0f, r.center.z);

                var groups = new Dictionary<string, Transform>();
                foreach (var gname in RegionZone.AllGroups) groups[gname] = GetOrCreate(regionT.transform, gname, ref created).transform;

                // quái
                if (r.quai != null)
                    foreach (var e in r.quai)
                    {
                        if (e == null || e.monster == null) continue;
                        if (Exists<MonsterZone>(groups[RegionZone.Monsters], q => q.monster == e.monster)) continue;
                        bool boss = e.monster.laBoss;
                        var z = NewZone<MonsterZone>(groups[RegionZone.Monsters], "MonsterZone_" + e.monster.name, r.center, ref created);
                        z.monster = e.monster; z.soLuong = e.soLuong;
                        z.radius = boss ? r.radius * 0.6f : r.radius * 0.85f;
                        z.minRadius = boss ? r.radius * 0.3f : 0f;
                    }
                // linh thú
                if (r.linhThu != null)
                    foreach (var e in r.linhThu)
                    {
                        if (e == null || e.linhThu == null) continue;
                        if (Exists<LinhThuZone>(groups[RegionZone.LinhThu], q => q.linhThu == e.linhThu)) continue;
                        var z = NewZone<LinhThuZone>(groups[RegionZone.LinhThu], "LinhThuZone_" + e.linhThu.name, r.center, ref created);
                        z.linhThu = e.linhThu; z.soLuong = e.soLuong; z.tyLe = e.tyLe; z.radius = r.radius * 0.8f;
                    }
                // đặc sản: khoáng sản vào Mines, còn lại vào Items
                if (r.dacSan != null)
                    foreach (var e in r.dacSan)
                    {
                        if (e == null || e.item == null || e.soLuong <= 0) continue;
                        var parent = IsMineral(e.item) ? groups[RegionZone.Mines] : groups[RegionZone.Items];
                        if (Exists<ResourceZone>(groups[RegionZone.Mines], q => q.item == e.item) || Exists<ResourceZone>(groups[RegionZone.Items], q => q.item == e.item)) continue;
                        var z = NewZone<ResourceZone>(parent, (parent.name == RegionZone.Mines ? "Mine_" : "ItemZone_") + e.item.name, r.center, ref created);
                        z.item = e.item; z.soLuong = e.soLuong; z.radius = r.radius * 0.9f;
                    }
            }
            EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
            Debug.Log("[Zone] Đã thêm " + created + " object. Kéo từng khu tới đúng chỗ rồi thu nhỏ bán kính; khu chưa chỉnh vẫn phủ cả vùng như cách rải cũ.");
        }

        static bool IsMineral(ItemData it)
        {
            string id = (it.id ?? "").ToLowerInvariant();
            return id.Contains("thach") || id.Contains("quang") || id.Contains("khoang") || id.Contains("sat") || id.Contains("ore");
        }

        static bool Exists<T>(Transform group, System.Predicate<T> match) where T : Component
        {
            foreach (var c in group.GetComponentsInChildren<T>(true)) if (match(c)) return true;
            return false;
        }

        static GameObject GetOrCreate(Transform parent, string name, ref int created)
        {
            Transform t = parent != null ? parent.Find(name) : null;
            if (t == null && parent == null) { var f = GameObject.Find(name); if (f != null) t = f.transform; }
            if (t != null) return t.gameObject;
            var go = new GameObject(name);
            Undo.RegisterCreatedObjectUndo(go, "Tạo khung Zone");
            if (parent != null) go.transform.SetParent(parent, false);
            created++;
            return go;
        }

        static T NewZone<T>(Transform parent, string name, Vector3 pos, ref int created) where T : ZoneBase
        {
            var go = new GameObject(name);
            Undo.RegisterCreatedObjectUndo(go, "Tạo khu");
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(pos.x, ZoneBase.EditorHeight(pos), pos.z);
            created++;
            return go.AddComponent<T>();
        }

        // ------------------------------------------------------------------ thêm nhanh từ Hierarchy
        [MenuItem("GameObject/Tu Tien/Zone/Khu quái (MonsterZone)", false, 20)]
        static void AddMonsterZone() { AddZone<MonsterZone>("MonsterZone", RegionZone.Monsters); }
        [MenuItem("GameObject/Tu Tien/Zone/Khu linh thú (LinhThuZone)", false, 21)]
        static void AddLinhThuZone() { AddZone<LinhThuZone>("LinhThuZone", RegionZone.LinhThu); }
        [MenuItem("GameObject/Tu Tien/Zone/Mỏ (ResourceZone)", false, 22)]
        static void AddMine() { AddZone<ResourceZone>("Mine", RegionZone.Mines); }
        [MenuItem("GameObject/Tu Tien/Zone/Khu item (ResourceZone)", false, 23)]
        static void AddItemZone() { AddZone<ResourceZone>("ItemZone", RegionZone.Items); }
        [MenuItem("GameObject/Tu Tien/Zone/Khu linh khí (LinhKhiZone)", false, 24)]
        static void AddLinhKhi() { AddZone<LinhKhiZone>("LinhKhiZone", RegionZone.LinhKhi); }

        [MenuItem("GameObject/Tu Tien/Zone/Slot cho mỏ đang chọn (ResourceSlot)", false, 25)]
        static void AddSlot()
        {
            var zone = Selection.activeGameObject != null ? Selection.activeGameObject.GetComponentInParent<ResourceZone>() : null;
            if (zone == null) { EditorUtility.DisplayDialog("Chọn một mỏ", "Chọn object ResourceZone (mỏ) hoặc một slot của nó trước.", "OK"); return; }
            var go = new GameObject("Slot_" + (zone.GetComponentsInChildren<ResourceSlot>(true).Length + 1).ToString("00"));
            Undo.RegisterCreatedObjectUndo(go, "Thêm slot");
            go.transform.SetParent(zone.transform, false);
            go.transform.position = PivotOnGround();
            go.AddComponent<ResourceSlot>();
            Selection.activeGameObject = go;
        }

        static void AddZone<T>(string name, string groupName) where T : ZoneBase
        {
            Transform parent = null;
            var sel = Selection.activeGameObject;
            if (sel != null)
            {
                var rz = sel.GetComponentInParent<RegionZone>();
                parent = rz != null ? rz.Group(groupName) : sel.transform;
            }
            var go = new GameObject(name);
            Undo.RegisterCreatedObjectUndo(go, "Thêm khu");
            if (parent != null) go.transform.SetParent(parent, false);
            go.transform.position = PivotOnGround();
            go.AddComponent<T>();
            Selection.activeGameObject = go;
            EditorSceneManager.MarkSceneDirty(go.scene);
        }

        static Vector3 PivotOnGround()
        {
            Vector3 p = SceneView.lastActiveSceneView != null ? SceneView.lastActiveSceneView.pivot : Vector3.zero;
            p.y = ZoneBase.EditorHeight(p);
            return p;
        }
    }
}
