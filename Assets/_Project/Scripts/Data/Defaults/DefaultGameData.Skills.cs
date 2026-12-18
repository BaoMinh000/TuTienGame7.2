using System.Collections.Generic;
using UnityEngine;

namespace TuTien
{
    public static partial class DefaultGameData
    {
        // ---------------- Skill ----------------
        static SkillData SK(string id, string ten, NguHanh e, float heSo, float ll, float cd, float range, bool aoe, float radius, Color c)
        {
            var s = Make<SkillData>(id);
            s.id = id; s.tenSkill = ten; s.element = e; s.heSo = heSo; s.linhLucTieuHao = ll; s.hoiChieu = cd;
            s.tamXa = range; s.aoe = aoe; s.banKinh = radius; s.mau = c;
            return s;
        }

        static SkillData[] BuildSkills()
        {
            return new[]
            {
                SK("co_ban", "Quyền Cơ Bản", NguHanh.None, 1.0f, 0, 0.8f, 2.6f, false, 0, Color.white),
                SK("kim_phong_tram", "Kim Phong Trảm", NguHanh.Kim, 1.6f, 20, 3f, 3.5f, false, 0, new Color(1f, 0.9f, 0.4f)),
                SK("moc_thich", "Mộc Thích Thuật", NguHanh.Moc, 1.3f, 15, 2f, 7f, false, 0, new Color(0.4f, 0.9f, 0.3f)),
                SK("thuy_long_ba", "Thủy Long Ba", NguHanh.Thuy, 1.2f, 25, 5f, 7f, true, 4f, new Color(0.3f, 0.6f, 1f)),
                SK("hoa_cau", "Hỏa Cầu Thuật", NguHanh.Hoa, 1.8f, 30, 4f, 9f, false, 0, new Color(1f, 0.45f, 0.2f)),
                SK("tho_thuan_pha", "Thổ Thuẫn Phá", NguHanh.Tho, 1.4f, 20, 3f, 4f, false, 0, new Color(0.7f, 0.55f, 0.25f)),
                SK("loi_kich", "Lôi Kích", NguHanh.Loi, 2.2f, 40, 6f, 9f, false, 0, new Color(0.75f, 0.6f, 1f)),
                SK("bang_tru", "Băng Trụ Thuật", NguHanh.Bang, 1.7f, 28, 4f, 8f, false, 0, new Color(0.7f, 0.95f, 1f)),
                SK("phong_nhan", "Phong Nhận", NguHanh.Phong, 1.5f, 18, 2.5f, 7f, false, 0, new Color(0.75f, 1f, 0.85f)),
                SK("thien_dia_chan", "Thiên Địa Chấn", NguHanh.Thien, 2.0f, 45, 6f, 8f, true, 5f, Color.white),
                SK("tap_khi_pha", "Tạp Khí Phá", NguHanh.None, 1.3f, 15, 2.5f, 5f, false, 0, new Color(0.8f, 0.8f, 0.8f)),
            };
        }

        // ---------------- Công pháp ----------------
        static CongPhapData CP(string id, string ten, DoHiem rar, NguHanh e, float expBonus, string skillId, int minTier, long gia, string factionId, string mota, params StatBonus[] b)
        {
            var c = Make<CongPhapData>(id);
            c.id = id; c.tenCongPhap = ten; c.phamCap = rar; c.element = e; c.expBonus = expBonus; c.skillId = skillId;
            c.minTier = minTier; c.giaHoc = gia; c.factionId = factionId; c.moTa = mota; c.bonuses = new List<StatBonus>(b);
            return c;
        }

        static CongPhapData[] BuildCongPhap()
        {
            return new[]
            {
                CP("tho_nap_quyet", "Thổ Nạp Quyết", DoHiem.Common, NguHanh.None, 0.10f, "", 0, 0, "", "Công pháp nhập môn, ai cũng học được."),
                CP("bang_tam_quyet", "Băng Tâm Quyết", DoHiem.Rare, NguHanh.Thuy, 0.25f, "thuy_long_ba", 3, 800, "tuyet_son", "Trấn phái Tuyết Sơn Phái. Tâm tĩnh như băng.", new StatBonus(StatType.Thu, 10)),
                CP("hop_hoan_cong", "Hợp Hoan Công", DoHiem.Rare, NguHanh.Hoa, 0.25f, "hoa_cau", 3, 800, "hop_hoan", "Trấn phái Hợp Hoan Tông. Hỏa khí dồi dào.", new StatBonus(StatType.MaxHP, 60)),
                CP("thanh_moc_cong", "Thanh Mộc Trường Sinh Công", DoHiem.Rare, NguHanh.Moc, 0.25f, "moc_thich", 3, 800, "than_tien", "Trấn phái Thần Tiên Đạo. Sinh cơ bất tận.", new StatBonus(StatType.MaxHP, 100)),
                CP("ma_la_thien_cong", "Ma La Thiên Công", DoHiem.Rare, NguHanh.Kim, 0.30f, "kim_phong_tram", 3, 900, "ma_la", "Trấn phái Ma La Giáo. Sát khí nặng nề.", new StatBonus(StatType.Cong, 12), new StatBonus(StatType.CritDamage, 0.1f)),
                CP("loi_de_quyet", "Lôi Đế Quyết", DoHiem.Epic, NguHanh.Loi, 0.40f, "loi_kich", 8, 3000, "", "Công pháp dẫn lôi. Tìm trong Bí Cảnh.", new StatBonus(StatType.KhangThienKiep, 0.1f), new StatBonus(StatType.Cong, 30)),
                CP("thien_dia_quyet", "Thiên Địa Quyết", DoHiem.Legendary, NguHanh.Thien, 0.60f, "thien_dia_chan", 10, 10000, "", "Công pháp thượng cổ. Chỉ thấy trong Bí Cảnh.", new StatBonus(StatType.MaxHP, 500), new StatBonus(StatType.KhangThienKiep, 0.15f)),
            };
        }
    }
}
