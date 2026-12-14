using System.Collections.Generic;
using UnityEngine;

namespace TuTien
{
    public class EquipmentVisual : MonoBehaviour
    {
        Inventory inv;
        Animator anim;
        readonly Dictionary<EquipSlot, GameObject> objects = new Dictionary<EquipSlot, GameObject>();
        readonly Dictionary<EquipSlot, ItemData> items = new Dictionary<EquipSlot, ItemData>();
        static readonly System.Array slots = System.Enum.GetValues(typeof(EquipSlot));

        void Awake() { inv = GetComponent<Inventory>(); }

        void LateUpdate()
        {
            // Đổi nhân vật thì gắn lại toàn bộ
            var current = GetComponentInChildren<Animator>();
            if (current != anim)
            {
                foreach (var o in objects.Values) if (o) Destroy(o);
                objects.Clear(); items.Clear();
                anim = current;
            }
            if (anim == null || !anim.isHuman) return;

            foreach (EquipSlot slot in slots)
            {
                InventorySlot s;
                ItemData item = inv.equipped.TryGetValue(slot, out s) ? s.Item : null;
                ItemData old; items.TryGetValue(slot, out old);
                GameObject go; objects.TryGetValue(slot, out go);

                if (item != old)   // mặc, tháo hoặc đổi đồ
                {
                    if (go) Destroy(go);
                    go = null;
                    Transform bone = Bone(slot);
                    if (item != null && item.model != null && bone != null)
                    {
                        go = Instantiate(item.model, bone, false);
                        foreach (var c in go.GetComponentsInChildren<Collider>()) Destroy(c);
                        foreach (var r in go.GetComponentsInChildren<Rigidbody>()) Destroy(r);
                    }
                    objects[slot] = go;
                    items[slot] = item;
                }

                if (go)   // cập nhật liên tục để chỉnh được lúc đang Play
                {
                    go.transform.localPosition = item.modelPos;
                    go.transform.localRotation = Quaternion.Euler(item.modelRot);
                    go.transform.localScale = item.model.transform.localScale * item.modelScale;
                }
            }
        }

        Transform Bone(EquipSlot slot)
        {
            switch (slot)
            {
                case EquipSlot.VuKhi: return anim.GetBoneTransform(HumanBodyBones.RightHand);
                case EquipSlot.Dau: return anim.GetBoneTransform(HumanBodyBones.Head);
                case EquipSlot.Ngoc: return anim.GetBoneTransform(HumanBodyBones.Chest);
                case EquipSlot.Nhan1: return anim.GetBoneTransform(HumanBodyBones.LeftIndexProximal);
                case EquipSlot.Nhan2: return anim.GetBoneTransform(HumanBodyBones.RightIndexProximal);
                default: return null;
            }
        }

        [ContextMenu("Test: nhận kiếm và mũ")]
        void GiveTestItems()
        {
            inv.Add(GameDatabase.Instance.GetItem("kiem_sat"), 1);
            inv.Add(GameDatabase.Instance.GetItem("mu_vai"), 1);
        }
    }
}