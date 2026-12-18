using UnityEngine;

namespace TuTien
{
    /// <summary>Khu linh thú hoang dã. Loài nào đã có LinhThuZone trong vùng thì không rải ngẫu nhiên khắp vùng nữa.</summary>
    [AddComponentMenu("TuTien/Zone/Linh Thu Zone")]
    public class LinhThuZone : ZoneBase
    {
        public LinhThuData linhThu;
        [Min(0)] public int soLuong = 1;
        [Range(0f, 1f)] [Tooltip("Thú hiếm: mỗi con chỉ xuất hiện với xác suất này.")] public float tyLe = 1f;

        protected override Color GizmoColor { get { return new Color(0.35f, 0.85f, 0.95f); } }
        protected override string GizmoLabel { get { return "Linh thú: " + (linhThu != null ? linhThu.name : "(chưa gán)") + " x" + soLuong; } }

        public int Spawn()
        {
            if (linhThu == null) { Debug.LogWarning("[LinhThuZone] '" + name + "' chưa gán LinhThuData.", this); return 0; }
            int n = 0;
            for (int i = 0; i < soLuong; i++)
            {
                if (Random.value > tyLe) continue;
                Adopt(CharacterFactory.CreateLinhThu(linhThu, RandomPoint()));
                n++;
            }
            return n;
        }
    }
}
