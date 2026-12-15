using System;
using UnityEngine;

namespace TuTien
{
    /// <summary>
    /// Dữ liệu bản đồ thế giới: sương mù khám phá (đi tới đâu sáng tới đó), điểm đánh dấu điểm đến
    /// và các texture dựng sẵn (hình tròn, vòng, mũi tên) cho minimap + bản đồ lớn trong HUD.
    /// Tự tạo khi cần (Singleton), không phải gắn vào scene.
    ///
    /// Phạm vi bản đồ: WorldMin .. WorldMin + WorldSize (mặc định -140..140, các vùng hiện tại nằm trong ±115).
    /// Nếu thêm vùng xa hơn thì tăng Cells; save cũ vẫn đọc được nhưng vùng đã khám phá sẽ lệch -> chỉ đổi khi cần.
    /// </summary>
    public class MapSystem : Singleton<MapSystem>
    {
        public const int Cells = 70;
        public const float CellSize = 4f;
        public const float WorldSize = Cells * CellSize;     // 280
        public const float WorldMin = -WorldSize * 0.5f;     // -140

        [Tooltip("Bán kính (mét) được hé sáng quanh người chơi.")]
        public float revealRadius = 22f;

        readonly bool[] explored = new bool[Cells * Cells];
        readonly Color32[] pixels = new Color32[Cells * Cells];
        static readonly Color32 FogColor = new Color32(6, 6, 12, 235);
        static readonly Color32 ClearColor = new Color32(0, 0, 0, 0);
        Texture2D fog;
        bool dirty;
        float timer;

        public bool HasWaypoint { get; private set; }
        public Vector3 Waypoint { get; private set; }
        public Texture2D Fog { get { return fog; } }

        protected override void Awake()
        {
            base.Awake();
            fog = new Texture2D(Cells, Cells, TextureFormat.RGBA32, false);
            fog.filterMode = FilterMode.Bilinear;
            fog.wrapMode = TextureWrapMode.Clamp;
            fog.hideFlags = HideFlags.HideAndDontSave;
            ResetFog();
        }

        protected override void OnDestroy()
        {
            if (fog != null) Destroy(fog);
            base.OnDestroy();
        }

        void Update()
        {
            var p = PlayerController.Instance;
            if (p == null) return;
            timer -= Time.unscaledDeltaTime;
            if (timer > 0f) return;
            timer = 0.2f;
            Reveal(p.transform.position, revealRadius);
            if (dirty) Upload();
        }

        // ---------- Khám phá ----------
        static int ToCell(float world) { return Mathf.FloorToInt((world - WorldMin) / CellSize); }

        public void Reveal(Vector3 pos, float radius)
        {
            int cx = ToCell(pos.x), cz = ToCell(pos.z);
            int r = Mathf.CeilToInt(radius / CellSize);
            for (int dz = -r; dz <= r; dz++)
            {
                for (int dx = -r; dx <= r; dx++)
                {
                    if (dx * dx + dz * dz > r * r) continue;
                    int x = cx + dx, z = cz + dz;
                    if (x < 0 || z < 0 || x >= Cells || z >= Cells) continue;
                    int i = z * Cells + x;
                    if (explored[i]) continue;
                    explored[i] = true;
                    pixels[i] = ClearColor;
                    dirty = true;
                }
            }
        }

        public bool IsExplored(Vector3 pos)
        {
            int x = ToCell(pos.x), z = ToCell(pos.z);
            if (x < 0 || z < 0 || x >= Cells || z >= Cells) return false;
            return explored[z * Cells + x];
        }

        void ResetFog()
        {
            for (int i = 0; i < explored.Length; i++) { explored[i] = false; pixels[i] = FogColor; }
            Upload();
        }

        void Upload()
        {
            if (fog == null) return;
            fog.SetPixels32(pixels);
            fog.Apply(false);
            dirty = false;
        }

