using System.Collections.Generic;
using UnityEngine;

namespace TuTien
{
    public static partial class DefaultGameData
    {
        // ---------------- Cảnh giới ----------------
        static CanhGioiData CG(string id, DaiCanhGioi dai, int order, string danh, long exp, float rate,
            float hp, float cong, float ll, float hoi, float kiepDmg, int kiepDot, int thoNguyen)
        {
            var c = Make<CanhGioiData>(id);
            c.id = id; c.daiCanhGioi = dai; c.thuTu = order; c.danhHieu = danh; c.expYeuCau = exp; c.tiLeDotPha = rate;
            c.bonusHP = hp; c.bonusCong = cong; c.linhLucToiDa = ll; c.hoiLinhLuc = hoi;
            c.thienKiepDamage = kiepDmg; c.thienKiepSoDot = kiepDot; c.thoNguyen = thoNguyen;
            return c;
        }

        static CanhGioiData[] BuildCanhGioi()
        {
            var l = new List<CanhGioiData>();
            // Luyện Khí (số liệu gốc)
            long[] exp = { 100, 200, 350, 550, 800, 1100, 1500, 2000, 2600, 3500 };
            float[] rate = { 1.0f, 0.95f, 0.90f, 0.85f, 0.80f, 0.75f, 0.70f, 0.65f, 0.60f, 0.50f };
            float[] hp = { 20, 45, 75, 115, 165, 225, 300, 400, 550, 750 };
            float[] cong = { 5, 12, 20, 30, 45, 65, 90, 120, 160, 210 };
            float[] ll = { 100, 150, 220, 300, 400, 550, 750, 1000, 1300, 1700 };
            float[] hoi = { 1, 1.5f, 2, 3, 4, 5.5f, 7, 10, 13, 17 };
            for (int i = 0; i < 10; i++)
                l.Add(CG("LuyenKhi_T" + (i + 1), DaiCanhGioi.LuyenKhi, i, "Tầng " + (i + 1), exp[i], rate[i], hp[i], cong[i], ll[i], hoi[i], 20, 3, 120));
            // Trúc Cơ (số liệu gốc, Trung kỳ chỉnh 0.35)
            l.Add(CG("TrucCo_So", DaiCanhGioi.TrucCo, 10, "Sơ Kỳ", 10000, 0.40f, 2000, 500, 5000, 50, 150, 5, 250));
            l.Add(CG("TrucCo_Trung", DaiCanhGioi.TrucCo, 11, "Trung Kỳ", 25000, 0.35f, 4500, 1200, 12000, 120, 150, 5, 250));
            l.Add(CG("TrucCo_Hau", DaiCanhGioi.TrucCo, 12, "Hậu Kỳ", 60000, 0.30f, 10000, 2800, 30000, 300, 150, 5, 250));
            // Kim Đan, Nguyên Anh (đề xuất mới, cần cân bằng lại khi test)
            l.Add(CG("KimDan_So", DaiCanhGioi.KimDan, 13, "Sơ Kỳ", 150000, 0.30f, 25000, 7000, 80000, 700, 500, 7, 500));
            l.Add(CG("KimDan_Trung", DaiCanhGioi.KimDan, 14, "Trung Kỳ", 350000, 0.28f, 50000, 14000, 180000, 1500, 500, 7, 500));
            l.Add(CG("KimDan_Hau", DaiCanhGioi.KimDan, 15, "Hậu Kỳ", 800000, 0.25f, 100000, 30000, 400000, 3200, 500, 7, 500));
            l.Add(CG("NguyenAnh_So", DaiCanhGioi.NguyenAnh, 16, "Sơ Kỳ", 2000000, 0.20f, 200000, 60000, 900000, 7000, 2000, 9, 1000));
            l.Add(CG("NguyenAnh_Trung", DaiCanhGioi.NguyenAnh, 17, "Trung Kỳ", 5000000, 0.18f, 400000, 120000, 2000000, 15000, 2000, 9, 1000));
            l.Add(CG("NguyenAnh_Hau", DaiCanhGioi.NguyenAnh, 18, "Hậu Kỳ", 12000000, 0.15f, 800000, 250000, 5000000, 32000, 2000, 9, 1000));
            // Hóa Thần (đề xuất mới). Hậu kỳ đỉnh: Phi Thăng, kiếp nạn lớn nhất.
            l.Add(CG("HoaThan_So", DaiCanhGioi.HoaThan, 19, "Sơ Kỳ", 30000000, 0.12f, 1600000, 550000, 12000000, 70000, 6000, 12, 2000));
            l.Add(CG("HoaThan_Trung", DaiCanhGioi.HoaThan, 20, "Trung Kỳ", 70000000, 0.10f, 3200000, 1100000, 28000000, 150000, 6000, 12, 2000));
            l.Add(CG("HoaThan_Hau", DaiCanhGioi.HoaThan, 21, "Hậu Kỳ", 160000000, 0.08f, 6500000, 2400000, 70000000, 330000, 6000, 12, 2000));
            return l.ToArray();
        }

