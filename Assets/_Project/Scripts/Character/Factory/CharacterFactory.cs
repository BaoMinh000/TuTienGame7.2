using System;
using UnityEngine;

namespace TuTien
{
    /// <summary>Dựng nhân vật, quái, linh thú và tài nguyên từ prefab hoặc primitive và gắn đúng thứ tự component.</summary>
    public static partial class CharacterFactory
    {
        static readonly string[] Ho = { "Lâm", "Trần", "Lý", "Vương", "Triệu", "Tiêu", "Diệp", "Mộ Dung", "Âu Dương", "Hoàng" };
        static readonly string[] Ten = { "Phong", "Vân", "Hạo", "Nguyệt", "Thanh", "Tuyết", "Minh", "Kiếm", "Lăng", "Khải", "Dao", "Ngọc" };

        static NpcPrefabRule[] s_npcRules;
        static GameObject[] s_defaultNpcPrefabs;
        static MonsterPrefabRule[] s_monsterRules;
        static GameObject[] s_defaultMonsterPrefabs;
        static GameObject[] s_linhThuPrefabs;
        static GameObject s_resourceNodePrefab;
        static GameObject[] s_playerPrefabs;
        static PlayerPrefabRule[] s_playerRules;

        static ResourceNodePrefabRule[] s_resourceNodeRules;
        static GameObject[] s_resourceNodePrefabs;

        public static void ConfigurePrefabs(
            NpcPrefabRule[] npcRules,
            GameObject[] defaultNpcPrefabs,
            MonsterPrefabRule[] monsterRules,
            GameObject[] defaultMonsterPrefabs,
            GameObject[] linhThuPrefabs,
            GameObject resourceNodePrefab,
            GameObject[] playerPrefabs = null,
            PlayerPrefabRule[] playerRules = null,
            ResourceNodePrefabRule[] resourceNodeRules = null,
            GameObject[] resourceNodePrefabs = null)
        {
            s_npcRules = npcRules;
            s_defaultNpcPrefabs = defaultNpcPrefabs;
            s_monsterRules = monsterRules;
            s_defaultMonsterPrefabs = defaultMonsterPrefabs;
            s_linhThuPrefabs = linhThuPrefabs;
            s_resourceNodePrefab = resourceNodePrefab;
            s_playerPrefabs = playerPrefabs;
            s_playerRules = playerRules;
            s_resourceNodeRules = resourceNodeRules;
            s_resourceNodePrefabs = resourceNodePrefabs;
        }

        public static string RandomName(System.Random rng) { return Ho[rng.Next(Ho.Length)] + " " + Ten[rng.Next(Ten.Length)]; }

        static GameObject Body(string name, Color color, Vector3 pos, Vector3 scale, PrimitiveType shape = PrimitiveType.Capsule)
        {
            var go = Fx.Prim(shape, color, pos, scale);
            go.name = name;
            return go;
        }

        static GameObject PickRandom(GameObject[] pool, System.Random rng = null)
        {
            if (pool == null || pool.Length == 0) return null;
            int count = 0;
            for (int i = 0; i < pool.Length; i++)
                if (pool[i] != null) count++;
            if (count == 0) return null;

            int target = rng != null ? rng.Next(count) : UnityEngine.Random.Range(0, count);
            for (int i = 0; i < pool.Length; i++)
            {
                if (pool[i] == null) continue;
                if (target == 0) return pool[i];
                target--;
            }
            return null;
        }

        static int StableHash(string s)
        {
            unchecked { int h = 23; foreach (var ch in s) h = h * 31 + ch; return h; }
        }

    }
}