        // ---------- Điểm đánh dấu ----------
        public void SetWaypoint(Vector3 world)
        {
            world.x = Mathf.Clamp(world.x, WorldMin, WorldMin + WorldSize);
            world.z = Mathf.Clamp(world.z, WorldMin, WorldMin + WorldSize);
            world.y = 0f;
            Waypoint = world; HasWaypoint = true;
        }

        public void ClearWaypoint() { HasWaypoint = false; }

        /// <summary>Khoảng cách phẳng (mét) từ vị trí tới điểm đánh dấu.</summary>
        public float DistanceToWaypoint(Vector3 from)
        {
            return Vector2.Distance(new Vector2(from.x, from.z), new Vector2(Waypoint.x, Waypoint.z));
        }

        // ---------- Lưu / tải ----------
        public void WriteTo(SaveData d)
        {
            var bytes = new byte[(explored.Length + 7) / 8];
            for (int i = 0; i < explored.Length; i++)
                if (explored[i]) bytes[i >> 3] |= (byte)(1 << (i & 7));
            d.mapExplored = Convert.ToBase64String(bytes);
            d.hasWaypoint = HasWaypoint;
            d.waypoint = Waypoint;
        }

        public void ReadFrom(SaveData d)
        {
            for (int i = 0; i < explored.Length; i++) { explored[i] = false; pixels[i] = FogColor; }
            if (!string.IsNullOrEmpty(d.mapExplored))
            {
                try
                {
                    var bytes = Convert.FromBase64String(d.mapExplored);
                    for (int i = 0; i < explored.Length && (i >> 3) < bytes.Length; i++)
                    {
                        if ((bytes[i >> 3] & (1 << (i & 7))) == 0) continue;
                        explored[i] = true; pixels[i] = ClearColor;
                    }
                }
                catch (FormatException) { /* save hỏng phần bản đồ: coi như chưa khám phá */ }
            }
            HasWaypoint = d.hasWaypoint; Waypoint = d.waypoint;
            Upload();
        }

        // ---------- Texture dùng chung ----------
        static Texture2D disc, ring, arrow;
        public static Texture2D Disc { get { if (disc == null) disc = MakeDisc(64, 0f); return disc; } }
        public static Texture2D Ring { get { if (ring == null) ring = MakeDisc(64, 0.9f); return ring; } }

        public static Texture2D Arrow
        {
            get
            {
                if (arrow == null)
                {
                    const int size = 32;
                    arrow = NewTex(size);
                    float c = (size - 1) * 0.5f;
                    for (int y = 0; y < size; y++)
                    {
                        for (int x = 0; x < size; x++)
                        {
                            // tam giác hướng lên: đỉnh ở y=30, đáy ở y=3
                            float t = (30f - y) / 27f;
                            float half = 12f * t;
                            float a = (y < 3 || y > 30) ? 0f : Mathf.Clamp01(half - Mathf.Abs(x - c) + 0.5f);
                            arrow.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                        }
                    }
                    arrow.Apply(false);
                }
                return arrow;
            }
        }

        static Texture2D NewTex(int size)
        {
            var t = new Texture2D(size, size, TextureFormat.RGBA32, false);
            t.filterMode = FilterMode.Bilinear;
            t.wrapMode = TextureWrapMode.Clamp;
            t.hideFlags = HideFlags.HideAndDontSave;
            return t;
        }

        /// <summary>Hình tròn trắng viền mềm. inner &gt; 0 thì khoét lỗ giữa (inner = tỉ lệ bán kính trong) để thành vòng.</summary>
        static Texture2D MakeDisc(int size, float inner)
        {
            var t = NewTex(size);
            float c = (size - 1) * 0.5f, R = size * 0.5f - 1f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float d = Mathf.Sqrt((x - c) * (x - c) + (y - c) * (y - c));
                    float a = Mathf.Clamp01(R - d + 0.5f);
                    if (inner > 0f) a *= Mathf.Clamp01(d - inner * R + 0.5f);
                    t.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                }
            }
            t.Apply(false);
            return t;
        }
    }
}
