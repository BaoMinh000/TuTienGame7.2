using System.Collections.Generic;
using UnityEngine;

namespace TuTien
{
    [CreateAssetMenu(menuName = "TuTien/Linh Thu", fileName = "LinhThu")]
    public class LinhThuData : ScriptableObject
    {
        public string id;
        public string tenLinhThu;
        public PhamCap phamCap;
        public LinhThuRole vaiTro;
        public NguHanh element;
        public float tocDoDi = 2f;
        public float tocDoChay = 6f;
        public float tocDoXoay = 180f;
        public float doCaoNhay = 3f;
        public int ngoTinh = 1;
        public float hp = 100;
        public Color mau = Color.white;
        public Vector3 kichThuoc = Vector3.one;
        public PrimitiveType hinhDang = PrimitiveType.Capsule;

        [Header("Mô tả & đặc trưng vùng")]
        [TextArea] public string moTa;
        [Tooltip("Mô tả ngắn đặc trưng (hiển thị cho người chơi).")] public string dacTrungMoTa;
        [Tooltip("Chỉ số cộng thêm cho chủ nhân khi khế ước (tăng theo cấp, tiến hóa và độ vui).")]
        public List<StatBonus> dacTrung = new List<StatBonus>();

        [Header("Model")]
        [Tooltip("Để trống = dùng prefab chung trong WorldBootstrap hoặc hình khối.")] public GameObject model;
        [Tooltip("Chiều cao model (mét). 0 = giữ nguyên kích thước gốc.")] public float chieuCao = 1f;
        public float scale = 1f;
        public float yaw;
        [Tooltip("Màu nhuộm để phân biệt các loài dùng chung 1 model.")] public Color mauNhuom = Color.white;
        [Range(0f, 1f)] public float tintStrength;

        [Header("Animation (clip lấy từ FBX)")]
        public AnimationClip clipDung;
        public AnimationClip clipDi;
        public AnimationClip clipChay;
    }
}
