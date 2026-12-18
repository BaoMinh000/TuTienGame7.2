using System;
using System.Collections.Generic;
using UnityEngine;

namespace TuTien
{
    /// <summary>Xử lý tấn công, nhận sát thương, né tránh, chí mạng. Dùng chung cho Player, NPC và quái.</summary>
    [RequireComponent(typeof(CharacterStats), typeof(HealthSystem))]
    public class CharacterCombat : MonoBehaviour
    {
        /// <summary>Mọi chiến đấu giả đang bật, thay cho việc quét cả scene.</summary>
        public static readonly List<CharacterCombat> All = new List<CharacterCombat>();
        public event Action<AttackKind> OnAttack;
        /// <summary>Kỹ năng đang tung (null = đòn thường). Đặt trước khi phát OnAttack.</summary>
        public SkillData CurrentSkill { get; private set; }
        NPCController npcCache;
        NPCController Npc { get { if (npcCache == null) npcCache = GetComponent<NPCController>(); return npcCache; } }

        public Team team = Team.Monster;
        public string displayName = "???";
        public string factionId = "";
        public NguHanh monsterElement = NguHanh.None;
        public float basicInterval = 0.8f;

        public CharacterStats Stats { get; private set; }
        public HealthSystem Health { get; private set; }
        public CharacterLinhCan LinhCan { get; private set; }
        public CharacterCombat LastAttacker { get; private set; }

        public event Action<CharacterCombat, DamageResult> OnReceivedHit;   // kẻ đánh, kết quả
        public event Action<CharacterCombat, CharacterCombat> OnDied;       // chính mình, kẻ giết

        readonly Dictionary<SkillData, float> cooldownEnd = new Dictionary<SkillData, float>();
        float nextBasic;
        readonly System.Random rng = new System.Random();
        bool deathHandled;

        public NguHanh Element
        {
            get { return LinhCan != null && LinhCan.data != null ? LinhCan.Element : monsterElement; }
        }

        void Awake()
        {
            Stats = GetComponent<CharacterStats>();
            Health = GetComponent<HealthSystem>();
            LinhCan = GetComponent<CharacterLinhCan>();
            Health.OnDeath += HandleDeath;
        }

        void OnEnable() { All.Add(this); }
        void OnDisable() { All.Remove(this); }

        public void BindLinhCan(CharacterLinhCan lc) { LinhCan = lc; }

        void HandleDeath()
        {
            if (deathHandled) return;
            deathHandled = true;
            if (OnDied != null) OnDied(this, LastAttacker);
            EventBus.RaiseKilled(this, LastAttacker);
        }

        public void ResetDeathFlag() { deathHandled = false; }

        public bool IsAlive { get { return Health != null && !Health.IsDead; } }

        public float SkillCooldownRemaining(SkillData s)
        {
            float end;
            return cooldownEnd.TryGetValue(s, out end) ? Mathf.Max(0f, end - Time.time) : 0f;
        }

        /// <summary>Đối tượng có thể bị tấn công bởi mình không.</summary>
        public bool CanHit(CharacterCombat o)
        {
            if (o == null || o == this || !o.IsAlive) return false;
            switch (team)
            {
                case Team.Player:
                    if (o.team == Team.Monster) return true;
                    var n = o.Npc;
                    return n != null && n.IsHostileToPlayer;
                case Team.Monster:
                    return o.team != Team.Monster;
                default:
                    if (o.team == Team.Monster) return true;
                    if (o.team == Team.Player) { var me = Npc; return me != null && me.IsHostileToPlayer; }
                    return false;
            }
        }

        public bool TryBasicAttack(CharacterCombat target, SkillData basic)
        {
            if (!IsAlive || target == null || !target.IsAlive) return false;
            if (Time.time < nextBasic) return false;
            float range = basic != null ? basic.tamXa : 2.6f;
            if (Vector3.Distance(Flat(transform.position), Flat(target.transform.position)) > range) return false;
            nextBasic = Time.time + basicInterval;
            Face(target.transform.position);
            float mult = basic != null ? basic.heSo : 1f;
            NguHanh el = basic != null && basic.element != NguHanh.None ? basic.element : Element;
            CurrentSkill = null;
            if (OnAttack != null) OnAttack(AttackKind.Basic);
            target.ReceiveHit(this, mult, el);
            return true;
        }

