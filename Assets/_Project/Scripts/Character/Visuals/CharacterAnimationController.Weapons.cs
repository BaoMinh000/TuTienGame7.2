using System.Collections.Generic;
using UnityEngine;

namespace TuTien
{
    /// <summary>Đổi clip đòn đánh / thủ thế theo vũ khí, và clip riêng của từng kỹ năng, bằng AnimatorOverrideController.</summary>
    public partial class CharacterAnimationController
    {
        AnimatorOverrideController overrides;
        readonly List<KeyValuePair<AnimationClip, AnimationClip>> slots = new List<KeyValuePair<AnimationClip, AnimationClip>>();
        WeaponAnimSet animSet;
        Gender animGender;
        bool combatIdle, leftNext;

        void SetupWeaponAnims(RuntimeAnimatorController ctrl, Gender gender)
        {
            overrides = null; combatIdle = false; animGender = gender;
            // chỉ nhân vật có túi đồ; controller vốn đã là Override của bạn thì giữ nguyên
            if (GetComponent<Inventory>() == null || ctrl == null || ctrl is AnimatorOverrideController) return;
            animSet = Resources.Load<WeaponAnimSet>("WeaponAnims");
            overrides = new AnimatorOverrideController(ctrl);
            overrides.GetOverrides(slots);
            animator.runtimeAnimatorController = overrides;
            parsRead = false; pars.Clear();
        }

        ItemData Equipped(EquipSlot slot)
        {
            var inv = GetComponent<Inventory>();
            InventorySlot s;
            return inv != null && inv.equipped.TryGetValue(slot, out s) ? s.Item : null;
        }

        WeaponAnimSet.Entry CurrentEntry()
        {
            if (animSet == null) return null;
            var item = Equipped(EquipSlot.VuKhi) ?? Equipped(EquipSlot.TayTrai);
            return item == null ? null : animSet.Find(WeaponAnimSet.KindOf(item), animGender);
        }

        /// <summary>Gọi ngay trước khi bật trigger đánh.</summary>
        void PrepareAttackClips(AttackKind kind, SkillData skill)
        {
            if (overrides == null) return;
            var entry = CurrentEntry();
            AnimationClip attack = entry != null ? entry.danh : null;

            var main = Equipped(EquipSlot.VuKhi);
            var off = Equipped(EquipSlot.TayTrai);
            bool offBlade = off != null && WeaponAnimSet.KindOf(off) == KieuVuKhi.MotTay;
            if (offBlade && entry != null && entry.danhTrai != null)
            {
                if (main == null) attack = entry.danhTrai;
                else if (skill == null && WeaponAnimSet.KindOf(main) == KieuVuKhi.MotTay)
                {
                    if (leftNext) attack = entry.danhTrai; // song kiếm: thay phiên phải / trái
                    leftNext = !leftNext;
                }
            }

            AnimationClip own = skill == null ? null : (animGender == Gender.Nu && skill.dongTacNu != null ? skill.dongTacNu : skill.dongTac);
            bool changed = Override("Attack1H01_R", kind == AttackKind.Basic && own != null ? own : attack);
            changed |= Override("MagicAttackDirect2H01", kind == AttackKind.Cast ? own : null);
            changed |= Override("MagicAttackOmni01", kind == AttackKind.Area ? own : null);
            combatIdle = entry != null && entry.thuThe != null;
            changed |= Override("@Idle01", combatIdle ? entry.thuThe : null);
            if (changed) overrides.ApplyOverrides(slots);
        }

        /// <summary>Hết chiến đấu thì trả dáng đứng thường.</summary>
        void UpdateCombatIdle()
        {
            if (overrides == null || !combatIdle || Time.time < busyUntil) return;
            var visual = GetComponent<EquipmentVisual>();
            if (visual != null && visual.DangChienDau && CurrentEntry() != null) return;
            combatIdle = false;
            if (Override("@Idle01", null)) overrides.ApplyOverrides(slots);
        }

        /// <summary>clip = null nghĩa là dùng lại clip gốc. Trả về true nếu có thay đổi.</summary>
        bool Override(string originalName, AnimationClip clip)
        {
            bool changed = false;
            for (int i = 0; i < slots.Count; i++)
            {
                var original = slots[i].Key;
                if (original == null || !original.name.EndsWith(originalName)) continue;
                if (slots[i].Value == clip) continue;
                slots[i] = new KeyValuePair<AnimationClip, AnimationClip>(original, clip);
                changed = true;
            }
            return changed;
        }
    }
}
