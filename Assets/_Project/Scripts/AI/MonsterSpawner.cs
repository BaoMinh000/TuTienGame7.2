using System.Collections.Generic;
using UnityEngine;

namespace TuTien
{
    /// <summary>
    /// Sinh quái theo vùng, hồi sinh sau một thời gian.
    /// Vùng có danh sách 'quai' thì sinh từng loài theo số lượng khai báo; không có thì dùng kiểu cũ.
    /// </summary>
    public class MonsterSpawner : MonoBehaviour
    {
        struct Pending { public float time; public int entry; }

        public RegionData region;
        public float respawnDelay = 25f;
        readonly List<Pending> pendingRespawns = new List<Pending>();
        Vector3[] packCenters;     // tâm bầy của từng loài đi bầy
        int alive;

        public void Init(RegionData r)
        {
            region = r;
            if (r.HasMonsterList)
            {
                packCenters = new Vector3[r.quai.Count];
                for (int e = 0; e < r.quai.Count; e++)
                {
                    var entry = r.quai[e];
                    if (entry == null || entry.monster == null) continue;
                    packCenters[e] = RandomPoint(entry.monster.laBoss);
                    for (int i = 0; i < entry.soLuong; i++) SpawnOne(e);
                }
            }
            else
            {
                for (int i = 0; i < r.soLuongQuai; i++) SpawnOne(-1);
            }
        }

        Vector3 RandomPoint(bool boss)
        {
            Vector2 p = boss
                ? Random.insideUnitCircle.normalized * (region.radius * Random.Range(0.3f, 0.6f))   // boss ở vòng giữa
                : Random.insideUnitCircle * (region.radius * 0.85f);
            return region.center + new Vector3(p.x, 0, p.y);
        }

        void SpawnOne(int entry)
        {
            MonsterData d = entry >= 0 ? region.quai[entry].monster : null;
            Vector3 pos;
            if (d != null && d.hanhVi == HanhViQuai.BayDan && packCenters != null)
            {
                Vector2 q = Random.insideUnitCircle * 5f;
                pos = packCenters[entry] + new Vector3(q.x, 0, q.y);
            }
            else pos = RandomPoint(d != null && d.laBoss);
            if (Vector3.Distance(pos, Vector3.zero) < 6f) pos += new Vector3(10, 0, 10); // không sinh quái ngay chỗ spawn

            int lo = region.minTier, hi = region.maxTier;
            if (d != null)
            {
                if (d.minTier >= 0) lo = d.minTier;
                if (d.maxTier >= 0) hi = d.maxTier;
            }
            if (hi < lo) hi = lo;
            int tier = Random.Range(lo, hi + 1) + (d != null ? d.tierBonus : 0);

            var m = CharacterFactory.CreateMonster(region, tier, pos, d);
            var ai = m.GetComponent<EnemyAI>();
            ai.spawner = this;
            ai.spawnEntry = entry;
            alive++;
        }

        public void NotifyDeath(EnemyAI e)
        {
            alive--;
            float delay = e != null && e.data != null && e.data.respawnDelay > 0f ? e.data.respawnDelay : respawnDelay;
            pendingRespawns.Add(new Pending { time = Time.time + delay, entry = e != null ? e.spawnEntry : -1 });
        }

        void Update()
        {
            for (int i = pendingRespawns.Count - 1; i >= 0; i--)
                if (Time.time >= pendingRespawns[i].time)
                {
                    int entry = pendingRespawns[i].entry;
                    pendingRespawns.RemoveAt(i);
                    SpawnOne(entry);
                }
        }
    }
}