        /// <summary>Người có túi đồ phải cầm đúng loại vũ khí kỹ năng yêu cầu. NPC / quái không bị giới hạn.</summary>
        bool HasRequiredWeapon(SkillData skill)
        {
            var inv = GetComponent<Inventory>();
            if (skill.yeuCauVuKhi == KieuVuKhi.TuDong || inv == null) return true;
            InventorySlot s;
            foreach (var slot in new[] { EquipSlot.VuKhi, EquipSlot.TayTrai })
                if (inv.equipped.TryGetValue(slot, out s) && s.Item != null && WeaponAnimSet.KindOf(s.Item) == skill.yeuCauVuKhi) return true;
            EventBus.Log(skill.tenSkill + " cần vũ khí loại " + skill.yeuCauVuKhi + ".");
            return false;
        }

        public bool TryUseSkill(SkillData skill, CharacterCombat target)
        {
            if (!IsAlive || skill == null) return false;
            if (SkillCooldownRemaining(skill) > 0f) return false;
            if (!skill.aoe)
            {
                if (target == null || !target.IsAlive) return false;
                if (Vector3.Distance(Flat(transform.position), Flat(target.transform.position)) > skill.tamXa) return false;
            }
            if (!HasRequiredWeapon(skill)) return false;
            if (!Health.UseLinhLuc(skill.linhLucTieuHao)) return false;
            cooldownEnd[skill] = Time.time + skill.hoiChieu;
            nextBasic = Time.time + 0.4f;
            CurrentSkill = skill;
            if (OnAttack != null) OnAttack(skill.aoe ? AttackKind.Area : skill.tamXa > 4f ? AttackKind.Cast : AttackKind.Basic);
            if (skill.aoe)
            {
                Projectile.Ring(transform.position, skill.banKinh, skill.mau);
                // Duyệt ngược: đòn đánh có thể làm danh sách thay đổi
                for (int i = All.Count - 1; i >= 0; i--)
                {
                    if (i >= All.Count) continue;
                    var c = All[i];
                    if (!CanHit(c)) continue;
                    if (Vector3.Distance(Flat(transform.position), Flat(c.transform.position)) <= skill.banKinh)
                        c.ReceiveHit(this, skill.heSo, skill.element);
                }
            }
            else
            {
                Face(target.transform.position);
                var t = target; float m = skill.heSo; NguHanh e = skill.element;
                if (skill.tamXa > 4f)
                    Projectile.Launch(transform.position, t.transform, skill.mau, () => { if (t != null && t.IsAlive) t.ReceiveHit(this, m, e); });
                else
                    t.ReceiveHit(this, m, e);
            }
            return true;
        }

        /// <summary>AI dùng: ưu tiên kỹ năng, nếu không được thì đánh thường.</summary>
        public bool TryAutoAttack(CharacterCombat target)
        {
            var skills = SkillSystem.LoadoutFor(Element);
            if (Health.CurrentLinhLuc > Health.MaxLinhLuc * 0.4f)
            {
                for (int i = 1; i < skills.Length; i++)
                    if (TryUseSkill(skills[i], target)) return true;
            }
            return TryBasicAttack(target, skills[0]);
        }

        public void ReceiveHit(CharacterCombat attacker, float skillMult, NguHanh element)
        {
            if (!IsAlive) return;
            if (attacker != null) LastAttacker = attacker;
            DamageResult res = DamageSystem.Calculate(
                attacker != null ? attacker.Stats : null, element == NguHanh.None && attacker != null ? attacker.Element : element,
                skillMult, Stats, Element, rng);
            if (OnReceivedHit != null) OnReceivedHit(attacker, res);
            if (res.dodged)
            {
                FloatingText.Spawn(transform.position, "Né!", new Color(0.8f, 0.8f, 0.8f));
                return;
            }
            Color col = res.crit ? new Color(1f, 0.85f, 0.2f) : (team == Team.Player ? new Color(1f, 0.4f, 0.4f) : Color.white);
            FloatingText.Spawn(transform.position, (res.crit ? "Bạo! " : "") + Mathf.RoundToInt(res.amount), col, res.crit ? 0.2f : 0.14f);
            EventBus.RaiseDamaged(this, attacker, res.amount);
            Health.TakeDamage(res.amount);
        }

        public void Face(Vector3 worldPos)
        {
            Vector3 d = worldPos - transform.position; d.y = 0f;
            if (d.sqrMagnitude > 0.001f) transform.rotation = Quaternion.LookRotation(d);
        }

        static Vector3 Flat(Vector3 v) { v.y = 0; return v; }
    }
}
