using System.Collections.Generic;
using UnityEngine;

namespace TuTien
{
    public static partial class DefaultGameData
    {
        // ---------------- Item ----------------
        static ItemData IT(string id, string ten, ItemType type, DoHiem r, EquipSlot slot, string mota, long gia, Color c, params StatBonus[] b)
        {
            var i = Make<ItemData>(id);
            i.id = id; i.tenItem = ten; i.type = type; i.doHiem = r; i.slot = slot; i.moTa = mota; i.giaBan = gia; i.mau = c;
            i.bonuses = new List<StatBonus>(b);
            if (slot != EquipSlot.None) i.maxStack = 1;
            return i;
        }

        static ItemData[] BuildItems()
        {
            var list = new List<ItemData>();
            list.Add(IT("kiem_sat", "Kiếm Sắt", ItemType.Weapon, DoHiem.Common, EquipSlot.VuKhi, "Thanh kiếm sắt cho tu sĩ nhập môn.", 80, Color.gray, new StatBonus(StatType.Cong, 8)));
            list.Add(IT("kiem_linh", "Linh Kiếm", ItemType.Weapon, DoHiem.Uncommon, EquipSlot.VuKhi, "Kiếm đúc từ linh thiết.", 400, new Color(0.4f, 0.8f, 1f), new StatBonus(StatType.Cong, 25), new StatBonus(StatType.CritRate, 0.03f)));
            list.Add(IT("mu_vai", "Mũ Vải", ItemType.Head, DoHiem.Common, EquipSlot.Dau, "Mũ vải thô.", 30, Color.gray, new StatBonus(StatType.Thu, 2)));
            list.Add(IT("ao_vai", "Áo Vải", ItemType.Body, DoHiem.Common, EquipSlot.Ao, "Áo vải thô.", 40, Color.gray, new StatBonus(StatType.Thu, 4), new StatBonus(StatType.MaxHP, 20)));
            list.Add(IT("quan_vai", "Quần Vải", ItemType.Legs, DoHiem.Common, EquipSlot.Quan, "Quần vải thô.", 30, Color.gray, new StatBonus(StatType.Thu, 3)));
            list.Add(IT("giay_co", "Giày Cỏ", ItemType.Boots, DoHiem.Common, EquipSlot.Giay, "Giày cỏ nhẹ.", 30, Color.gray, new StatBonus(StatType.Toc, 1), new StatBonus(StatType.NeTranh, 0.02f)));
            list.Add(IT("nhan_linh", "Linh Nhẫn", ItemType.Ring, DoHiem.Uncommon, EquipSlot.Nhan1, "Nhẫn chứa linh khí.", 300, new Color(0.5f, 1f, 0.7f), new StatBonus(StatType.MaxLinhLuc, 80)));
            list.Add(IT("ngoc_may_man", "Ngọc May Mắn", ItemType.Gem, DoHiem.Rare, EquipSlot.Ngoc, "Ngọc tăng vận may.", 600, new Color(1f, 0.8f, 0.9f), new StatBonus(StatType.MayMan, 10)));
            list.Add(IT("ao_choang", "Áo Choàng", ItemType.Body, DoHiem.Epic, EquipSlot.AoChoang, "Áo choàng thêu linh văn.", 900, new Color(0.7f, 0.4f, 1f), new StatBonus(StatType.Thu, 8), new StatBonus(StatType.NeTranh, 0.03f)));
            list.Add(IT("ba_lo", "Ba Lô Du Hiệp", ItemType.Misc, DoHiem.Rare, EquipSlot.BaLo, "Hành trang của kẻ lãng du.", 500, new Color(0.6f, 0.45f, 0.25f), new StatBonus(StatType.MaxHP, 60)));
            list.Add(IT("doan_kiem", "Đoản Kiếm", ItemType.Weapon, DoHiem.Uncommon, EquipSlot.TayTrai, "Đoản kiếm cầm tay trái.", 200, Color.gray, new StatBonus(StatType.Cong, 6), new StatBonus(StatType.CritRate, 0.02f)));
            list.Add(IT("bua_sat", "Thiết Chùy", ItemType.Weapon, DoHiem.Uncommon, EquipSlot.VuKhi, "Búa sắt nặng, cầm hai tay.", 350, Color.gray, new StatBonus(StatType.Cong, 30)));
            var hoiHuyet = IT("hoi_huyet_dan", "Hồi Huyết Đan", ItemType.Pill, DoHiem.Common, EquipSlot.None, "Hồi 150 sinh lực.", 40, new Color(1f, 0.4f, 0.4f)); hoiHuyet.hoiHP = 150; hoiHuyet.danDoc = 3; list.Add(hoiHuyet);
            var tuKhi = IT("tu_khi_dan", "Tụ Khí Đan", ItemType.Pill, DoHiem.Uncommon, EquipSlot.None, "Tăng 200 tu vi.", 120, new Color(0.5f, 0.8f, 1f)); tuKhi.expThuong = 200; tuKhi.danDoc = 8; list.Add(tuKhi);
            var trucCo = IT("truc_co_dan", "Trúc Cơ Đan", ItemType.Pill, DoHiem.Rare, EquipSlot.None, "Tăng 20% tỷ lệ đột phá lần tới.", 800, new Color(1f, 0.9f, 0.4f)); trucCo.bonusDotPha = 0.2f; trucCo.danDoc = 15; list.Add(trucCo);
            list.Add(IT("yeu_dan", "Yêu Đan", ItemType.Material, DoHiem.Uncommon, EquipSlot.None, "Nội đan của yêu thú.", 25, new Color(1f, 0.7f, 0.3f)));
            var linhThao = IT("linh_thao", "Linh Thảo", ItemType.Material, DoHiem.Common, EquipSlot.None, "Thảo dược chứa linh khí.", 10, new Color(0.4f, 1f, 0.5f));
            Gather(linhThao, 8, 1, 8, 45f); list.Add(linhThao);   // rải đều 8 điểm/vùng, +8 linh thạch mỗi lần nhặt
            // Linh thạch hạ: chỉ có ở vùng đặc sản (nodesPerRegion = 0), bán được hoặc hấp thụ tăng tu vi
            var linhThachHa = IT("linh_thach_ha", "Linh thạch hạ", ItemType.Treasure, DoHiem.Common, EquipSlot.None, "Viên linh thạch phẩm chất thấp, chứa chút linh khí. Bán lấy tiền hoặc hấp thụ để tăng tu vi.", 10, new Color(0.45f, 0.75f, 1f));
            linhThachHa.expThuong = 25f;
            Gather(linhThachHa, 0, 2, 0, 60f); list.Add(linhThachHa);
            var giaiDoc = IT("giai_doc_dan", "Giải Độc Đan", ItemType.Pill, DoHiem.Uncommon, EquipSlot.None, "Giảm 40 đan độc.", 90, new Color(0.6f, 1f, 0.6f)); giaiDoc.giaiDoc = 40; list.Add(giaiDoc);
            list.Add(IT("ngoc_hoa", "Hỏa Linh Ngọc", ItemType.Gem, DoHiem.Uncommon, EquipSlot.None, "Khảm vào trang bị: +6 Công.", 150, new Color(1f, 0.4f, 0.2f), new StatBonus(StatType.Cong, 6)));
            list.Add(IT("ngoc_tho", "Thổ Linh Ngọc", ItemType.Gem, DoHiem.Uncommon, EquipSlot.None, "Khảm vào trang bị: +6 Thủ.", 150, new Color(0.7f, 0.55f, 0.25f), new StatBonus(StatType.Thu, 6)));
            list.Add(IT("ngoc_moc", "Mộc Linh Ngọc", ItemType.Gem, DoHiem.Uncommon, EquipSlot.None, "Khảm vào trang bị: +40 HP.", 150, new Color(0.3f, 0.8f, 0.3f), new StatBonus(StatType.MaxHP, 40)));
            list.Add(IT("ngoc_thuy", "Thủy Linh Ngọc", ItemType.Gem, DoHiem.Uncommon, EquipSlot.None, "Khảm vào trang bị: +60 Linh lực.", 150, new Color(0.3f, 0.6f, 1f), new StatBonus(StatType.MaxLinhLuc, 60)));
            list.Add(IT("ngoc_kim", "Kim Linh Ngọc", ItemType.Gem, DoHiem.Rare, EquipSlot.None, "Khảm vào trang bị: +3% Bạo kích.", 320, new Color(0.95f, 0.85f, 0.3f), new StatBonus(StatType.CritRate, 0.03f)));
            var bt1 = IT("bi_tich_thien_dia", "Bí Tịch: Thiên Địa Quyết", ItemType.Misc, DoHiem.Legendary, EquipSlot.None, "Học công pháp Thiên Địa Quyết.", 5000, new Color(1f, 0.9f, 0.5f)); bt1.congPhapId = "thien_dia_quyet"; bt1.maxStack = 1; list.Add(bt1);
            var bt2 = IT("bi_tich_loi_de", "Bí Tịch: Lôi Đế Quyết", ItemType.Misc, DoHiem.Epic, EquipSlot.None, "Học công pháp Lôi Đế Quyết.", 2500, new Color(0.75f, 0.6f, 1f)); bt2.congPhapId = "loi_de_quyet"; bt2.maxStack = 1; list.Add(bt2);
            return list.ToArray();
        }

