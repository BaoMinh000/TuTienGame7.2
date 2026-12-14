using System.Collections.Generic;
using UnityEngine;

namespace TuTien
{
    /// <summary>
    /// Hiển thị trang bị trên người nhân vật.
    ///  - Áo / Quần / Giày / Mũ có SkinnedMeshRenderer: mặc theo xương (SkinnedOutfit), cử động theo animation.
    ///  - Vũ khí và model cứng: gắn vào xương (tay phải, đầu...).
    ///  - Nhẫn / Ngọc không có model: tự dựng hình nhỏ theo màu vật phẩm.
    /// modelPos / modelRot / modelScale của ItemData chỉnh được ngay lúc đang Play.
    /// </summary>
    public partial class EquipmentVisual : MonoBehaviour
    {
        class Entry
        {
            public ItemData item;
            public GameObject go;          // vật cứng hoặc hình tự dựng
            public SkinnedOutfit outfit;   // đồ mặc theo xương
            public Vector3 pos, rot;
            public float scale;
            public Vector3 lPos, lRot;   // thông số tay trái lúc dựng
            public WeaponRig rig;        // chỉ có ở vũ khí
        }

        Inventory inv;
        Animator anim;
        bool female;
        readonly Dictionary<EquipSlot, Entry> entries = new Dictionary<EquipSlot, Entry>();
        static readonly System.Array slots = System.Enum.GetValues(typeof(EquipSlot));

        void Awake() { inv = GetComponent<Inventory>(); }

        void OnDestroy() { ClearAll(); Unsubscribe(); }

        void LateUpdate()
        {
            var current = GetComponentInChildren<Animator>();
            if (current != anim)
            {
                ClearAll();
                anim = current;
                female = anim != null && DetectFemale(anim);
            }
            if (anim == null || !anim.isHuman || inv == null) return;

            foreach (EquipSlot slot in slots)
            {
                if (slot == EquipSlot.None) continue;
                InventorySlot s;
                ItemData item = inv.equipped.TryGetValue(slot, out s) ? s.Item : null;
                Entry e;
                entries.TryGetValue(slot, out e);
                ItemData old = e != null ? e.item : null;

                if (item != old) // mặc, tháo hoặc đổi đồ
                {
                    Remove(slot);
                    if (item != null) entries[slot] = Build(slot, item);
                    continue;
                }

                // chỉnh thông số lúc đang Play
                if (e != null && item != null &&
                    (e.pos != item.modelPos || e.rot != item.modelRot || !Mathf.Approximately(e.scale, item.modelScale) || e.lPos != item.tayTraiPos || e.lRot != item.tayTraiRot))
                {
                    if (e.outfit != null) { Store(e, item); e.outfit.Apply(item.modelPos, item.modelRot, item.modelScale); }
                    else { Remove(slot); entries[slot] = Build(slot, item); }
                }
            }
            UpdateWeapons();
        }

        // ------------------------------------------------------------------ dựng / gỡ
        Entry Build(EquipSlot slot, ItemData item)
        {
            var e = new Entry { item = item };
            Store(e, item);

            GameObject prefab = (female && item.modelNu != null) ? item.modelNu : item.model;

            if (IsBodyWearSlot(slot) && prefab != null && prefab.GetComponentInChildren<SkinnedMeshRenderer>(true) != null)
            {
                e.outfit = SkinnedOutfit.Create(anim, prefab, item.modelParts, item.id);
                if (e.outfit != null)
                {
                    e.outfit.Apply(item.modelPos, item.modelRot, item.modelScale);
                    AddGlow(e.outfit.Holder, item);
                }
                return e;
            }

            Transform bone = Bone(slot);
            if (bone == null) return e;

            if (prefab != null)
            {
                if (IsBodyWearSlot(slot))
                    Debug.LogWarning("[Trang bị] '" + item.id + "' là mesh CỨNG (MeshRenderer, không có xương) nên sẽ đứng yên theo 1 xương, không ôm người được. " +
                                     "Hãy gán model là bộ nguyên (SkinnedMeshRenderer) và điền 'modelParts' trong ItemData.");
                e.go = Instantiate(prefab, bone, false);
                foreach (var c in e.go.GetComponentsInChildren<Collider>(true)) Destroy(c);
                foreach (var r in e.go.GetComponentsInChildren<Rigidbody>(true)) Destroy(r);
                e.go.transform.localPosition = item.modelPos;
                e.go.transform.localRotation = Quaternion.Euler(item.modelRot);
                e.go.transform.localScale = prefab.transform.localScale * item.modelScale;
                if (item.tintStrength > 0f) CharacterVisual.Tint(e.go, item.mau, item.tintStrength);
            }
            else
            {
                e.go = BuildProcedural(slot, item, bone);
            }
            AddGlow(e.go, item);
            if (e.go != null && (slot == EquipSlot.VuKhi || slot == EquipSlot.TayTrai)) e.rig = BuildRig(e.go, item, slot);
            return e;
        }