        // ---------------- Linh căn ----------------
        static LinhCanData LC(string id, string ten, NguHanh type, DoHiem rar, float toc, float dotPha, float cong, float thu, float hp,
            float critR, float critD, float tile, Color mau, bool autoRegen = false, float khangKiep = 0f, bool dotPhaNhanh = false, string mota = "")
        {
            var d = Make<LinhCanData>(id);
            d.id = id; d.tenLinhCan = ten; d.type = type; d.rarity = rar; d.tocDoTuLuyenMultiplier = toc; d.bonusTiLeDotPha = dotPha;
            d.bonusCong = cong; d.bonusThu = thu; d.bonusHP = hp; d.bonusCritRate = critR; d.bonusCritDamage = critD;
            d.tiLeXuatHien = tile; d.mau = mau; d.coHoiPhucTuDong = autoRegen; d.khangThienKiep = khangKiep;
            d.coDotPhaNhanh = dotPhaNhanh; d.moTa = mota;
            return d;
        }

        static LinhCanData[] BuildLinhCan()
        {
            return new[]
            {
                LC("tap", "Tạp Linh Căn", NguHanh.None, DoHiem.Common, 0.6f, -0.10f, 2, 2, 5, 0, 0, 0.50f, new Color(0.7f, 0.7f, 0.7f), mota: "Nhiều hành lẫn lộn, tu luyện chậm."),
                LC("moc", "Mộc Linh Căn", NguHanh.Moc, DoHiem.Uncommon, 1.0f, 0.07f, 6, 10, 30, 0, 0, 0.125f, new Color(0.3f, 0.8f, 0.3f), autoRegen: true, mota: "Sinh cơ dồi dào, tự hồi phục."),
                LC("tho", "Thổ Linh Căn", NguHanh.Tho, DoHiem.Uncommon, 0.9f, 0.05f, 5, 20, 50, 0, 0, 0.125f, new Color(0.7f, 0.55f, 0.25f), mota: "Phòng thủ vững chắc."),
                LC("kim", "Kim Linh Căn", NguHanh.Kim, DoHiem.Rare, 1.15f, 0.10f, 12, 5, 15, 0.15f, 0.25f, 0.05f, new Color(0.95f, 0.85f, 0.3f), mota: "Sắc bén, tỷ lệ chí mạng cao."),
                LC("thuy", "Thủy Linh Căn", NguHanh.Thuy, DoHiem.Rare, 1.1f, 0.08f, 8, 8, 20, 0.05f, 0.1f, 0.05f, new Color(0.3f, 0.6f, 1f), autoRegen: true, mota: "Linh hoạt, hồi phục tự động."),
                LC("hoa", "Hỏa Linh Căn", NguHanh.Hoa, DoHiem.Rare, 1.2f, 0.10f, 15, 2, 10, 0.10f, 0.20f, 0.05f, new Color(1f, 0.4f, 0.2f), khangKiep: 0.05f, mota: "Công kích mạnh, kháng thiên kiếp nhẹ."),
                LC("loi", "Lôi Linh Căn (Dị)", NguHanh.Loi, DoHiem.Epic, 1.4f, 0.15f, 18, 8, 40, 0.12f, 0.30f, 0.03f, new Color(0.7f, 0.5f, 1f), khangKiep: 0.15f, mota: "Dị linh căn, thân cận thiên kiếp."),
                LC("bang", "Băng Linh Căn (Dị)", NguHanh.Bang, DoHiem.Epic, 1.35f, 0.14f, 14, 12, 50, 0.08f, 0.20f, 0.025f, new Color(0.6f, 0.9f, 1f), autoRegen: true, khangKiep: 0.10f, mota: "Dị linh căn của Thủy, đóng băng kẻ địch."),
                LC("phong", "Phong Linh Căn (Dị)", NguHanh.Phong, DoHiem.Epic, 1.3f, 0.12f, 16, 6, 30, 0.14f, 0.30f, 0.025f, new Color(0.7f, 1f, 0.8f), mota: "Dị linh căn của Mộc, nhanh và sắc bén."),
                LC("thien", "Thiên Linh Căn", NguHanh.Thien, DoHiem.Legendary, 2.0f, 0.30f, 25, 20, 100, 0.20f, 0.50f, 0.02f, new Color(1f, 1f, 1f), autoRegen: true, khangKiep: 0.30f, dotPhaNhanh: true, mota: "Vạn người có một. Đột phá nhanh."),
            };
        }
    }
}
