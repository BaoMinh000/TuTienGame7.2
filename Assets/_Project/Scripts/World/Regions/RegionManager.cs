using UnityEngine;

namespace TuTien
{
    public class RegionManager : Singleton<RegionManager>
    {
        RegionData[] regions;
        public float wildernessMultiplier = 0.7f;
        /// <summary>Linh khí bên trong Bí Cảnh.</summary>
        public float biCanhMultiplier = 2.5f;

        public void Init() { regions = GameDatabase.Instance.regions; }

        static bool InBiCanh { get { return BiCanhSystem.HasInstance && BiCanhSystem.Instance.Active; } }

        /// <summary>Vùng chứa vị trí này. Trong Bí Cảnh (scene riêng) trả về null: toạ độ Bí Cảnh không thuộc vùng nào của đảo.</summary>
        public RegionData RegionAt(Vector3 pos)
        {
            if (InBiCanh) return null;
            if (regions == null) Init();
            RegionData best = null; float bd = float.MaxValue;
            foreach (var r in regions)
            {
                float d = Vector2.Distance(new Vector2(pos.x, pos.z), new Vector2(r.center.x, r.center.z));
                if (d <= r.radius && d < bd) { bd = d; best = r; }
            }
            return best;
        }

        public float LinhKhiAt(Vector3 pos)
        {
            if (InBiCanh) return biCanhMultiplier;
            var r = RegionAt(pos);
            float baseValue = r != null ? r.linhKhiMultiplier : wildernessMultiplier;
            return LinhKhiZone.Apply(pos, baseValue);   // khu linh khí đặt tay (linh mạch...) ưu tiên hơn hệ số vùng
        }
    }
}
