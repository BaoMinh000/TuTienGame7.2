using NUnit.Framework;
using UnityEngine;

namespace TuTien.Tests
{
    public class CoreFormulaTests
    {
        [Test]
        public void NguHanh_KhacVaSinh_DungChuKy()
        {
            Assert.AreEqual(NguHanh.Moc, ElementChart.Khac(NguHanh.Kim));
            Assert.AreEqual(NguHanh.Tho, ElementChart.Khac(NguHanh.Moc));
            Assert.AreEqual(NguHanh.Thuy, ElementChart.Khac(NguHanh.Tho));
            Assert.AreEqual(NguHanh.Hoa, ElementChart.Khac(NguHanh.Thuy));
            Assert.AreEqual(NguHanh.Kim, ElementChart.Khac(NguHanh.Hoa));
            Assert.AreEqual(NguHanh.Hoa, ElementChart.Sinh(NguHanh.Moc));
            Assert.AreEqual(NguHanh.Moc, ElementChart.DuocSinhBoi(NguHanh.Hoa));
        }

        [Test]
        public void NguHanh_HeSoSatThuong()
        {
            Assert.AreEqual(1.3f, ElementChart.Multiplier(NguHanh.Hoa, NguHanh.Kim), 0.001f);
            Assert.AreEqual(0.8f, ElementChart.Multiplier(NguHanh.Kim, NguHanh.Hoa), 0.001f);
            Assert.AreEqual(1f, ElementChart.Multiplier(NguHanh.Kim, NguHanh.Thien), 0.001f);
        }

        [Test]
        public void LinhCan_TongTiLeMacDinh_ChuanHoaVe1()
        {
            var db = DefaultGameData.CreateDatabase();
            float sum = 0;
            foreach (var l in db.linhCan) sum += l.tiLeXuatHien;
            Assert.AreEqual(1f, sum, 0.001f);
        }

        [Test]
        public void LinhCanRoller_PhanBoGanDungTrongSo()
        {
            var db = DefaultGameData.CreateDatabase();
            var rng = new System.Random(123);
            int tap = 0, n = 20000;
            for (int i = 0; i < n; i++) if (LinhCanRoller.Roll(db.linhCan, rng).id == "tap") tap++;
            Assert.AreEqual(0.5f, tap / (float)n, 0.02f);
        }

        [Test]
        public void CanhGioi_ThuTuVaExpTangDan()
        {
            var db = DefaultGameData.CreateDatabase();
            for (int i = 1; i < db.canhGioi.Length; i++)
            {
                Assert.Greater(db.canhGioi[i].thuTu, db.canhGioi[i - 1].thuTu);
                Assert.GreaterOrEqual(db.canhGioi[i].expYeuCau, db.canhGioi[i - 1].expYeuCau);
            }
        }

        [Test]
        public void TiLeDotPha_BiChanTrongKhoang01()
        {
            Assert.AreEqual(1f, CultivationSystem.SuccessChance(0.95f, 0.3f, 0.2f, 0.1f, false), 0.0001f);
            Assert.AreEqual(0f, CultivationSystem.SuccessChance(0.0f, -0.1f, 0f, 0f, true), 0.0001f);
            Assert.AreEqual(0.5f, CultivationSystem.SuccessChance(0.5f, 0f, 0f, 0f, false), 0.0001f);
        }

        [Test]
        public void CharacterStat_FlatPercentAdd_DungThuTu()
        {
            var s = new CharacterStat(100f);
            s.AddModifier(new StatModifier(50f, ModifierType.Flat));
            s.AddModifier(new StatModifier(0.1f, ModifierType.PercentAdd));
            s.AddModifier(new StatModifier(0.1f, ModifierType.PercentAdd));
            s.AddModifier(new StatModifier(0.5f, ModifierType.PercentMult));
            // (100+50) * (1+0.2) * 1.5 = 270
            Assert.AreEqual(270f, s.Value, 0.01f);
        }

        [Test]
        public void CharacterStat_GoModifierTheoNguon()
        {
            var src = new object();
            var s = new CharacterStat(10f);
            s.AddModifier(new StatModifier(5f, ModifierType.Flat, src));
            Assert.AreEqual(15f, s.Value, 0.01f);
            s.RemoveAllModifiersFromSource(src);
            Assert.AreEqual(10f, s.Value, 0.01f);
        }

