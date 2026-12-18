using System.Collections.Generic;
using UnityEngine;

namespace TuTien
{
    /// <summary>
    /// Sinh quái theo vùng (chỉ trên đất liền), hồi sinh sau một thời gian.
    /// Quái chỉ HOẠT ĐỘNG khi người chơi đến gần (activeRange): ở xa thì tắt hẳn object để giảm tải cho máy.
    ///
    /// Nguồn sinh quái là các "nhóm" (Group):
    ///  - MonsterZone đặt tay trong scene (ưu tiên): mỗi zone là một nhóm, quái sinh ra làm con của zone.
    ///  - RegionData.quai: loài nào CHƯA có MonsterZone trong vùng thì rải ngẫu nhiên quanh tâm vùng như cũ.
    ///  - Vùng không khai báo quai và không có zone: dùng soLuongQuai kiểu cũ.
    /// </summary>
    public class MonsterSpawner : MonoBehaviour
    {
        sealed class Group
        {
            public MonsterData data;          // null = quái chung kiểu cũ
            public int count;
            public Vector3 center;
            public float rMin, rMax;
            public int minTier = -1, maxTier = -1;   // -1 = kế thừa
            public float respawn;             // 0 = kế thừa
            public float activeRange;
            public Transform parent;
            public Vector3 pack;              // tâm bầy (loài đi bầy)
            public bool far;                  // người chơi ở quá xa nhóm này
        }
        struct Pending { public float time; public int group; }
        struct Member { public GameObject go; public int group; }

        public RegionData region;
        public float respawnDelay = 25f;
        [Tooltip("Người chơi cách quái trong bán kính này (mét) thì quái mới hoạt động. MonsterZone có thể ghi đè riêng.")]
        public float activeRange = 160f;

        readonly List<Group> groups = new List<Group>();
        readonly List<Pending> pendingRespawns = new List<Pending>();
        readonly List<Member> members = new List<Member>();
        Transform defaultParent;
        int alive;
        float scanTimer;

        /// <param name="zones">MonsterZone thuộc vùng này (có thể null).</param>
        /// <param name="container">Object rỗng chứa quái không thuộc zone nào (vd Regions/Region_x/Monsters).</param>
        public void Init(RegionData r, IList<MonsterZone> zones = null, Transform container = null)
        {
            region = r;
            defaultParent = container != null ? container : transform;

            var covered = new HashSet<MonsterData>();
            if (zones != null)
            {
                foreach (var z in zones)
                {
                    if (z == null || !z.IsValid) continue;
                    covered.Add(z.monster);
                    groups.Add(new Group
                    {
                        data = z.monster,
                        count = z.soLuong,
                        center = z.transform.position,
                        rMin = Mathf.Min(z.minRadius, z.radius),
                        rMax = Mathf.Max(1f, z.radius),
                        minTier = z.minTier,
                        maxTier = z.maxTier,
                        respawn = z.respawnDelay,
                        activeRange = z.activeRange > 0f ? z.activeRange : activeRange,
                        parent = z.transform
                    });
                }
            }

            if (r.HasMonsterList)
            {
                foreach (var entry in r.quai)
                {
                    if (entry == null || entry.monster == null || covered.Contains(entry.monster)) continue;
                    bool boss = entry.monster.laBoss;
                    groups.Add(new Group
                    {
                        data = entry.monster,
                        count = entry.soLuong,
                        center = r.center,
                        rMin = boss ? r.radius * 0.3f : 0f,                 // boss ở vòng giữa vùng
                        rMax = boss ? r.radius * 0.6f : r.radius * 0.85f,
                        activeRange = activeRange,
                        parent = defaultParent
                    });
                }
            }
            else if (groups.Count == 0)
            {
                groups.Add(new Group { data = null, count = r.soLuongQuai, center = r.center, rMin = 0f, rMax = r.radius * 0.85f, activeRange = activeRange, parent = defaultParent });
            }

            for (int g = 0; g < groups.Count; g++)
            {
                groups[g].pack = PointIn(groups[g]);
                for (int i = 0; i < groups[g].count; i++) SpawnOne(g);
            }
        }

