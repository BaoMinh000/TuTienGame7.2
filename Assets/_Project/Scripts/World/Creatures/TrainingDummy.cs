using UnityEngine;

namespace TuTien
{
    /// <summary>
    /// Hình nộm tập luyện: nhận đòn, hiện sát thương, không bao giờ chết, không đánh trả.
    /// Cách dùng: bấm F2 khi đang Play, hoặc kéo script này vào một GameObject trống.
    /// </summary>
    [RequireComponent(typeof(CharacterCombat))]
    public class TrainingDummy : MonoBehaviour
    {
        public float phongThu = 0f;

        HealthSystem health;

        [RuntimeInitializeOnLoadMethod]
        static void Init()
        {
            var go = new GameObject("DummySpawner");
            DontDestroyOnLoad(go);
            go.AddComponent<DummySpawner>();
        }

        class DummySpawner : MonoBehaviour
        {
            void Update()
            {
                var pl = PlayerController.Instance;
                if (pl == null || !Input.GetKeyDown(KeyCode.F2)) return;
                var dummy = new GameObject("HinhNom");
                dummy.transform.position = pl.transform.position + pl.transform.forward * 2.5f;
                dummy.AddComponent<TrainingDummy>();
            }
        }

        void Start()
        {
            // đặt chân xuống đất (trước khi tạo collider của chính nó)
            RaycastHit hit;
            if (Physics.Raycast(transform.position + Vector3.up * 3f, Vector3.down, out hit, 30f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
                transform.position = hit.point;

            var combat = GetComponent<CharacterCombat>();
            combat.team = Team.Monster;
            combat.displayName = "Hình Nộm";

            var stats = GetComponent<CharacterStats>();
            stats.SetBase(StatType.MaxHP, 1000000f);
            stats.SetBase(StatType.Thu, phongThu);
            stats.SetBase(StatType.NeTranh, 0f);

            health = GetComponent<HealthSystem>();
            health.FillAll();
            health.OnDamaged += Refill;

            // chưa có model con thì dựng tạm: cọc + thân + đầu
            if (transform.childCount == 0)
            {
                Part(PrimitiveType.Cylinder, new Vector3(0f, 0.4f, 0f), new Vector3(0.18f, 0.4f, 0.18f));
                Part(PrimitiveType.Capsule, new Vector3(0f, 1.15f, 0f), new Vector3(0.6f, 0.45f, 0.45f));
                Part(PrimitiveType.Sphere, new Vector3(0f, 1.8f, 0f), Vector3.one * 0.35f);
            }
        }

        void Part(PrimitiveType type, Vector3 localPos, Vector3 scale)
        {
            Fx.Prim(type, new Color(0.65f, 0.45f, 0.2f), transform.position + localPos, scale, transform);
        }

        void Refill(float amount) { health.Heal(amount); }
    }
}