        [Test]
        public void NPCMemory_QuenDanVaChiaSeTinDon()
        {
            var a = new NPCMemory(); var b = new NPCMemory();
            a.Remember("player", MemoryType.WitnessedKill, -50f);
            Assert.Less(a.GetAffinity("player"), -40f);
            a.ShareWith(b, 0.5f);
            Assert.Less(b.GetAffinity("player"), 0f);
            a.Tick(100000f);
            Assert.AreEqual(0f, a.GetAffinity("player"), 0.001f);
        }

        [Test]
        public void NguHanh_DiLinhCan_DungHanhGocVaThuongThem()
        {
            Assert.AreEqual(1.3f * 1.1f, ElementChart.Multiplier(NguHanh.Bang, NguHanh.Hoa), 0.001f);   // Băng thuộc Thủy khắc Hỏa
            Assert.AreEqual(0.8f, ElementChart.Multiplier(NguHanh.Bang, NguHanh.Tho), 0.001f);           // Thổ khắc Thủy
            Assert.AreEqual(1.1f, ElementChart.Multiplier(NguHanh.Loi, NguHanh.Kim), 0.001f);            // Lôi trung tính nhưng mạnh hơn
        }

        [Test]
        public void ItemRoller_SoThuocTinhPhuTheoDoHiem()
        {
            GameDatabase.ResetCache();
            var db = GameDatabase.Instance;
            var rng = new System.Random(5);
            var common = ItemRoller.Roll(db.GetItem("kiem_sat"), 0, rng);
            var uncommon = ItemRoller.Roll(db.GetItem("kiem_linh"), 0, rng);
            Assert.AreEqual(0, common.affixes.Count);
            Assert.AreEqual(1, uncommon.affixes.Count);
            Assert.AreEqual(1, uncommon.count);
        }

        [Test]
        public void CongPhap_KyNangDiKemPhaiTonTai()
        {
            GameDatabase.ResetCache();
            var db = GameDatabase.Instance;
            foreach (var cp in db.congPhap)
                if (!string.IsNullOrEmpty(cp.skillId)) Assert.IsNotNull(db.GetSkill(cp.skillId), cp.id);
        }

        [Test]
        public void CanhGioi_CoDuHoaThanVaPhiThang()
        {
            var db = DefaultGameData.CreateDatabase();
            Assert.AreEqual(22, db.canhGioi.Length);
            Assert.AreEqual(DaiCanhGioi.HoaThan, db.canhGioi[db.canhGioi.Length - 1].daiCanhGioi);
        }

        [Test]
        public void Disciple_RandomTrongKhoang()
        {
            var d = Disciple.Random(new System.Random(7), 3);
            Assert.AreEqual(3, d.traits.Count);
            Assert.That(d.talent, Is.InRange(20, 99));
        }

        [Test]
        public void ChiSo_PhanTichNguon_CongLaiBangGiaTri()
        {
            var stat = new CharacterStat(10f);
            object a = new object(), b = new object(), c = new object();
            stat.AddModifier(new StatModifier(5f, ModifierType.Flat, a));
            stat.AddModifier(new StatModifier(0.2f, ModifierType.PercentAdd, b));
            stat.AddModifier(new StatModifier(0.1f, ModifierType.PercentAdd, b));
            stat.AddModifier(new StatModifier(0.5f, ModifierType.PercentMult, c));
            float total = stat.BaseValue;
            stat.Breakdown((source, v) => total += v);
            Assert.AreEqual(stat.Value, total, 0.001f);
            Assert.AreEqual(29.25f, total, 0.001f);
        }

        [Test]
        public void NhanVat_DoanGioiTinhTheoTen()
        {
            Assert.AreEqual(Gender.Nu, CharacterCatalog.GuessGender("HumanF_Model"));
            Assert.AreEqual(Gender.Nu, CharacterCatalog.GuessGender("Player_F"));
            Assert.AreEqual(Gender.Nam, CharacterCatalog.GuessGender("HumanM_Model"));
            Assert.AreEqual(Gender.Nam, CharacterCatalog.GuessGender("PLayer_Models_M"));
        }

