using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace TuTien
{
    /// <summary>
    /// Gốc của mọi "khu" đặt tay trong scene (quái, linh thú, mỏ/item, linh khí).
    /// Khu là hình tròn (hoặc vành khăn nếu minRadius > 0) quanh vị trí của object, đo trên mặt phẳng XZ.
    /// Khu thuộc vùng nào: lấy từ RegionZone cha; nếu không nằm dưới RegionZone thì xét theo vị trí (vùng chứa điểm đó).
    /// LƯU Ý: object khu và các object cha của nó nên để Scale = (1,1,1) vì quái/node sinh ra làm con của khu.
    /// </summary>
    public abstract class ZoneBase : MonoBehaviour
    {
        [Tooltip("Bán kính ngoài (mét).")]
        [Min(1f)] public float radius = 40f;
        [Tooltip("Bán kính trong (mét). > 0 = hình vành khăn, chừa lõi ở giữa (vd boss chỉ sinh ở vòng giữa vùng).")]
        [Min(0f)] public float minRadius = 0f;

        RegionData region;
        bool resolved;

        public Vector3 Center { get { return transform.position; } }

        /// <summary>Vùng chứa khu này (null nếu không xác định được).</summary>
        public RegionData Region
        {
            get
            {
                if (!resolved)
                {
                    resolved = true;
                    var rz = GetComponentInParent<RegionZone>();
                    if (rz != null) region = rz.regionData;
                    if (region == null) region = RegionAtPosition(transform.position);
                }
                return region;
            }
        }

        static RegionData RegionAtPosition(Vector3 p)
        {
            var db = GameDatabase.Instance;
            if (db == null || db.regions == null) return null;
            RegionData best = null; float bestD = float.MaxValue;
            foreach (var r in db.regions)
            {
                if (r == null) continue;
                float d = Vector2.Distance(new Vector2(p.x, p.z), new Vector2(r.center.x, r.center.z));
                if (d <= r.radius && d < bestD) { best = r; bestD = d; }
            }
            return best;
        }

        public bool Contains(Vector3 p)
        {
            float d = Vector2.Distance(new Vector2(p.x, p.z), new Vector2(transform.position.x, transform.position.z));
            return d <= radius && d >= minRadius;
        }

        /// <summary>Điểm ngẫu nhiên trên đất liền trong khu.</summary>
        public Vector3 RandomPoint()
        {
            float lo = Mathf.Min(minRadius, radius);
            return IslandWorld.RandomLandPoint(transform.position, lo, Mathf.Max(1f, radius));
        }

        /// <summary>Gắn vật thể sinh ra làm con của khu (giữ nguyên vị trí thế giới).</summary>
        public void Adopt(GameObject go)
        {
            if (go != null) go.transform.SetParent(transform, true);
        }

        // ------------------------------------------------------------------ Editor: gizmo + tiện ích
        protected abstract Color GizmoColor { get; }
        protected virtual string GizmoLabel { get { return name; } }

#if UNITY_EDITOR
        void OnDrawGizmos() { DrawZone(false); }
        void OnDrawGizmosSelected() { DrawZone(true); }

        void DrawZone(bool selected)
        {
            Color c = GizmoColor; c.a = selected ? 1f : 0.55f;
            Gizmos.color = c;
            Vector3 p = transform.position;
            DrawCircleOnTerrain(p, radius);
            if (minRadius > 0.5f) DrawCircleOnTerrain(p, Mathf.Min(minRadius, radius));
            Gizmos.DrawWireSphere(new Vector3(p.x, EditorHeight(p) + 1f, p.z), selected ? 1.5f : 0.8f);
            if (selected)
            {
                var style = new GUIStyle(EditorStyles.boldLabel); style.normal.textColor = c;
                Handles.Label(p + Vector3.up * 4f, GizmoLabel, style);
            }
        }

        static void DrawCircleOnTerrain(Vector3 center, float r)
        {
            const int seg = 48;
            Vector3 prev = Vector3.zero;
            for (int i = 0; i <= seg; i++)
            {
                float a = i * Mathf.PI * 2f / seg;
                float x = center.x + Mathf.Cos(a) * r, z = center.z + Mathf.Sin(a) * r;
                var q = new Vector3(x, EditorHeight(new Vector3(x, 0, z)) + 0.5f, z);
                if (i > 0) Gizmos.DrawLine(prev, q);
                prev = q;
            }
        }
#endif

        /// <summary>Độ cao mặt đất tại p (dùng được cả khi chưa Play). Không có Terrain thì lấy y của p.</summary>
        public static float EditorHeight(Vector3 p)
        {
#if UNITY_TERRAIN
            var t = Terrain.activeTerrain;
            if (t != null) return t.SampleHeight(p) + t.transform.position.y;
#endif
            return p.y;
        }
    }
}
