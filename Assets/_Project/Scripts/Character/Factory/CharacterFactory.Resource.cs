using System;
using UnityEngine;

namespace TuTien
{
    public static partial class CharacterFactory
    {
        static GameObject ResolveResourceNodePrefab(string itemId, ItemData item)
        {
            // 1. Ưu tiên rule khớp itemId trong danh sách nhiều prefab
            if (s_resourceNodeRules != null && !string.IsNullOrEmpty(itemId))
            {
                for (int i = 0; i < s_resourceNodeRules.Length; i++)
                {
                    var rule = s_resourceNodeRules[i];
                    if (!string.IsNullOrEmpty(rule.itemId) &&
                        string.Equals(rule.itemId, itemId, StringComparison.OrdinalIgnoreCase))
                    {
                        var chosen = PickRandom(rule.prefabs);
                        if (chosen != null) return chosen;
                    }
                }
            }

            // 2. Prefab riêng khai báo ngay trong ItemData
            if (item != null && item.nodePrefab != null) return item.nodePrefab;

            // 3. Danh sách nhiều prefab chung (chỉ cho vật phẩm KHÔNG có rule/prefab riêng)
            var fromList = PickRandom(s_resourceNodePrefabs);
            if (fromList != null) return fromList;

            // 4. Prefab đơn dự phòng
            if (s_resourceNodePrefab != null) return s_resourceNodePrefab;

            return null;
        }

        static string ResolveResourceNodeName(string itemId)
        {
            if (!string.IsNullOrEmpty(itemId) && GameDatabase.Instance != null)
            {
                var item = GameDatabase.Instance.GetItem(itemId);
                if (item != null && !string.IsNullOrEmpty(item.tenItem))
                    return item.tenItem;
            }
            return string.IsNullOrEmpty(itemId) ? "LinhThao" : itemId;
        }
        public static GameObject CreateResourceNode(Vector3 pos, string itemId)
        {
            Vector3 groundPos = Ground.Snap(new Vector3(pos.x, 0f, pos.z));
            string nodeName = ResolveResourceNodeName(itemId);

            var item = !string.IsNullOrEmpty(itemId) && GameDatabase.Instance != null ? GameDatabase.Instance.GetItem(itemId) : null;
            if (item == null && !string.IsNullOrEmpty(itemId))
                Debug.LogWarning("[CreateResourceNode] Không thấy vật phẩm '" + itemId + "' trong GameDatabase (kéo asset vào mảng Items của Resources/GameDatabase).");

            // Bước 1: rule theo itemId, prefab riêng của vật phẩm, danh sách chung, prefab dự phòng
            var prefab = ResolveResourceNodePrefab(itemId, item);

            // Bước 2: nếu không có prefab nào, kiểm tra dữ liệu (lấy tên/màu từ ItemData nếu có)
            bool hasItemData = item != null;

            GameObject go;
            if (prefab != null)
            {
                go = UnityEngine.Object.Instantiate(prefab, groundPos, Quaternion.identity);
                go.name = nodeName;
            }
            else
            {
                // Bước 3: Dữ liệu không có prefab riêng -> dùng hình khối primitive Cylinder
                Color primColor = hasItemData
                    ? item.mau
                    : new Color(0.3f, 0.95f, 0.45f);
                go = Body(
                    nodeName,
                    primColor,
                    groundPos + Vector3.up * 0.4f,
                    new Vector3(0.6f, 0.8f, 0.6f),
                    PrimitiveType.Cylinder
                );
            }

            var n = go.TryGetComponent<ResourceNode>(out var existingN)
                ? existingN
                : go.AddComponent<ResourceNode>();
            n.itemId = itemId;
            // Vật phẩm thu thập được: lấy số lượng, tiền kèm theo, thời gian hồi từ chính ItemData
            if (item != null && item.canGather)
            {
                n.amount = Mathf.Max(1, item.gatherAmount);
                n.linhThachDrop = item.gatherLinhThach;
                n.respawnTime = Mathf.Max(1f, item.respawnTime);
            }
            return go;
        }
    }
}