        [Test]
        public void DanhMucNhanVat_GioiTinhKhacDungDuocChoMoiGioiTinh()
        {
            var prefab = new GameObject("test_prefab");
            var cat = ScriptableObject.CreateInstance<CharacterCatalog>();
            cat.entries.Add(new CharacterEntry { id = "d", gender = Gender.Khac, prefab = prefab });   // đặt đầu để kiểm tra ưu tiên đúng giới tính
            cat.entries.Add(new CharacterEntry { id = "a", gender = Gender.Nam, prefab = prefab });
            cat.entries.Add(new CharacterEntry { id = "b", gender = Gender.Nu, prefab = prefab });
            cat.entries.Add(new CharacterEntry { id = "c", gender = Gender.Nu, prefab = prefab });
            cat.entries.Add(new CharacterEntry { id = "e", gender = Gender.Nam, prefab = prefab, playable = false });

            Assert.AreEqual(2, cat.Playable(Gender.Nam).Count);    // d + a
            Assert.AreEqual(3, cat.Playable(Gender.Nu).Count);     // d + b + c
            Assert.AreEqual(4, cat.Playable(Gender.Khac).Count);   // tất cả model chọn được
            Assert.IsTrue(cat.HasGender(Gender.Khac));
            Assert.AreEqual("a", cat.Resolve(null, Gender.Nam).id);   // đúng giới tính được ưu tiên hơn model "Khác"
            Assert.AreEqual("b", cat.Resolve("khong-co", Gender.Nu).id);
            Assert.AreEqual("c", cat.Resolve("c", Gender.Nam).id);    // id lưu trong save luôn được ưu tiên

            cat.entries.RemoveAt(0);                                   // bỏ model "Khác"
            Assert.IsFalse(cat.HasGender(Gender.Khac));
            Assert.AreEqual(1, cat.Playable(Gender.Nam).Count);

            Object.DestroyImmediate(cat);
            Object.DestroyImmediate(prefab);
        }

        [Test]
        public void Gender_GiaTriSoGiuNguyenChoSaveCu()
        {
            Assert.AreEqual(0, (int)Gender.Nam);
            Assert.AreEqual(1, (int)Gender.Nu);
            Assert.AreEqual(2, (int)Gender.Khac);
            Assert.AreEqual("Nam", Gender.Nam.Label());
            Assert.AreEqual("Nữ", Gender.Nu.Label());
            Assert.AreEqual("Khác", Gender.Khac.Label());
        }

        [Test]
        public void GameState_MacDinhChuaTaoNhanVat_VaLuuDuocGioiTinhKhac()
        {
            var st = new GameState();
            Assert.AreEqual(Gender.Nam, st.gender);
            Assert.AreEqual("", st.characterId);
            Assert.IsFalse(st.characterCreated);

            st.gender = Gender.Khac; st.playerName = "Thanh Vân"; st.characterId = "x";
            var back = JsonUtility.FromJson<GameState>(JsonUtility.ToJson(st));
            Assert.AreEqual(Gender.Khac, back.gender);
            Assert.AreEqual("Thanh Vân", back.playerName);
            Assert.AreEqual("x", back.characterId);
        }

        // ---------------- Tài nguyên thu thập & đặc sản vùng ----------------
        static ItemData GatherItem(string id, bool can, int nodes)
        {
            var it = ScriptableObject.CreateInstance<ItemData>();
            it.id = id; it.canGather = can; it.nodesPerRegion = nodes;
            return it;
        }

        static int CountOf(System.Collections.Generic.List<ResourceSpawn> plan, string id)
        {
            foreach (var p in plan) if (p.item.id == id) return p.count;
            return -1;   // không có trong kế hoạch
        }

