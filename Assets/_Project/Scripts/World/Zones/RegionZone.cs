using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace TuTien
{
    /// <summary>
    /// Object rỗng đại diện cho MỘT VÙNG trong Hierarchy: Regions/Area_{id}.
    /// Bên dưới có các nhóm rỗng: Monsters, LinhThu, Mines, Items, LinhKhi — mỗi nhóm chứa các khu (zone) tương ứng.
    /// Thiếu nhóm nào thì lúc Play game tự tạo; quái / tài nguyên / linh thú sinh ra đều nằm dưới đây thay vì ở gốc Hierarchy.
    /// </summary>
    [DisallowMultipleComponent]
    public class RegionZone : MonoBehaviour
    {
        public const string RootName = "Regions";
        /// <summary>Tiền tố tên object vùng. KHÔNG dùng "Region_" vì TerritoryManager tìm object tên đó để đổi màu lãnh thổ.</summary>
        public const string NamePrefix = "Area_";
        public const string Monsters = "Monsters";
        public const string LinhThu = "LinhThu";
        public const string Mines = "Mines";
        public const string Items = "Items";
        public const string LinhKhi = "LinhKhi";
        public static readonly string[] AllGroups = { Monsters, LinhThu, Mines, Items, LinhKhi };

        [Tooltip("Dữ liệu vùng (RegionData) mà object này đại diện.")]
        public RegionData regionData;

        /// <summary>Nhóm con theo tên; chưa có thì tạo.</summary>
        public Transform Group(string groupName)
        {
            var t = transform.Find(groupName);
            if (t == null)
            {
                var g = new GameObject(groupName);
                g.transform.SetParent(transform, false);
                t = g.transform;
            }
            return t;
        }

        public static RegionZone Find(RegionData r)
        {
            if (r == null) return null;
            foreach (var z in FindObjectsByType<RegionZone>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                if (z.regionData == r || (z.regionData != null && z.regionData.id == r.id)) return z;
            return null;
        }

        /// <summary>Tìm RegionZone của vùng; chưa có thì tạo Regions/Area_{id} tại tâm vùng.</summary>
        public static RegionZone FindOrCreate(RegionData r)
        {
            var z = Find(r);
            if (z != null) return z;
            var rootGo = GameObject.Find(RootName);
            if (rootGo == null) rootGo = new GameObject(RootName);
            var go = new GameObject(NamePrefix + r.id);
            go.transform.SetParent(rootGo.transform, false);
            go.transform.position = new Vector3(r.center.x, 0f, r.center.z);
            z = go.AddComponent<RegionZone>();
            z.regionData = r;
            return z;
        }

#if UNITY_EDITOR
        void OnDrawGizmos()
        {
            if (regionData == null) return;
            Gizmos.color = new Color(1f, 1f, 1f, 0.25f);
            Vector3 c = regionData.center; float r = regionData.radius;
            const int seg = 64; Vector3 prev = Vector3.zero;
            for (int i = 0; i <= seg; i++)
            {
                float a = i * Mathf.PI * 2f / seg;
                float x = c.x + Mathf.Cos(a) * r, z = c.z + Mathf.Sin(a) * r;
                var q = new Vector3(x, ZoneBase.EditorHeight(new Vector3(x, 0, z)) + 0.5f, z);
                if (i > 0) Gizmos.DrawLine(prev, q);
                prev = q;
            }
        }
#endif
    }
}
