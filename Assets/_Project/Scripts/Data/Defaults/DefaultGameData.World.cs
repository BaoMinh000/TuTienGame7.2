using System.Collections.Generic;
using UnityEngine;

namespace TuTien
{
    public static partial class DefaultGameData
    {
        // ---------------- Linh thú ----------------
        static LinhThuData LT(string id, string ten, PhamCap cap, LinhThuRole role, NguHanh e, float walk, float run, float rot, float jump, int ngo, float hp, Color c, Vector3 size, PrimitiveType shape)
        {
            var t = Make<LinhThuData>(id);
            t.id = id; t.tenLinhThu = ten; t.phamCap = cap; t.vaiTro = role; t.element = e; t.tocDoDi = walk; t.tocDoChay = run;
            t.tocDoXoay = rot; t.doCaoNhay = jump; t.ngoTinh = ngo; t.hp = hp; t.mau = c; t.kichThuoc = size; t.hinhDang = shape;
            return t;
        }

        static LinhThuData[] BuildLinhThu()
        {
            return new[]
            {
                LT("Chicken_001", "Kim Hỏa Linh Kê", PhamCap.PhamThu, LinhThuRole.HoTro, NguHanh.Hoa, 1.5f, 4f, 220, 2f, 1, 50, new Color(1f, 0.6f, 0.2f), new Vector3(0.5f, 0.5f, 0.5f), PrimitiveType.Sphere),
                LT("Deer_001", "Thất Tinh Thụy Lộc", PhamCap.LinhThu, LinhThuRole.ThuCuoi, NguHanh.Moc, 3f, 8f, 140, 5f, 4, 150, new Color(0.8f, 0.6f, 0.4f), new Vector3(0.8f, 0.9f, 1.4f), PrimitiveType.Capsule),
                LT("Dog_001", "Hắc Nguyệt Linh Khuyển", PhamCap.PhamThu, LinhThuRole.ChienDau, NguHanh.Kim, 2.5f, 7f, 200, 6.5f, 2, 120, new Color(0.15f, 0.15f, 0.2f), new Vector3(0.6f, 0.6f, 0.9f), PrimitiveType.Capsule),
                LT("Horse_001", "Xích Tinh Linh Mã", PhamCap.LinhThu, LinhThuRole.ThuCuoi, NguHanh.Hoa, 4f, 12f, 130, 5f, 3, 250, new Color(0.7f, 0.2f, 0.1f), new Vector3(0.9f, 1.1f, 1.8f), PrimitiveType.Capsule),
                LT("Kitty_001", "U Minh Linh Miêu", PhamCap.LinhThu, LinhThuRole.ChienDau, NguHanh.Thuy, 2f, 9f, 250, 8f, 5, 100, new Color(0.4f, 0.2f, 0.6f), new Vector3(0.5f, 0.5f, 0.8f), PrimitiveType.Capsule),
                LT("Penguin_001", "Thiên Băng Linh Điểu", PhamCap.TienThu, LinhThuRole.PhongThu, NguHanh.Thuy, 1f, 3f, 90, 1f, 7, 400, new Color(0.7f, 0.9f, 1f), new Vector3(0.8f, 1f, 0.8f), PrimitiveType.Capsule),
            };
        }

        // ---------------- Môn phái ----------------
        static FactionData FA(string id, string ten, FactionAlignment al, NguHanh e, Color c, string congPhap, string home, params RelationEntry[] rel)
        {
            var f = Make<FactionData>(id);
            f.id = id; f.tenPhai = ten; f.alignment = al; f.nguHanhChuDao = e; f.mau = c; f.congPhapTranPhai = congPhap; f.homeRegionId = home;
            f.quanHeBanDau = new List<RelationEntry>(rel);
            return f;
        }

        static RelationEntry R(string id, int v) { return new RelationEntry { factionId = id, value = v }; }

        static FactionData[] BuildFactions()
        {
            return new[]
            {
                FA("tuyet_son", "Tuyết Sơn Phái", FactionAlignment.Chinh, NguHanh.Thuy, new Color(0.6f, 0.85f, 1f), "Băng Tâm Quyết", "bac_mang_hoang", R("hop_hoan", -60), R("than_tien", 50), R("ma_la", -30)),
                FA("hop_hoan", "Hợp Hoan Tông", FactionAlignment.Ta, NguHanh.Hoa, new Color(0.8f, 0.3f, 0.8f), "Hợp Hoan Công", "nam_cuong_dam_lay", R("tuyet_son", -60), R("ma_la", 30), R("than_tien", -20)),
                FA("than_tien", "Thần Tiên Đạo", FactionAlignment.Chinh, NguHanh.Moc, new Color(0.4f, 0.9f, 0.4f), "Thanh Mộc Trường Sinh Công", "dong_thuong_manh", R("tuyet_son", 50), R("ma_la", -60), R("hop_hoan", -20)),
                FA("ma_la", "Ma La Giáo", FactionAlignment.Ta, NguHanh.Kim, new Color(0.9f, 0.75f, 0.2f), "Ma La Thiên Công", "tay_thach_hoang_mac", R("than_tien", -60), R("hop_hoan", 30), R("tuyet_son", -30)),
            };
        }

        // ---------------- Vùng ----------------
        static RegionData RG(string id, string ten, string canh, float linhKhi, Vector3 center, float radius, int minT, int maxT, NguHanh e, string quai, Color c, int soQuai)
        {
            var r = Make<RegionData>(id);
            r.id = id; r.tenVung = ten; r.canhGioiDeNghi = canh; r.linhKhiMultiplier = linhKhi; r.center = center; r.radius = radius;
            r.minTier = minT; r.maxTier = maxT; r.monsterElement = e; r.monsterName = quai; r.mau = c; r.soLuongQuai = soQuai;
            return r;
        }

        static RegionData[] BuildRegions()
        {
            return new[]
            {
                RG("trung_chau", "Trung Chứng Thần Châu", "Luyện Khí", 1.0f, new Vector3(140, 0, -120), 250, 0, 3, NguHanh.None, "Dã Thú", new Color(0.45f, 0.7f, 0.4f), 8),
                RG("dong_thuong_manh", "Thương Mãnh Đại Lục", "Luyện Khí - Trúc Cơ", 1.4f, new Vector3(700, 0, 250), 250, 2, 7, NguHanh.Moc, "Mộc Yêu", new Color(0.2f, 0.6f, 0.3f), 9),
                RG("bac_mang_hoang", "Mang Hoang Bắc Địa", "Trúc Cơ - Kim Đan", 1.8f, new Vector3(-1200, 0, 500), 250, 8, 11, NguHanh.Thuy, "Băng Yêu", new Color(0.7f, 0.85f, 1f), 9),
                RG("tay_thach_hoang_mac", "Tây Thạch Hoang Mạc", "Kim Đan", 2.2f, new Vector3(-1450, 0, -190), 250, 10, 13, NguHanh.Kim, "Sa Yêu", new Color(0.85f, 0.75f, 0.45f), 9),
                RG("nam_cuong_dam_lay", "Nam Cương Đầm Lầy", "Kim Đan - Nguyên Anh", 3.0f, new Vector3(100, 0, -700), 250, 13, 16, NguHanh.Hoa, "Độc Hỏa Yêu", new Color(0.6f, 0.35f, 0.5f), 9),
            };
        }
    }
}
