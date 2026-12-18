using System;
using System.Collections.Generic;
using UnityEngine;

namespace TuTien
{
    [Serializable]
    public struct PlayerPrefabRule
    {
        [Tooltip("ID nhân vật / model (để trống nếu áp dụng chung theo giới tính hoặc làm mặc định)")]
        public string characterId;
        [Tooltip("Giới tính áp dụng (để trống nếu áp dụng mọi giới tính)")]
        public string gender;
        public GameObject prefab;
    }

    [Serializable]
    public struct NpcPrefabRule
    {
        [Tooltip("ID môn phái (để trống nếu áp dụng cho NPC tự do / chung)")]
        public string factionId;
        [Tooltip("Chỉ áp dụng cho Hunter (isHunter == true)")]
        public bool hunterOnly;
        [Tooltip("Chỉ áp dụng cho Trưởng lão (tier >= 10)")]
        public bool elderOnly;
        public GameObject[] prefabs;
    }

    [Serializable]
    public struct MonsterPrefabRule
    {
        [Tooltip("ID vùng (vd: trung_chau), ưu tiên cao hơn monsterElement")]
        public string regionId;
        [Tooltip("Ngũ hành quái của vùng (dùng khi không khớp regionId)")]
        public NguHanh monsterElement;
        public bool matchElement;
        public GameObject[] prefabs;
    }

    [Serializable]
    public struct ResourceNodePrefabRule
    {
        [Tooltip("ID vật phẩm / tài nguyên (vd: linh_thao, yeu_dan). Để trống nếu làm rule chung")]
        public string itemId;
        public GameObject[] prefabs;
    }
}
