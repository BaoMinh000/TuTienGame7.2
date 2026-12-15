using System;
using System.Collections.Generic;
using UnityEngine;

namespace TuTien
{
    /// <summary>Một dòng "đặc sản" của vùng: vật phẩm thu thập và số điểm rải trong vùng đó.</summary>
    [Serializable]
    public class RegionResource
    {
        [Tooltip("Vật phẩm thu thập. Phải bật 'Can Gather' trong ItemData và có trong GameDatabase.")]
        public ItemData item;
        [Tooltip("Số điểm thu thập của vật phẩm này trong vùng. Ghi đè số mặc định của vật phẩm; 0 = không xuất hiện ở vùng này.")]
        public int soLuong = 4;
    }

    /// <summary>Một loài quái sống ở vùng và số con tồn tại cùng lúc (chết thì hồi sinh).</summary>
    [Serializable]
    public class RegionMonster
    {
        public MonsterData monster;
        [Tooltip("Số con tồn tại cùng lúc trong vùng.")]
        public int soLuong = 3;
    }

    /// <summary>Một loài linh thú hoang dã sống ở vùng (khế ước được).</summary>
    [Serializable]
    public class RegionLinhThu
    {
        public LinhThuData linhThu;
        [Tooltip("Số con rải khi vào game.")] public int soLuong = 1;
        [Tooltip("Xác suất mỗi con xuất hiện (0..1). Đặt thấp cho thú hiếm.")] [Range(0f, 1f)] public float tyLe = 1f;
    }

    [CreateAssetMenu(menuName = "TuTien/Region", fileName = "Region")]
    public class RegionData : ScriptableObject
    {
        public string id;
        public string tenVung;
        public string canhGioiDeNghi;
        public float linhKhiMultiplier = 1f;
        public Vector3 center;
        public float radius = 35f;
        public int minTier;
        public int maxTier = 3;
        public NguHanh monsterElement = NguHanh.None;
        public string monsterName = "Yêu thú";
        public Color mau = Color.green;
        [Tooltip("Chỉ dùng khi danh sách 'Quai' bên dưới trống (kiểu cũ: một loại quái chung của vùng).")]
        public int soLuongQuai = 8;
        [Header("Quái vật của vùng")]
        [Tooltip("Các loài quái sống ở vùng này. Trống = dùng kiểu cũ (monsterName + soLuongQuai).")]
        public List<RegionMonster> quai = new List<RegionMonster>();
        [Header("Linh thú hoang dã của vùng")]
        [Tooltip("Linh thú đặc trưng của vùng. Linh thú không gán vùng nào vẫn rải quanh Trung Châu như cũ.")]
        public List<RegionLinhThu> linhThu = new List<RegionLinhThu>();
        [Header("Đặc sản (tài nguyên riêng của vùng)")]
        [Tooltip("Thêm vật phẩm chỉ có ở vùng này, hoặc đổi số lượng của vật phẩm vốn rải đều (đặt 0 để vùng này không có).")]
        public List<RegionResource> dacSan = new List<RegionResource>();

        /// <summary>Có khai báo loài quái riêng không.</summary>
        public bool HasMonsterList
        {
            get
            {
                if (quai == null) return false;
                for (int i = 0; i < quai.Count; i++) if (quai[i] != null && quai[i].monster != null && quai[i].soLuong > 0) return true;
                return false;
            }
        }
    }

    public struct ResourceSpawn
    {
        public ItemData item;
        public int count;
    }

    /// <summary>
    /// Quyết định mỗi vùng rải bao nhiêu điểm thu thập của từng vật phẩm:
    /// 1) vật phẩm 'canGather' có 'nodesPerRegion' &gt; 0 được rải đều mọi vùng;
    /// 2) 'dacSan' của vùng ghi đè số lượng đó (hoặc thêm vật phẩm chỉ có ở vùng này).
    /// </summary>
    public static class ResourceSpawnPlan
    {
        public static List<ResourceSpawn> For(RegionData region, ItemData[] items)
        {
            var plan = new List<ResourceSpawn>();
            var index = new Dictionary<string, int>();   // id vật phẩm -> vị trí trong plan

            if (items != null)
            {
                foreach (var it in items)
                {
                    if (it == null || !it.canGather || it.nodesPerRegion <= 0 || string.IsNullOrEmpty(it.id) || index.ContainsKey(it.id)) continue;
                    index[it.id] = plan.Count;
                    plan.Add(new ResourceSpawn { item = it, count = it.nodesPerRegion });
                }
            }

            if (region != null && region.dacSan != null)
            {
                foreach (var e in region.dacSan)
                {
                    if (e == null || e.item == null || string.IsNullOrEmpty(e.item.id)) continue;
                    if (!e.item.canGather)
                    {
                        Debug.LogWarning("[Tài nguyên] Vùng '" + region.id + "' khai báo đặc sản '" + e.item.id + "' nhưng vật phẩm chưa bật 'Can Gather'.");
                        continue;
                    }
                    int n = Mathf.Max(0, e.soLuong), i;
                    var spawn = new ResourceSpawn { item = e.item, count = n };
                    if (index.TryGetValue(e.item.id, out i)) plan[i] = spawn;
                    else { index[e.item.id] = plan.Count; plan.Add(spawn); }
                }
            }

            plan.RemoveAll(p => p.count <= 0);
            return plan;
        }
    }
}
