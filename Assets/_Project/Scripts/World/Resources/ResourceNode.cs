using System.Collections.Generic;
using UnityEngine;

namespace TuTien
{
    /// <summary>Điểm tài nguyên (linh thảo, khoáng): có thể thu thập và tự hồi sinh.</summary>
    public class ResourceNode : MonoBehaviour
    {
        public static readonly List<ResourceNode> All = new List<ResourceNode>();
        public string itemId = "linh_thao";
        public int amount = 1;
        public float respawnTime = 45f;
        public long linhThachDrop = 8;
        public bool Available { get; private set; }
        float respawnAt;
        Renderer[] rends;
        Collider[] cols;

        bool initialized;
        // Chỉ đặt Available = true lần đầu: bị ẩn rồi bật lại (vào/ra Bí Cảnh) thì giữ nguyên trạng thái đã thu thập
        void OnEnable() { All.Add(this); if (!initialized) { Available = true; initialized = true; } }
        void OnDisable() { All.Remove(this); }

        void Update()
        {
            if (!Available && Time.time >= respawnAt) { Available = true; SetVisible(true); }
        }

        void SetVisible(bool v)
        {
            if (rends == null) rends = GetComponentsInChildren<Renderer>();
            foreach (var r in rends) if (r != null) r.enabled = v;
            // Ẩn thì tắt luôn collider, tránh "vật vô hình" chặn đường hoặc làm nhân vật bị nâng lên
            if (cols == null) cols = GetComponentsInChildren<Collider>();
            foreach (var c in cols) if (c != null) c.enabled = v;
        }

        public bool Harvest(CharacterCombat who)
        {
            if (!Available) return false;
            Available = false; respawnAt = Time.time + respawnTime; SetVisible(false);
            var item = string.IsNullOrEmpty(itemId) ? null : GameDatabase.Instance.GetItem(itemId);
            if (item == null) Debug.LogWarning("[ResourceNode] Không thấy vật phẩm '" + itemId + "' trong GameDatabase (đã kéo asset vào mảng Items chưa?).", this);

            var inv = who != null ? who.GetComponent<Inventory>() : null;
            if (inv != null)
            {
                if (item != null) inv.Add(item, amount);
                if (linhThachDrop > 0) inv.AddLinhThach(linhThachDrop);
                string msg = item != null ? "Thu thập được " + amount + " " + item.tenItem : "Thu thập được tài nguyên";
                if (linhThachDrop > 0) msg += " (+" + linhThachDrop + " linh thạch)";
                EventBus.Log(msg);
            }
            else
            {
                // NPC không có túi đồ: quy ra linh thạch (tiền kèm theo, nếu không có thì theo giá bán của vật phẩm)
                var npc = who != null ? who.GetComponent<NPCController>() : null;
                if (npc != null) npc.linhThach += linhThachDrop > 0 ? linhThachDrop : (item != null ? item.giaBan * amount : 0);
            }
            return true;
        }

        public static ResourceNode Nearest(Vector3 pos, float maxDist)
        {
            ResourceNode best = null; float bd = maxDist * maxDist;
            foreach (var r in All)
            {
                if (!r.Available) continue;
                float d = (r.transform.position - pos).sqrMagnitude;
                if (d < bd) { bd = d; best = r; }
            }
            return best;
        }
    }
}
