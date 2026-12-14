using System;
using System.Collections.Generic;
using UnityEngine;

namespace TuTien
{
    [Serializable]
    public struct StatBonus
    {
        public StatType stat;
        public float value;
        public ModifierType mod;
        public StatBonus(StatType s, float v, ModifierType m = ModifierType.Flat) { stat = s; value = v; mod = m; }
    }

    [CreateAssetMenu(menuName = "TuTien/Item", fileName = "Item")]
    public class ItemData : ScriptableObject
    {
        public string id;
        public string tenItem;
        public ItemType type;
        public DoHiem doHiem;
        [TextArea] public string moTa;
        public int maxStack = 99;
        public EquipSlot slot;
        [Header("Model trang bị")]
        public GameObject model;
        public Vector3 modelPos;
        public Vector3 modelRot;
        public float modelScale = 1f;
        [Tooltip("Model dành riêng cho nhân vật NỮ (vd SM_Ranger_Female). Để trống = dùng 'model'.")]
        public GameObject modelNu;
        [Tooltip("Trang bị dạng bộ nguyên (nhiều mảnh): chỉ lấy các mảnh SkinnedMeshRenderer có tên ở đây, vd SM_Ranger_Male_Shirt_01. Để trống = lấy hết. Tên Male/Female được coi như nhau.")]
        public string[] modelParts;
        [Tooltip("0 = giữ màu gốc. 0..1 = nhuộm model theo màu 'mau' của vật phẩm (dùng để phân biệt Kiếm Sắt / Linh Kiếm khi dùng chung 1 model).")]
        [Range(0f, 1f)] public float tintStrength;
        [Header("Vũ khí (tay trái / vỏ ở hông)")]
        [Tooltip("Vị trí / góc cầm khi ở TAY TRÁI.")]
        public Vector3 tayTraiPos;
        public Vector3 tayTraiRot;
        [Tooltip("Bật = khi không chiến đấu thì tra vào vỏ đeo ở hông. Tắt = luôn cầm trên tay (vd khiên).")]
        public bool coVo = true;
        [Tooltip("Quyết định động tác đánh. TuDong = đoán theo tên model. HaiTay không dùng chung với món tay trái.")]
        public KieuVuKhi kieuVuKhi;
        [Header("Icon túi đồ")]
        [Tooltip("Ảnh icon vẽ sẵn (ưu tiên cao nhất).")]
        public Texture2D icon;
        [Tooltip("Prefab dùng để chụp icon. Để trống = chụp từ chính 'model'.")]
        public GameObject iconPrefab;
        public List<StatBonus> bonuses = new List<StatBonus>();
        [Header("Hiệu ứng khi dùng")]
        public float hoiHP;
        public float expThuong;
        public float bonusDotPha;
        public float danDoc;                 // độc tích lũy khi dùng đan
        public float giaiDoc;                // giảm đan độc
        public string congPhapId;            // bí tịch: học công pháp
        public long giaBan = 10;
        public Color mau = Color.white;

        [Header("Thu thập trên bản đồ (tài nguyên)")]
        [Tooltip("Bật = vật phẩm này xuất hiện trên bản đồ thành điểm thu thập (đi tới gần là tự nhặt). Tắt = không bao giờ xuất hiện, kể cả khi vùng khai báo đặc sản.")]
        public bool canGather;
        [Tooltip("Số điểm thu thập rải ĐỀU ở mọi vùng. 0 = chỉ xuất hiện ở các vùng có khai báo vật phẩm này trong 'Dac San' của RegionData.")]
        public int nodesPerRegion = 4;
        [Tooltip("Số vật phẩm nhận được mỗi lần nhặt.")]
        public int gatherAmount = 1;
        [Tooltip("Tiền linh thạch nhận thêm mỗi lần nhặt (0 = không có).")]
        public long gatherLinhThach;
        [Tooltip("Số giây để điểm thu thập mọc lại.")]
        public float respawnTime = 45f;
        [Tooltip("Prefab riêng của điểm thu thập. Để trống = dùng rule trong WorldBootstrap, rồi danh sách chung, rồi hình khối tạm.")]
        public GameObject nodePrefab;

        public bool IsEquipment { get { return slot != EquipSlot.None; } }
        /// <summary>Đan dược. Cửa hàng NPC chỉ bán loại này; muốn biết có bấm DÙNG được không thì xem IsUsable.</summary>
        public bool IsConsumable { get { return type == ItemType.Pill; } }
        public bool HasUseEffect { get { return hoiHP > 0 || expThuong > 0 || bonusDotPha > 0 || danDoc > 0 || giaiDoc > 0; } }
        /// <summary>Dùng được từ túi đồ: đan dược, hoặc vật phẩm khác có hiệu ứng (vd linh thạch hấp thụ để tăng tu vi).</summary>
        public bool IsUsable { get { return IsConsumable || (!IsEquipment && !IsBook && !IsSocketGem && HasUseEffect); } }
        public bool IsSocketGem { get { return type == ItemType.Gem && slot == EquipSlot.None; } }
        public bool IsBook { get { return !string.IsNullOrEmpty(congPhapId); } }
    }
}