        static void Store(Entry e, ItemData item) { e.pos = item.modelPos; e.rot = item.modelRot; e.scale = item.modelScale; e.lPos = item.tayTraiPos; e.lRot = item.tayTraiRot; }

        void Remove(EquipSlot slot)
        {
            Entry e;
            if (!entries.TryGetValue(slot, out e)) return;
            if (e != null)
            {
                if (e.outfit != null) e.outfit.Dispose();
                if (e.go != null) Destroy(e.go);
                if (e.rig != null && e.rig.sheath != null) Destroy(e.rig.sheath);
            }
            entries.Remove(slot);
        }

        void ClearAll()
        {
            var keys = new List<EquipSlot>(entries.Keys);
            foreach (var k in keys) Remove(k);
        }

        // ------------------------------------------------------------------ hình tự dựng cho nhẫn / ngọc
        GameObject BuildProcedural(EquipSlot slot, ItemData item, Transform bone)
        {
            if (slot == EquipSlot.Nhan1 || slot == EquipSlot.Nhan2)
            {
                var next = anim.GetBoneTransform(slot == EquipSlot.Nhan1 ? HumanBodyBones.LeftIndexIntermediate : HumanBodyBones.RightIndexIntermediate);
                Vector3 dir = next != null ? (next.position - bone.position) : transform.up;
                var go = Fx.Prim(PrimitiveType.Cylinder, item.mau, bone.position, Vector3.one, bone);
                go.name = "Ring";
                go.transform.up = dir.sqrMagnitude > 1e-8f ? dir.normalized : Vector3.up;
                go.transform.position = bone.position + dir * 0.4f + transform.TransformVector(item.modelPos);
                SetWorldScale(go.transform, new Vector3(0.024f, 0.004f, 0.024f) * item.modelScale);
                return go;
            }
            if (slot == EquipSlot.Ngoc)
            {
                var go = Fx.Prim(PrimitiveType.Sphere, item.mau, bone.position, Vector3.one, bone);
                go.name = "Gem";
                go.transform.position = bone.position + transform.forward * 0.12f + Vector3.up * 0.02f + transform.TransformVector(item.modelPos);
                SetWorldScale(go.transform, Vector3.one * 0.05f * item.modelScale);
                return go;
            }
            return null;
        }

        static void SetWorldScale(Transform t, Vector3 world)
        {
            var p = t.parent != null ? t.parent.lossyScale : Vector3.one;
            t.localScale = new Vector3(world.x / Mathf.Max(p.x, 1e-5f), world.y / Mathf.Max(p.y, 1e-5f), world.z / Mathf.Max(p.z, 1e-5f));
        }

        // ------------------------------------------------------------------ tiện ích
        static bool IsBodyWearSlot(EquipSlot slot)
        {
            return slot == EquipSlot.Ao || slot == EquipSlot.Quan || slot == EquipSlot.Giay || slot == EquipSlot.Dau
                || slot == EquipSlot.AoChoang || slot == EquipSlot.BaLo;
        }

        Transform Bone(EquipSlot slot)
        {
            switch (slot)
            {
                case EquipSlot.VuKhi: return anim.GetBoneTransform(HumanBodyBones.RightHand);
                case EquipSlot.TayTrai: return anim.GetBoneTransform(HumanBodyBones.LeftHand);
                case EquipSlot.Dau: return anim.GetBoneTransform(HumanBodyBones.Head);
                case EquipSlot.Ao:
                case EquipSlot.AoChoang:
                case EquipSlot.BaLo:
                case EquipSlot.Ngoc:
                {
                    var uc = anim.GetBoneTransform(HumanBodyBones.UpperChest);
                    return uc != null ? uc : anim.GetBoneTransform(HumanBodyBones.Chest);
                }
                case EquipSlot.Quan: return anim.GetBoneTransform(HumanBodyBones.Hips);
                case EquipSlot.Giay: return anim.GetBoneTransform(HumanBodyBones.LeftFoot);
                case EquipSlot.Nhan1: return anim.GetBoneTransform(HumanBodyBones.LeftIndexProximal);
                case EquipSlot.Nhan2: return anim.GetBoneTransform(HumanBodyBones.RightIndexProximal);
                default: return null;
            }
        }

        static bool DetectFemale(Animator a)
        {
            foreach (var r in a.GetComponentsInChildren<SkinnedMeshRenderer>(true))
                if (CharacterCatalog.GuessGender(r.name) == Gender.Nu) return true;
            return a.avatar != null && CharacterCatalog.GuessGender(a.avatar.name) == Gender.Nu;
        }

        [ContextMenu("Test: nhận bộ trang bị mẫu")]
        void GiveTestItems()
        {
            foreach (var id in new[] { "kiem_sat", "mu_vai", "ao_vai", "quan_vai", "giay_co", "nhan_linh", "ngoc_may_man", "ao_choang", "ba_lo", "doan_kiem" })
                inv.Add(GameDatabase.Instance.GetItem(id), 1);
        }
    }
}
