using System;
using UnityEngine;

namespace TuTien
{
    public static partial class CharacterFactory
    {
        static GameObject ResolveMonsterPrefab(RegionData region)
        {
            if (s_monsterRules != null && region != null)
            {
                // Ưu tiên 1: khớp regionId
                for (int i = 0; i < s_monsterRules.Length; i++)
                {
                    var rule = s_monsterRules[i];
                    if (!string.IsNullOrEmpty(rule.regionId) && rule.regionId == region.id)
                    {
                        var chosen = PickRandom(rule.prefabs);
                        if (chosen != null) return chosen;
                    }
                }

                // Ưu tiên 2: khớp monsterElement
                for (int i = 0; i < s_monsterRules.Length; i++)
                {
                    var rule = s_monsterRules[i];
                    if (string.IsNullOrEmpty(rule.regionId) && rule.matchElement && rule.monsterElement == region.monsterElement)
                    {
                        var chosen = PickRandom(rule.prefabs);
                        if (chosen != null) return chosen;
                    }
                }
            }

            return PickRandom(s_defaultMonsterPrefabs);
        }

        public static GameObject CreateMonster(RegionData region, int tier, Vector3 pos, MonsterData data = null)
        {
            var chain = GameDatabase.Instance.canhGioi;
            var c = chain[Mathf.Clamp(tier, 0, chain.Length - 1)];
            float s = 0.9f + tier * 0.05f;
            Color col = Color.Lerp(region.mau, Color.black, 0.35f);

            // Loài quái riêng (MonsterData) ưu tiên hơn rule prefab theo vùng
            var monsterPrefab = data != null && data.model != null ? data.model : ResolveMonsterPrefab(region);
            string baseName = data != null && !string.IsNullOrEmpty(data.tenQuai) ? data.tenQuai : region.monsterName;
            if (data != null && data.model == null) col = Color.Lerp(data.mau, Color.black, 0.2f);
            GameObject go, model = null;
            string monsterName = baseName + " " + (tier + 1);
            float labelY = 1.3f;
            if (monsterPrefab != null)
            {
                go = new GameObject(monsterName);
                go.transform.position = Ground.Snap(new Vector3(pos.x, 0f, pos.z));
                model = CharacterVisual.Attach(go, monsterPrefab, data != null ? data.chieuCao : 0f, data != null ? data.yaw : 0f);
                go.transform.localScale *= s * (data != null ? data.scale : 1f);
                if (data != null && data.model != null && data.tintStrength > 0f) CharacterVisual.Tint(model, data.mauNhuom, data.tintStrength);
                if (data != null && data.chieuCao > 0f) labelY = data.chieuCao + 0.4f;
            }
            else
            {
                var ground = Ground.Snap(new Vector3(pos.x, 0f, pos.z));
                go = Body(monsterName, col, ground + Vector3.up * s * 0.5f, new Vector3(s, s, s), PrimitiveType.Sphere);
            }
            var anim = go.AddComponent<CharacterAnimationController>();
            if (data != null && model != null && data.clipDi != null)
            {
                // Model thú dạng Generic: chạy clip trực tiếp, đánh/chết dùng hiệu ứng thủ tục
                go.AddComponent<MonsterAnimator>().Setup(model, data);
                anim.Bind(null, Gender.Nam);
            }
            else anim.Bind(model, Gender.Nam);

            var stats = go.TryGetComponent<CharacterStats>(out var existingStats)
                ? existingStats
                : go.AddComponent<CharacterStats>();
            var hp = go.TryGetComponent<HealthSystem>(out var existingHp)
                ? existingHp
                : go.AddComponent<HealthSystem>();
            var combat = go.TryGetComponent<CharacterCombat>(out var existingCombat)
                ? existingCombat
                : go.AddComponent<CharacterCombat>();

            combat.team = Team.Monster;
            combat.displayName = (data != null && data.laBoss ? "[Boss] " : "") + baseName + " " + CanhGioiNames.Dai(c.daiCanhGioi) + " " + c.danhHieu;
            combat.monsterElement = data != null && data.nguHanh != NguHanh.None ? data.nguHanh : region.monsterElement;
            combat.basicInterval = data != null ? data.attackInterval : 1.4f;

            float hpMul = data != null ? data.hpMul : 1f, congMul = data != null ? data.congMul : 1f, thuMul = data != null ? data.thuMul : 1f;
            stats.SetBase(StatType.MaxHP, (40f + c.bonusHP * 0.5f) * hpMul);
            stats.SetBase(StatType.Cong, (3f + c.bonusCong * 0.6f) * congMul);
            stats.SetBase(StatType.Thu, c.bonusCong * 0.15f * thuMul);
            stats.SetBase(StatType.NeTranh, 0.03f);
            hp.FillAll();

            var ai = go.TryGetComponent<EnemyAI>(out var existingAi)
                ? existingAi
                : go.AddComponent<EnemyAI>();
            ai.tier = tier;
            ai.expReward = c.expYeuCau * 0.03f + 5f;
            ai.linhThachReward = 3 + tier * 3;
            ai.moveSpeed = 3f + Mathf.Min(tier, 10) * 0.1f;
            if (data != null)
            {
                ai.data = data;
                ai.hanhVi = data.hanhVi;
                ai.aggroRadius = data.aggroRadius;
                ai.attackRange = data.attackRange;
                ai.moveSpeed *= data.speedMul;
                ai.expReward *= data.expMul;
                ai.linhThachReward = (long)Mathf.Round(ai.linhThachReward * data.linhThachMul);
                if (data.laBoss) ai.leashRadius = 40f;
            }

            if (monsterPrefab == null)
            {
                // mắt để nhìn ra hướng cho primitive
                Fx.Prim(PrimitiveType.Sphere, Color.white, go.transform.position + go.transform.forward * s * 0.4f + Vector3.up * s * 0.15f, Vector3.one * 0.25f * s, go.transform);
            }
            Color labelCol = data != null && data.laBoss ? new Color(1f, 0.85f, 0.3f) : new Color(1f, 0.6f, 0.6f);
            Fx.MakeLabel(combat.displayName, go.transform, new Vector3(0, labelY, 0), labelCol, 0.09f);
            return go;
        }

