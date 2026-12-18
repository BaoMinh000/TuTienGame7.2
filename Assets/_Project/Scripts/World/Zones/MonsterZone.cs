using UnityEngine;

namespace TuTien
{
    /// <summary>
    /// Khu sinh quái: sinh 'soLuong' con loài 'monster' trong hình tròn (hoặc vành khăn) của khu.
    /// Vùng có MonsterZone cho loài nào thì loài đó KHÔNG còn rải ngẫu nhiên khắp vùng theo RegionData.quai nữa
    /// (các loài chưa có khu vẫn rải như cũ).
    /// </summary>
    [AddComponentMenu("TuTien/Zone/Monster Zone")]
    public class MonsterZone : ZoneBase
    {
        public MonsterData monster;
        [Min(0)] public int soLuong = 3;
        [Tooltip("-1 = theo MonsterData / vùng.")] public int minTier = -1;
        [Tooltip("-1 = theo MonsterData / vùng.")] public int maxTier = -1;
        [Tooltip("Giây hồi sinh. 0 = theo MonsterData, rồi mặc định của spawner (25 s).")] public float respawnDelay = 0f;
        [Tooltip("Người chơi gần hơn bán kính này (m) thì quái của khu mới hoạt động. 0 = mặc định 160 m.")] public float activeRange = 0f;

        public bool IsValid { get { return monster != null && soLuong > 0; } }

        protected override Color GizmoColor { get { return new Color(0.95f, 0.25f, 0.2f); } }
        protected override string GizmoLabel { get { return "Quái: " + (monster != null ? monster.name : "(chưa gán)") + " x" + soLuong; } }
    }
}
