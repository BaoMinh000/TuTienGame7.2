using System;
using System.Collections.Generic;
using UnityEngine;

namespace TuTien
{
    public partial class WorldBootstrap
    {
        // ------------------------------------------------------------------ vùng + khu (zone)
        /// <summary>
        /// Dựng quái / tài nguyên / linh thú cho từng vùng. Ưu tiên các khu (MonsterZone, ResourceZone, LinhThuZone) đặt tay trong scene
        /// (dưới Regions/Region_x/...). Phần dữ liệu vùng CHƯA có khu phụ trách thì rải ngẫu nhiên như trước, nên scene không đặt khu vẫn chạy bình thường.
        /// Mọi thứ sinh ra đều làm con của khu / nhóm rỗng tương ứng, không nằm lẫn ở gốc Hierarchy.
        /// </summary>
        void BuildRegions()
        {
            var db = GameDatabase.Instance;

            // gom khu đặt tay theo vùng
            var byRegion = new Dictionary<string, List<ZoneBase>>();
            foreach (var z in FindObjectsByType<ZoneBase>(FindObjectsInactive.Exclude, FindObjectsSortMode.None))
            {
                var zr = z.Region;
                if (zr == null) { Debug.LogWarning("[Zone] '" + z.name + "' không thuộc vùng nào (đặt dưới RegionZone hoặc trong bán kính một vùng) nên bị bỏ qua.", z); continue; }
                List<ZoneBase> l;
                if (!byRegion.TryGetValue(zr.id, out l)) { l = new List<ZoneBase>(); byRegion[zr.id] = l; }
                l.Add(z);
            }

            foreach (var r in db.regions)
            {
                var rz = RegionZone.FindOrCreate(r);
                List<ZoneBase> zs;
                if (!byRegion.TryGetValue(r.id, out zs)) zs = new List<ZoneBase>();

                // Vùng rộng ~250 m trên địa hình nhấp nhô: không dựng đĩa phẳng, chỉ để nhãn tên nổi trên tâm vùng
                float labelY = IslandWorld.HeightAt(r.center.x, r.center.z) + 40f;
                var lbl = Fx.MakeLabel(r.tenVung, null, new Vector3(r.center.x, labelY, r.center.z), Color.white, 3f);
                if (lbl != null) { lbl.gameObject.name = "RegionLabel_" + r.id; lbl.transform.SetParent(rz.transform, true); }

                // --- quái
                var monsterZones = new List<MonsterZone>();
                var resourceZones = new List<ResourceZone>();
                foreach (var z in zs)
                {
                    var mz = z as MonsterZone; if (mz != null) monsterZones.Add(mz);
                    var rzn = z as ResourceZone; if (rzn != null) resourceZones.Add(rzn);
                }
                var monsterGroup = rz.Group(RegionZone.Monsters);
                var sp = new GameObject("Spawner_" + r.id).AddComponent<MonsterSpawner>();
                sp.transform.SetParent(monsterGroup, false);
                sp.Init(r, monsterZones, monsterGroup);

                // --- tài nguyên thu thập: vật phẩm đã có ResourceZone thì để zone lo, còn lại rải theo ItemData / RegionData.dacSan
                var covered = new HashSet<string>();
                foreach (var z in resourceZones) z.CollectItemIds(covered);
                var itemsGroup = rz.Group(RegionZone.Items);
                foreach (var spawn in ResourceSpawnPlan.For(r, db.items))
                {
                    if (covered.Contains(spawn.item.id)) continue;
                    for (int i = 0; i < spawn.count; i++)
                    {
                        var node = CharacterFactory.CreateResourceNode(IslandWorld.RandomLandPoint(r.center, 0f, r.radius * 0.9f), spawn.item.id);
                        if (node != null) node.transform.SetParent(itemsGroup, true);
                    }
                }
                foreach (var z in resourceZones) z.SpawnNodes();
            }

            // --- linh thú hoang dã đặc trưng của từng vùng
            var placed = new HashSet<string>();
            foreach (var r in db.regions)
            {
                var rz = RegionZone.Find(r);
                List<ZoneBase> zs;
                if (!byRegion.TryGetValue(r.id, out zs)) zs = new List<ZoneBase>();
                var coveredLt = new HashSet<string>();
                foreach (var z in zs)
                {
                    var lz = z as LinhThuZone;
                    if (lz == null) continue;
                    if (lz.linhThu != null) { coveredLt.Add(lz.linhThu.id); placed.Add(lz.linhThu.id); }
                    lz.Spawn();
                }
                if (r.linhThu == null) continue;
                var ltGroup = rz != null ? rz.Group(RegionZone.LinhThu) : null;
                foreach (var e in r.linhThu)
                {
                    if (e == null || e.linhThu == null) continue;
                    placed.Add(e.linhThu.id);
                    if (coveredLt.Contains(e.linhThu.id)) continue;   // đã có khu đặt tay cho loài này
                    for (int i = 0; i < e.soLuong; i++)
                    {
                        if (UnityEngine.Random.value > e.tyLe) continue;   // thú hiếm: không phải lần nào cũng có
                        var go = CharacterFactory.CreateLinhThu(e.linhThu, IslandWorld.RandomLandPoint(r.center, 0f, r.radius * 0.8f));
                        if (go != null && ltGroup != null) go.transform.SetParent(ltGroup, true);
                    }
                }
            }
            // Linh thú chưa gán cho vùng nào: rải quanh Trung Châu như cũ
            foreach (var d in db.linhThu)
            {
                if (d == null || placed.Contains(d.id)) continue;
                var tc = GameDatabase.Instance.GetRegion("trung_chau");
                var go = CharacterFactory.CreateLinhThu(d, IslandWorld.RandomLandPoint(tc != null ? tc.center : Vector3.zero, 0f, 25f));
                var tcz = tc != null ? RegionZone.Find(tc) : null;
                if (go != null && tcz != null) go.transform.SetParent(tcz.Group(RegionZone.LinhThu), true);
            }
        }

