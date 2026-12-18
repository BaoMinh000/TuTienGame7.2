using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace TuTien
{
    /// <summary>
    /// Khu tài nguyên: dùng cho MỎ (đá, quặng...) và KHU ITEM (thảo dược...) — cùng một thành phần.
    /// - Có ResourceSlot con: mỗi slot là MỘT điểm đặt node cố định (slot có thể ghi đè vật phẩm). Dùng cho mỏ đặt tay từng điểm.
    /// - Không có slot: rải ngẫu nhiên 'soLuong' node vật phẩm 'item' trong khu.
    /// Vật phẩm nào đã có ResourceZone trong vùng thì không rải ngẫu nhiên khắp vùng theo ItemData/RegionData.dacSan nữa.
    /// Vật phẩm phải bật canGather trong ItemData.
    /// </summary>
    [AddComponentMenu("TuTien/Zone/Resource Zone (Mỏ / Item)")]
    public class ResourceZone : ZoneBase
    {
        [Tooltip("Vật phẩm mặc định của khu (slot có thể ghi đè).")]
        public ItemData item;
        [Min(0)] [Tooltip("Số node rải ngẫu nhiên khi khu KHÔNG có slot con. Có slot thì bỏ qua số này.")]
        public int soLuong = 4;

        protected override Color GizmoColor { get { return new Color(0.95f, 0.8f, 0.2f); } }
        protected override string GizmoLabel
        {
            get
            {
                int slots = GetComponentsInChildren<ResourceSlot>(true).Length;
                return "Tài nguyên: " + (item != null ? item.name : "(theo slot)") + (slots > 0 ? " | " + slots + " slot" : " x" + soLuong);
            }
        }

        /// <summary>Thêm id vật phẩm mà khu này phụ trách (để vùng bỏ qua kiểu rải cũ cho vật phẩm đó).</summary>
        public void CollectItemIds(HashSet<string> set)
        {
            if (item != null && !string.IsNullOrEmpty(item.id)) set.Add(item.id);
            foreach (var s in GetComponentsInChildren<ResourceSlot>(false))
                if (s.item != null && !string.IsNullOrEmpty(s.item.id)) set.Add(s.item.id);
        }

        bool Valid(ItemData it)
        {
            if (it == null || string.IsNullOrEmpty(it.id)) { Debug.LogWarning("[ResourceZone] '" + name + "': chưa gán vật phẩm.", this); return false; }
            if (!it.canGather) { Debug.LogWarning("[ResourceZone] '" + name + "': vật phẩm '" + it.id + "' chưa bật canGather trong ItemData.", this); return false; }
            return true;
        }

        /// <summary>Sinh node. Trả về số node đã tạo.</summary>
        public int SpawnNodes()
        {
            int n = 0;
            var slots = GetComponentsInChildren<ResourceSlot>(false);
            if (slots.Length > 0)
            {
                foreach (var s in slots)
                {
                    var it = s.item != null ? s.item : item;
                    if (!Valid(it)) continue;
                    var go = CharacterFactory.CreateResourceNode(s.transform.position, it.id);
                    if (go == null) continue;
                    go.transform.SetParent(s.transform, true);
                    s.node = go.GetComponent<ResourceNode>();
                    n++;
                }
            }
            else if (Valid(item))
            {
                for (int i = 0; i < soLuong; i++)
                {
                    var go = CharacterFactory.CreateResourceNode(RandomPoint(), item.id);
                    if (go == null) continue;
                    Adopt(go);
                    n++;
                }
            }
            return n;
        }

#if UNITY_EDITOR
        [ContextMenu("Rải slot ngẫu nhiên theo 'So Luong' (thêm vào)")]
        void ScatterSlots()
        {
            int existing = GetComponentsInChildren<ResourceSlot>(true).Length;
            for (int i = 0; i < soLuong; i++)
            {
                Vector3 p = transform.position;
                for (int t = 0; t < 30; t++)
                {
                    float r = Mathf.Sqrt(Mathf.Lerp(minRadius * minRadius, radius * radius, Random.value));
                    float a = Random.value * Mathf.PI * 2f;
                    p = transform.position + new Vector3(Mathf.Cos(a) * r, 0, Mathf.Sin(a) * r);
                    if (EditorHeight(p) > IslandWorld.SeaLevel + 1f) break;
                }
                p.y = EditorHeight(p);
                var go = new GameObject("Slot_" + (existing + i + 1).ToString("00"));
                Undo.RegisterCreatedObjectUndo(go, "Rải slot");
                go.transform.SetParent(transform, false);
                go.transform.position = p;
                go.AddComponent<ResourceSlot>();
            }
            EditorUtility.SetDirty(this);
        }

        [ContextMenu("Xoá hết slot con")]
        void ClearSlots()
        {
            foreach (var s in GetComponentsInChildren<ResourceSlot>(true))
                if (s != null) Undo.DestroyObjectImmediate(s.gameObject);
        }
#endif
    }

    /// <summary>MỘT điểm đặt node trong mỏ. Kéo vị trí object này để chỉnh chỗ node mọc.</summary>
    [AddComponentMenu("TuTien/Zone/Resource Slot")]
    public class ResourceSlot : MonoBehaviour
    {
        [Tooltip("Để trống = dùng vật phẩm của ResourceZone cha.")]
        public ItemData item;
        /// <summary>Node đang đứng ở slot (chỉ có khi đang Play).</summary>
        [System.NonSerialized] public ResourceNode node;

#if UNITY_EDITOR
        void OnDrawGizmos()
        {
            Gizmos.color = new Color(1f, 0.9f, 0.3f, 0.9f);
            Gizmos.DrawWireCube(transform.position + Vector3.up * 0.5f, new Vector3(0.8f, 1f, 0.8f));
        }
#endif
    }
}
