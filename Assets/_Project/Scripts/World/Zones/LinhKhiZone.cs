using System.Collections.Generic;
using UnityEngine;

namespace TuTien
{
    /// <summary>
    /// Khu linh khí (linh mạch, động phủ...). Nhỏ hơn một vùng; RegionManager.LinhKhiAt() xét các khu này trước.
    /// Chồng nhau: ưu tiên 'priority' cao hơn, bằng nhau thì khu nhỏ hơn. Ngoài mọi khu thì dùng hệ số của vùng như cũ.
    /// </summary>
    [AddComponentMenu("TuTien/Zone/Linh Khi Zone")]
    public class LinhKhiZone : ZoneBase
    {
        public enum Mode { Replace, Multiply }

        [Tooltip("Replace: thay hệ số linh khí của vùng bằng giá trị này. Multiply: nhân hệ số của vùng với giá trị này.")]
        public Mode mode = Mode.Replace;
        [Min(0f)] public float multiplier = 2f;
        public int priority = 0;
        [Tooltip("Giảm dần về hệ số vùng ở rìa khu (ngoài 35% bán kính) thay vì đổi đột ngột.")]
        public bool smoothEdge = true;

        static readonly List<LinhKhiZone> all = new List<LinhKhiZone>();
        void OnEnable() { if (!all.Contains(this)) all.Add(this); }
        void OnDisable() { all.Remove(this); }

        protected override Color GizmoColor { get { return new Color(0.4f, 0.6f, 1f); } }
        protected override string GizmoLabel { get { return "Linh khí " + (mode == Mode.Replace ? "= " : "x") + multiplier.ToString("0.##"); } }

        /// <summary>Áp các khu linh khí lên hệ số nền (của vùng / hoang dã) tại pos.</summary>
        public static float Apply(Vector3 pos, float baseValue)
        {
            LinhKhiZone best = null;
            for (int i = 0; i < all.Count; i++)
            {
                var z = all[i];
                if (z == null || !z.Contains(pos)) continue;
                if (best == null || z.priority > best.priority || (z.priority == best.priority && z.radius < best.radius)) best = z;
            }
            if (best == null) return baseValue;
            float target = best.mode == Mode.Replace ? best.multiplier : baseValue * best.multiplier;
            if (!best.smoothEdge) return target;
            Vector3 c = best.transform.position;
            float d = Vector2.Distance(new Vector2(pos.x, pos.z), new Vector2(c.x, c.z));
            float edge = best.radius * 0.35f;
            float k = edge > 0.01f ? Mathf.Clamp01((best.radius - d) / edge) : 1f;
            return Mathf.Lerp(baseValue, target, k);
        }
    }
}
