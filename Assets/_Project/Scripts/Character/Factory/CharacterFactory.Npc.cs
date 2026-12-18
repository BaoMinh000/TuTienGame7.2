using System;
using UnityEngine;

namespace TuTien
{
    public static partial class CharacterFactory
    {
        static GameObject ResolveNpcPrefab(FactionData faction, int tier, bool hunter, System.Random rng)
        {
            string factionId = faction != null ? faction.id : "";
            bool elder = tier >= 10;

            if (s_npcRules != null)
            {
                // Ưu tiên 1: khớp chính xác factionId + điều kiện hunter/elder
                for (int i = 0; i < s_npcRules.Length; i++)
                {
                    var rule = s_npcRules[i];
                    if (rule.factionId == factionId && rule.hunterOnly == hunter && rule.elderOnly == elder)
                    {
                        var chosen = PickRandom(rule.prefabs, rng);
                        if (chosen != null) return chosen;
                    }
                }

                // Ưu tiên 2: khớp factionId (không phân biệt hunter/elder)
                for (int i = 0; i < s_npcRules.Length; i++)
                {
                    var rule = s_npcRules[i];
                    if (rule.factionId == factionId && !rule.hunterOnly && !rule.elderOnly)
                    {
                        var chosen = PickRandom(rule.prefabs, rng);
                        if (chosen != null) return chosen;
                    }
                }
            }

            return null;
        }

        /// <summary>Chọn ngoại hình NPC: quy tắc trong scene, rồi danh mục, cuối cùng là capsule. Cùng tên thì cùng ngoại hình.</summary>
        static void DressNpc(GameObject go, CharacterAnimationController anim, string name, FactionData faction, int tier, bool hunter, System.Random rng)
        {
            Color col = faction != null ? faction.mau : new Color(0.75f, 0.75f, 0.75f);
            if (hunter) col = Color.Lerp(col, Color.black, 0.55f);

            var lookRng = new System.Random(StableHash(name));
            var prefab = ResolveNpcPrefab(faction, tier, hunter, lookRng);
            var entry = prefab == null && CharacterCatalog.Active != null ? CharacterCatalog.Active.PickNpc(StableHash(name)) : null;
            if (entry != null) prefab = entry.prefab;
            if (prefab == null) prefab = PickRandom(s_defaultNpcPrefabs, lookRng);

            if (prefab == null)
            {
                var body = Body("Model", col, go.transform.position + Vector3.up, Vector3.one);
                body.transform.SetParent(go.transform, true);
                anim.Bind(null, Gender.Nam);
                return;
            }
            var gender = entry != null ? entry.gender : CharacterCatalog.GuessGender(prefab.name);
            var model = CharacterVisual.Attach(go, prefab, entry != null ? entry.targetHeight : 1.8f, entry != null ? entry.yawOffset : 0f);
            anim.Bind(model, gender, entry != null ? entry.animatorOverride : null);

            // Áo màu môn phái; trưởng lão ngả vàng để dễ nhận ra
            if (faction != null || hunter) CharacterVisual.Tint(model, col, hunter ? 0.85f : 0.55f);
            if (tier >= 10 && !hunter) CharacterVisual.Tint(model, Color.Lerp(col, new Color(1f, 0.8f, 0.3f), 0.6f), 0.8f);
        }

        public static GameObject CreateNpc(string name, FactionData faction, Vector3 home, int tier, System.Random rng, bool hunter = false)
        {
            bool elder = tier >= 10;

            var go = new GameObject(name);
            go.transform.position = Ground.Snap(new Vector3(home.x, 0f, home.z));
            var anim = go.AddComponent<CharacterAnimationController>();
            DressNpc(go, anim, name, faction, tier, hunter, rng);
            if (elder) go.transform.localScale *= 1.15f;

            if (!go.TryGetComponent<CharacterStats>(out _)) go.AddComponent<CharacterStats>();
            if (!go.TryGetComponent<HealthSystem>(out var hp)) hp = go.AddComponent<HealthSystem>();

            var lc = go.TryGetComponent<CharacterLinhCan>(out var existingLc)
                ? existingLc
                : go.AddComponent<CharacterLinhCan>();

            var prog = go.TryGetComponent<CharacterProgression>(out var existingProg)
                ? existingProg
                : go.AddComponent<CharacterProgression>();

            var combat = go.TryGetComponent<CharacterCombat>(out var existingCombat)
                ? existingCombat
                : go.AddComponent<CharacterCombat>();
            combat.team = Team.Npc;
            combat.displayName = name;
            combat.factionId = faction != null ? faction.id : "";

            var npc = go.TryGetComponent<NPCController>(out var existingNpc)
                ? existingNpc
                : go.AddComponent<NPCController>();
            npc.npcId = System.Guid.NewGuid().ToString("N").Substring(0, 8);
            npc.npcName = name;
            npc.factionId = faction != null ? faction.id : "";
            npc.home = new Vector3(home.x, 0, home.z);
            npc.isHunter = hunter;
            npc.disciple = Disciple.Random(rng);

            var roll = LinhCanRoller.Roll(GameDatabase.Instance.linhCan, rng);
            lc.Assign(roll);
            prog.Init(GameDatabase.Instance.canhGioi, tier);
            prog.exp = rng.NextDouble() * prog.Current.expYeuCau * 0.6;
            prog.expBonusPercent = npc.disciple.TalentExpBonus;
            prog.baseExpPerSecond = 3f;
            hp.FillAll();

            npc.needs.tuLuyen = (float)rng.NextDouble();
            npc.needs.taiNguyen = (float)rng.NextDouble() * 0.5f;

            Fx.MakeLabel(name + "\n" + prog.Current.TenDayDu, go.transform, new Vector3(0, 2.15f, 0), hunter ? Color.red : (elder ? new Color(1f, 0.85f, 0.3f) : Color.white), 0.09f);

            // gươm trên lưng
            var sword = Fx.Prim(PrimitiveType.Cube, new Color(0.8f, 0.85f, 0.9f), go.transform.position + new Vector3(0.2f, 1.15f, -0.25f), new Vector3(0.08f, 1.1f, 0.05f), go.transform);
            sword.transform.localRotation = Quaternion.Euler(0, 0, 20f);

            if (faction != null) FactionManager.Instance.Register(npc);
            BiCanhSystem.AdoptWorldObject(go);   // đang ở Bí Cảnh: NPC thế giới ngoài sinh ra phải ở scene chính và tạm ẩn
            return go;
        }
    }
}
