using UnityEngine;

namespace TuTien
{
    public enum KieuVuKhi { TuDong, MotTay, HaiTay, TruongThuong, Khien, Nem }

    /// <summary>Clip theo loại vũ khí. Tạo tự động ở Resources/WeaponAnims (menu Tu Tien/7), sửa thoải mái trong Inspector.</summary>
    public class WeaponAnimSet : ScriptableObject
    {
        [System.Serializable]
        public class Entry
        {
            public KieuVuKhi kieu;
            public Gender gioiTinh;
            public AnimationClip danh;       // đòn thường
            public AnimationClip danhTrai;   // đòn tay trái (song kiếm)
            public AnimationClip thuThe;     // đứng thủ khi đang chiến đấu
        }

        public Entry[] entries = new Entry[0];

        public Entry Find(KieuVuKhi kieu, Gender g)
        {
            var want = g == Gender.Nu ? Gender.Nu : Gender.Nam;
            foreach (var e in entries) if (e.kieu == kieu && e.gioiTinh == want) return e;
            return null;
        }

        /// <summary>TuDong = đoán theo tên model / id.</summary>
        public static KieuVuKhi KindOf(ItemData item)
        {
            if (item.kieuVuKhi != KieuVuKhi.TuDong) return item.kieuVuKhi;
            string n = (item.id + " " + (item.model != null ? item.model.name : "")).ToLowerInvariant();
            if (n.Contains("hammer") || n.Contains("bua")) return KieuVuKhi.HaiTay;
            if (n.Contains("spear") || n.Contains("thuong_")) return KieuVuKhi.TruongThuong;
            if (n.Contains("shield") || n.Contains("khien")) return KieuVuKhi.Khien;
            if (n.Contains("bow") || n.Contains("cung")) return KieuVuKhi.Nem;
            return KieuVuKhi.MotTay;
        }
    }
}
