using System;
using System.Collections.Generic;
using UnityEngine;

namespace TuTien
{
    /// <summary>Tính cách của quái.</summary>
    public enum HanhViQuai
    {
        [Tooltip("Thấy người là đánh (mặc định).")] HungHan,
        [Tooltip("Hiền: chỉ phản công kẻ đã đánh mình.")] TrungLap,
        [Tooltip("Đi bầy: một con phát hiện mục tiêu thì cả bầy lao vào.")] BayDan
    }

    /// <summary>Một dòng rơi đồ riêng của loài quái (cộng thêm vào phần rơi mặc định).</summary>
    [Serializable]
    public class MonsterDrop
    {
        public ItemData item;
        [Range(0f, 1f)] public float tyLe = 0.1f;
        public int min = 1;
        public int max = 1;
    }

    /// <summary>
    /// Một loài quái: tên, mô tả, model, chỉ số, tính cách, đồ rơi.
    /// Gắn vào RegionData.quai để vùng đó sinh ra loài này.
    /// </summary>
    [CreateAssetMenu(menuName = "TuTien/Monster", fileName = "Monster")]
    public class MonsterData : ScriptableObject
    {
        public string id;
        public string tenQuai = "Yêu thú";
        [TextArea] public string moTa;
        [Tooltip("None = dùng ngũ hành của vùng.")]
        public NguHanh nguHanh = NguHanh.None;
        public HanhViQuai hanhVi = HanhViQuai.HungHan;
        [Tooltip("Boss: chỉ sinh ở vòng giữa vùng, to hơn, hồi sinh lâu, nhãn màu vàng.")]
        public bool laBoss;

        [Header("Chỉ số (nhân với chỉ số gốc theo cảnh giới)")]
        public float hpMul = 1f;
        public float congMul = 1f;
        public float thuMul = 1f;
        public float speedMul = 1f;
        public float expMul = 1f;
        public float linhThachMul = 1f;
        public float aggroRadius = 10f;
        public float attackRange = 2f;
        public float attackInterval = 1.4f;

        [Header("Cảnh giới")]
        [Tooltip("-1 = lấy theo vùng.")] public int minTier = -1;
        [Tooltip("-1 = lấy theo vùng.")] public int maxTier = -1;
        [Tooltip("Cộng thêm sau khi random (dùng cho tinh anh / boss).")] public int tierBonus;
        [Tooltip("Giây hồi sinh. 0 = theo mặc định của vùng.")] public float respawnDelay;

        [Header("Model")]
        [Tooltip("Để trống = hình cầu màu 'mau'.")] public GameObject model;
        [Tooltip("Chiều cao model (mét) trước khi nhân hệ số cảnh giới. 0 = giữ nguyên kích thước gốc.")]
        public float chieuCao = 1f;
        [Tooltip("Hệ số to nhỏ thêm.")] public float scale = 1f;
        [Tooltip("Xoay model quanh trục Y (độ) nếu model nhìn lệch hướng.")] public float yaw;
        [Tooltip("Màu nhuộm để phân biệt các loài dùng chung 1 model.")] public Color mauNhuom = Color.white;
        [Range(0f, 1f)] public float tintStrength = 0.6f;
        [Tooltip("Màu khi không có model (hình cầu).")] public Color mau = Color.gray;

        [Header("Animation (clip lấy từ FBX, không cần Animator Controller)")]
        public AnimationClip clipDung;
        public AnimationClip clipDi;
        public AnimationClip clipChay;

        [Header("Đồ rơi riêng")]
        public List<MonsterDrop> drops = new List<MonsterDrop>();
    }
}