        [Test]
        public void TaiNguyen_KeHoachRai_MacDinhVaGhiDeBangDacSan()
        {
            var a = GatherItem("a", true, 8);      // rải đều 8 điểm/vùng
            var b = GatherItem("b", true, 0);      // chỉ ở vùng đặc sản
            var c = GatherItem("c", false, 5);     // chưa bật canGather: không bao giờ xuất hiện
            var items = new[] { a, b, c };

            var plain = ScriptableObject.CreateInstance<RegionData>();
            var plan = ResourceSpawnPlan.For(plain, items);
            Assert.AreEqual(8, CountOf(plan, "a"));
            Assert.AreEqual(-1, CountOf(plan, "b"));
            Assert.AreEqual(-1, CountOf(plan, "c"));

            var special = ScriptableObject.CreateInstance<RegionData>();
            special.dacSan.Add(new RegionResource { item = b, soLuong = 4 });   // thêm vật phẩm chỉ có ở vùng này
            special.dacSan.Add(new RegionResource { item = a, soLuong = 2 });   // ghi đè số mặc định
            special.dacSan.Add(new RegionResource { item = c, soLuong = 9 });   // bị bỏ qua vì chưa canGather
            plan = ResourceSpawnPlan.For(special, items);
            Assert.AreEqual(2, CountOf(plan, "a"));
            Assert.AreEqual(4, CountOf(plan, "b"));
            Assert.AreEqual(-1, CountOf(plan, "c"));

            var none = ScriptableObject.CreateInstance<RegionData>();
            none.dacSan.Add(new RegionResource { item = a, soLuong = 0 });      // 0 = vùng này không có
            Assert.AreEqual(-1, CountOf(ResourceSpawnPlan.For(none, items), "a"));

            UnityEngine.Object.DestroyImmediate(a); UnityEngine.Object.DestroyImmediate(b); UnityEngine.Object.DestroyImmediate(c);
            UnityEngine.Object.DestroyImmediate(plain); UnityEngine.Object.DestroyImmediate(special); UnityEngine.Object.DestroyImmediate(none);
        }

        [Test]
        public void TaiNguyen_LinhThachHa_BanDuocVaDungDuocDeTangTuVi()
        {
            var db = DefaultGameData.CreateDatabase();
            var stone = System.Array.Find(db.items, i => i.id == "linh_thach_ha");
            Assert.IsNotNull(stone);
            Assert.IsTrue(stone.canGather);
            Assert.Greater(stone.giaBan, 0);                // bán được
            Assert.Greater(stone.expThuong, 0);             // hấp thụ tăng tu vi
            Assert.IsTrue(stone.IsUsable);                  // hiện nút DÙNG
            Assert.IsFalse(stone.IsConsumable);             // nhưng không lọt vào cửa hàng đan dược của NPC
        }

        [Test]
        public void TaiNguyen_IsUsable_DanDuocVaVatPhamCoHieuUng()
        {
            var db = DefaultGameData.CreateDatabase();
            Assert.IsTrue(System.Array.Find(db.items, i => i.id == "tu_khi_dan").IsUsable);
            Assert.IsFalse(System.Array.Find(db.items, i => i.id == "linh_thao").IsUsable);     // nguyên liệu thường
            Assert.IsFalse(System.Array.Find(db.items, i => i.id == "kiem_sat").IsUsable);      // trang bị dùng nút TRANG BỊ
        }

        [Test]
        public void TaiNguyen_DacSanMacDinh_HopLeVaGiuDuocLinhThao()
        {
            var db = DefaultGameData.CreateDatabase();
            foreach (var r in db.regions)
                foreach (var e in r.dacSan)
                {
                    Assert.IsNotNull(e.item, r.id + ": đặc sản trống");
                    Assert.IsTrue(e.item.canGather, r.id + ": " + e.item.id + " chưa bật canGather");
                }

            var trungChau = System.Array.Find(db.regions, r => r.id == "trung_chau");
            var plan = ResourceSpawnPlan.For(trungChau, db.items);
            Assert.AreEqual(8, CountOf(plan, "linh_thao"));       // giữ nguyên hành vi cũ ở vùng khởi đầu
            Assert.AreEqual(4, CountOf(plan, "linh_thach_ha"));   // đặc sản khởi đầu

            var hoangMac = System.Array.Find(db.regions, r => r.id == "tay_thach_hoang_mac");
            Assert.AreEqual(8, CountOf(ResourceSpawnPlan.For(hoangMac, db.items), "linh_thach_ha"));
        }
    }
}