        void SpawnNpcs()
        {
            var db = GameDatabase.Instance;
            foreach (var f in db.factions)
            {
                for (int i = 0; i < npcPerFaction; i++)
                {
                    int tier = i == 0 ? UnityEngine.Random.Range(10, 13) : UnityEngine.Random.Range(0, 9);
                    SpawnFactionNpc(f, tier);
                }
            }
            var trung = db.GetRegion("trung_chau");
            for (int i = 0; i < tanTuCount; i++)
            {
                CharacterFactory.CreateNpc(CharacterFactory.RandomName(rng), null, IslandWorld.RandomLandPoint(trung.center, 0f, 25f), UnityEngine.Random.Range(0, 7), rng);
            }
        }

        public static GameObject SpawnFactionNpc(FactionData f, int tier)
        {
            var owned = TerritoryManager.HasInstance ? TerritoryManager.Instance.RegionsOwnedBy(f.id) : null;
            string rid = owned != null && owned.Count > 0 ? owned[UnityEngine.Random.Range(0, owned.Count)] : f.homeRegionId;
            var r = GameDatabase.Instance.GetRegion(rid);
            Vector3 c = r != null ? r.center : Vector3.zero;
            var npcRng = new System.Random();
            return CharacterFactory.CreateNpc(CharacterFactory.RandomName(npcRng), f, IslandWorld.RandomLandPoint(c, 0f, 12f), tier, npcRng);
        }

        GameObject SpawnPlayer()
        {
            var db = GameDatabase.Instance;
            var lc = LinhCanRoller.Roll(db.linhCan, rng);
            var state = GameManager.Instance.state;
            var look = CharacterFactory.ResolvePlayerLook(state.characterId, state.gender);
            var go = CharacterFactory.CreatePlayer(IslandWorld.StartPoint(), state.playerName, lc, look);
            var inv = go.GetComponent<Inventory>();
            inv.Add(db.GetItem("kiem_sat"), 1);
            inv.Equip(0);
            inv.Add(db.GetItem("hoi_huyet_dan"), 3);
            inv.Add(db.GetItem("tu_khi_dan"), 1);
            inv.Add(db.GetItem("linh_thao"), 2);
            return go;
        }
    }
}