        public static GameObject CreateLinhThu(LinhThuData d, Vector3 pos)
        {
            var prefab = d.model == null ? PickRandom(s_linhThuPrefabs) : null;
            GameObject go;
            float labelY = 1.4f;
            if (d.model != null)
            {
                // Model riêng của loài: gốc ở chân, nhuộm màu theo vùng, chạy clip đứng/đi/chạy
                go = new GameObject(d.tenLinhThu);
                go.transform.position = Ground.Snap(new Vector3(pos.x, 0f, pos.z));
                var lm = CharacterVisual.Attach(go, d.model, d.chieuCao, d.yaw);
                if (d.scale > 0f && !Mathf.Approximately(d.scale, 1f)) go.transform.localScale *= d.scale;
                if (d.tintStrength > 0f) CharacterVisual.Tint(lm, d.mauNhuom, d.tintStrength);
                if (d.clipDi != null) go.AddComponent<MonsterAnimator>().Setup(lm, d.clipDung, d.clipDi, d.clipChay, (d.tocDoDi + d.tocDoChay) * 0.5f);
                if (d.chieuCao > 0f) labelY = d.chieuCao + 0.4f;
            }
            else if (prefab != null)
            {
                go = UnityEngine.Object.Instantiate(prefab, Ground.Snap(new Vector3(pos.x, 0f, pos.z)), Quaternion.identity);
                go.name = d.tenLinhThu;
            }
            else
            {
                go = Body(d.tenLinhThu, d.mau, Ground.Snap(new Vector3(pos.x, 0f, pos.z)) + Vector3.up * d.kichThuoc.y * (d.hinhDang == PrimitiveType.Capsule ? 1f : 0.5f), d.kichThuoc, d.hinhDang);
            }

            var c = go.TryGetComponent<LinhThuController>(out var existingC)
                ? existingC
                : go.AddComponent<LinhThuController>();
            c.Setup(d, go.transform.position);
            Fx.MakeLabel(d.tenLinhThu, go.transform, new Vector3(0, labelY, 0), new Color(0.6f, 1f, 0.9f), 0.08f);
            return go;
        }
    }
}