        /// <summary>Bật thu thập trên bản đồ cho vật phẩm: số điểm/vùng (0 = chỉ vùng đặc sản), số lượng mỗi lần nhặt, tiền kèm theo, giây hồi sinh.</summary>
        static void Gather(ItemData it, int nodesPerRegion, int amount, long linhThach, float respawn)
        {
            it.canGather = true; it.nodesPerRegion = nodesPerRegion; it.gatherAmount = amount; it.gatherLinhThach = linhThach; it.respawnTime = respawn;
        }

        static void Specialty(GameDatabase db, string regionId, string itemId, int count)
        {
            RegionData r = null; ItemData it = null;
            foreach (var x in db.regions) if (x.id == regionId) r = x;
            foreach (var x in db.items) if (x.id == itemId) it = x;
            if (r == null || it == null) return;
            r.dacSan.Add(new RegionResource { item = it, soLuong = count });
        }

        /// <summary>Đặc sản mặc định của từng vùng. Muốn đổi: sửa ở đây rồi chạy lại menu "Tạo lại dữ liệu", hoặc chỉnh trực tiếp trong asset Region.</summary>
        static void ApplyRegionResources(GameDatabase db)
        {
            Specialty(db, "trung_chau", "linh_thach_ha", 4);              // khởi đầu: có sẵn đá để bán/hấp thụ
            Specialty(db, "dong_thuong_manh", "linh_thao", 14);           // rừng Mộc: thảo dược dày đặc
            Specialty(db, "bac_mang_hoang", "linh_thao", 5);              // băng giá: thảo dược thưa
            Specialty(db, "tay_thach_hoang_mac", "linh_thach_ha", 8);     // "Thạch" hoang mạc: nhiều đá
            Specialty(db, "tay_thach_hoang_mac", "linh_thao", 2);         // khô cằn: ít thảo dược
            Specialty(db, "nam_cuong_dam_lay", "linh_thao", 12);          // đầm lầy ẩm ướt: nhiều thảo dược
        }
    }
}
