using System.Collections.Generic;
using UnityEngine;

namespace TuTien
{
    /// <summary>Quái vật: đi lang thang, phát hiện mục tiêu, truy đuổi, đánh và rơi đồ.</summary>
    [RequireComponent(typeof(CharacterCombat))]
    public class EnemyAI : MonoBehaviour, IMovementSource
    {
        public static readonly List<EnemyAI> All = new List<EnemyAI>();
        public float aggroRadius = 10f;
        public float leashRadius = 25f;
        public float moveSpeed = 3.2f;
        public float attackRange = 2.0f;
        public float expReward = 10f;
        public long linhThachReward = 5;
        public int tier;
        public Vector3 spawnPoint;
        public MonsterSpawner spawner;
        [Header("Dữ liệu loài (null = quái kiểu cũ của vùng)")]
        public MonsterData data;
        public int spawnEntry = -1;
        public HanhViQuai hanhVi = HanhViQuai.HungHan;
        CharacterCombat grudge;   // kẻ đã đánh mình (dùng cho quái trung lập)

        public CharacterCombat Combat { get; private set; }
        public CharacterCombat Target { get; private set; }
        float footOffset;
        public float CurrentSpeed { get; private set; }
        Vector3 wanderTarget;
        float wanderTimer;
        float retargetTimer;

        void OnEnable() { All.Add(this); }
        void OnDisable() { All.Remove(this); }

        void Start()
        {
            Combat = GetComponent<CharacterCombat>();
            footOffset = transform.position.y - Ground.HeightAt(transform.position);
            spawnPoint = transform.position;
            Combat.OnDied += HandleDied;
            Combat.OnReceivedHit += HandleHit;
        }

        void Update()
        {
            if (Combat == null || !Combat.IsAlive) return;
            float dt = Time.deltaTime;
            CurrentSpeed = 0f;
            retargetTimer -= dt;
            if (retargetTimer <= 0f) { retargetTimer = 0.4f; AcquireTarget(); }

            if (Target != null && Target.IsAlive)
            {
                float dist = Vector3.Distance(Flat(transform.position), Flat(Target.transform.position));
                if (Vector3.Distance(Flat(transform.position), Flat(spawnPoint)) > leashRadius) { Target = null; return; }
                if (dist > attackRange * 0.9f) MoveToward(Target.transform.position, moveSpeed, dt);
                else Combat.TryBasicAttack(Target, null);
            }
            else
            {
                Target = null;
                Wander(dt);
            }
        }

        void HandleHit(CharacterCombat attacker, DamageResult result)
        {
            if (hanhVi == HanhViQuai.TrungLap && attacker != null && attacker.IsAlive) grudge = attacker;
        }

        /// <summary>Đồng bọn kêu gọi: nhận mục tiêu nếu đang rảnh.</summary>
        void Alert(CharacterCombat t)
        {
            if (Combat == null || !Combat.IsAlive || t == null || !t.IsAlive) return;
            if (Target == null || !Target.IsAlive) Target = t;
        }

        void AcquireTarget()
        {
            if (Target != null && Target.IsAlive) return;
            if (hanhVi == HanhViQuai.TrungLap)
            {
                // Quái hiền: chỉ đánh kẻ đã đánh mình
                Target = grudge != null && grudge.IsAlive ? grudge : null;
                if (Target == null) grudge = null;
                return;
            }
            CharacterCombat best = null; float bd = aggroRadius * aggroRadius;
            var player = PlayerController.Instance != null ? PlayerController.Instance.Combat : null;
            if (player != null && player.IsAlive)
            {
                float d = (Flat(player.transform.position) - Flat(transform.position)).sqrMagnitude;
                if (d < bd) { bd = d; best = player; }
            }
            foreach (var n in NPCController.All)
            {
                if (n.Combat == null || !n.Combat.IsAlive) continue;
                float d = (Flat(n.transform.position) - Flat(transform.position)).sqrMagnitude;
                if (d < bd) { bd = d; best = n.Combat; }
            }
            Target = best;
            if (best != null && hanhVi == HanhViQuai.BayDan)
            {
                // Gọi cả bầy (cùng loài, trong 15m)
                foreach (var o in All)
                    if (o != this && o.data == data && (Flat(o.transform.position) - Flat(transform.position)).sqrMagnitude < 225f) o.Alert(best);
            }
        }

        void Wander(float dt)
        {
            wanderTimer -= dt;
            if (wanderTimer <= 0f)
            {
                wanderTimer = Random.Range(2f, 5f);
                Vector2 r = Random.insideUnitCircle * 6f;
                wanderTarget = spawnPoint + new Vector3(r.x, 0, r.y);
            }
            if ((Flat(wanderTarget) - Flat(transform.position)).sqrMagnitude > 0.5f) MoveToward(wanderTarget, moveSpeed * 0.4f, dt);
        }

        void MoveToward(Vector3 p, float speed, float dt)
        {
            Vector3 d = Flat(p) - Flat(transform.position);
            if (d.sqrMagnitude < 0.01f) return;
            Vector3 dir = d.normalized;
            Vector3 np = transform.position + dir * speed * dt;
            if (!IslandWorld.IsLand(np)) { wanderTimer = 0f; return; }   // không xuống biển
            transform.position = Ground.Snap(np, footOffset);
            CurrentSpeed = speed;
            transform.rotation = Quaternion.LookRotation(dir);
        }

        void HandleDied(CharacterCombat self, CharacterCombat killer)
        {
            if (killer != null)
            {
                var prog = killer.GetComponent<CharacterProgression>();
                if (prog != null) prog.AddExp(expReward);
                var inv = killer.GetComponent<Inventory>();
                if (inv != null)
                {
                    inv.AddLinhThach(linhThachReward);
                    var db = GameDatabase.Instance;
                    if (Random.value < 0.5f) inv.Add(db.GetItem("yeu_dan"), 1);
                    if (Random.value < 0.15f) inv.Add(db.GetItem("hoi_huyet_dan"), 1);
                    if (Random.value < 0.04f + tier * 0.002f) inv.Add(db.GetItem(Random.value < 0.5f ? "kiem_sat" : "nhan_linh"), 1);
                    RollSpeciesDrops(inv);
                    EventBus.Log(string.Format("Hạ {0}: +{1} tu vi, +{2} linh thạch", self.displayName, Mathf.RoundToInt(expReward), linhThachReward));
                }
                else
                {
                    var npc = killer.GetComponent<NPCController>();
                    if (npc != null) npc.linhThach += linhThachReward;
                }
            }
            if (spawner != null) spawner.NotifyDeath(this);
            CurrentSpeed = 0f;
            Destroy(gameObject, 2f);
        }

        /// <summary>Đồ rơi riêng của loài (cộng thêm vào phần rơi mặc định).</summary>
        void RollSpeciesDrops(Inventory inv)
        {
            if (data == null || data.drops == null) return;
            foreach (var d in data.drops)
            {
                if (d == null || d.item == null || Random.value >= d.tyLe) continue;
                int n = Random.Range(Mathf.Max(1, d.min), Mathf.Max(d.min, d.max) + 1);
                inv.Add(d.item, n);
                EventBus.Log("Nhặt được " + n + " " + d.item.tenItem);
            }
        }

        static Vector3 Flat(Vector3 v) { v.y = 0; return v; }
    }
}