        static Vector3 PointIn(Group g) { return IslandWorld.RandomLandPoint(g.center, g.rMin, g.rMax); }

        void SpawnOne(int gi)
        {
            if (gi < 0 || gi >= groups.Count) return;
            var g = groups[gi];
            MonsterData d = g.data;
            Vector3 pos;
            if (d != null && d.hanhVi == HanhViQuai.BayDan)
            {
                Vector2 q = Random.insideUnitCircle * 5f;
                pos = g.pack + new Vector3(q.x, 0, q.y);
                if (!IslandWorld.IsLand(pos)) pos = g.pack;
            }
            else pos = PointIn(g);
            Vector3 start = IslandWorld.StartPoint();
            if (Vector3.Distance(new Vector3(pos.x, 0, pos.z), new Vector3(start.x, 0, start.z)) < 6f) pos += new Vector3(10, 0, 10); // không sinh quái ngay chỗ spawn

            // cấp: zone > MonsterData > vùng
            int lo = region.minTier, hi = region.maxTier;
            if (d != null)
            {
                if (d.minTier >= 0) lo = d.minTier;
                if (d.maxTier >= 0) hi = d.maxTier;
            }
            if (g.minTier >= 0) lo = g.minTier;
            if (g.maxTier >= 0) hi = g.maxTier;
            if (hi < lo) hi = lo;
            int tier = Random.Range(lo, hi + 1) + (d != null ? d.tierBonus : 0);

            var m = CharacterFactory.CreateMonster(region, tier, pos, d);
            if (m == null) return;
            m.transform.SetParent(g.parent != null ? g.parent : transform, true);
            var ai = m.GetComponent<EnemyAI>();
            if (ai != null)
            {
                ai.spawner = this;
                ai.spawnEntry = gi;     // chỉ số nhóm (zone) của con quái này
            }
            members.Add(new Member { go = m, group = gi });
            alive++;
        }

        public void NotifyDeath(EnemyAI e)
        {
            alive--;
            int gi = e != null ? e.spawnEntry : -1;
            if (gi < 0 || gi >= groups.Count) return;
            float delay = respawnDelay;
            if (e.data != null && e.data.respawnDelay > 0f) delay = e.data.respawnDelay;
            if (groups[gi].respawn > 0f) delay = groups[gi].respawn;
            pendingRespawns.Add(new Pending { time = Time.time + delay, group = gi });
        }

        void Update()
        {
            for (int i = pendingRespawns.Count - 1; i >= 0; i--)
                if (Time.time >= pendingRespawns[i].time)
                {
                    int gi = pendingRespawns[i].group;
                    pendingRespawns.RemoveAt(i);
                    SpawnOne(gi);
                }

            scanTimer -= Time.deltaTime;
            if (scanTimer > 0f) return;
            scanTimer = 0.5f;
            UpdateActivity();
        }

        void UpdateActivity()
        {
            var p = PlayerController.Instance;
            if (p == null) return;
            Vector3 pp = p.transform.position;
            // cả nhóm ở quá xa thì khỏi xét từng con
            foreach (var g in groups)
            {
                float dc = Vector2.Distance(new Vector2(pp.x, pp.z), new Vector2(g.center.x, g.center.z));
                g.far = dc > g.rMax + g.activeRange * 1.2f;
            }

            for (int i = members.Count - 1; i >= 0; i--)
            {
                var mem = members[i];
                var m = mem.go;
                if (m == null) { members.RemoveAt(i); continue; }
                var g = groups[mem.group];
                bool on = m.activeSelf;
                bool want;
                if (g.far) want = false;
                else
                {
                    Vector3 mp = m.transform.position;
                    float d = Vector2.Distance(new Vector2(pp.x, pp.z), new Vector2(mp.x, mp.z));
                    want = on ? d < g.activeRange * 1.15f : d < g.activeRange;   // trễ nhẹ để khỏi nhấp nháy ở ranh giới
                }
                if (want == on) continue;
                if (on)
                {
                    var ai = m.GetComponent<EnemyAI>();
                    if (ai != null && ai.Combat != null && !ai.Combat.IsAlive) continue;   // đang chết, để tự huỷ
                }
                m.SetActive(want);
            }
        }
    }
}
