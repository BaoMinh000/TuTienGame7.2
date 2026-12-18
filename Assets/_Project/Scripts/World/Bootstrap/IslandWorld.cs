using Mono.Cecil.Cil;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TuTien
{
    /// <summary>Scene chính (Map.unity). Mọi thứ tạo lười (singleton...) trong lúc đang ở Bí Cảnh đều được đưa về đây.</summary>
    public static class SceneRoute
    {
        public static Scene World;
        public static bool HasWorld { get { return World.IsValid() && World.isLoaded; } }
    }

    /// <summary>
    /// Thông tin về hòn đảo 4180 x 2352 m: Terrain, mực nước, đất hay biển, chọn điểm đặt trên đất liền.
    /// Không có Terrain (Prototype_Scene) thì coi như toàn bộ là đất, không giới hạn.
    /// </summary>
    public static class IslandWorld
    {
        public const float Width = 4180f, Length = 2352f;
        public const float MinX = -Width * 0.5f, MinZ = -Length * 0.5f;
        public const float MaxX = Width * 0.5f, MaxZ = Length * 0.5f;
        public const float SeaLevel = 0f;
        /// <summary>Phải cao hơn mực nước chừng này mới tính là đất đi được.</summary>
        public const float ShoreMargin = 0.35f;

        /// <summary>Ảnh nền bản đồ (colormap.png), do WorldBootstrap gán.</summary>
        public static Texture2D Colormap;

#if UNITY_TERRAIN
        static Terrain terrain;

        public static bool HasTerrain { get { return terrain != null; } }
        public static Terrain TerrainRef { get { return terrain; } }
#else
        public static bool HasTerrain { get { return false; } }
#endif

        public static void Init()
        {
#if UNITY_TERRAIN
            terrain = null;
            var go = GameObject.Find("IslandTerrain");
            if (go != null) terrain = go.GetComponent<Terrain>();
            if (terrain == null) terrain = Terrain.activeTerrain;
#endif

            // Mặt biển là một Plane có MeshCollider: tắt đi để raycast chạm đáy biển thật, không "đi trên nước".
            var sea = GameObject.Find("Sea");
            if (sea != null)
                foreach (var c in sea.GetComponentsInChildren<Collider>(true)) c.enabled = false;
        }

        static bool Suspended { get { return BiCanhSystem.HasInstance && (BiCanhSystem.Instance.Active || BiCanhSystem.Instance.Busy); } }

        public static bool Contains(float x, float z)
        {
#if UNITY_TERRAIN
            if (terrain == null) return true;
#else
            if (!HasTerrain) return true;
#endif
            return x >= MinX && x <= MaxX && z >= MinZ && z <= MaxZ;
        }

        /// <summary>Độ cao Terrain (thế giới) tại x,z. Không có Terrain: trả float.MinValue.</summary>
        public static float TerrainTop(float x, float z)
        {
#if UNITY_TERRAIN
            if (terrain == null || !terrain.gameObject.activeInHierarchy) return float.MinValue;
            return terrain.SampleHeight(new Vector3(x, 0f, z)) + terrain.transform.position.y;
#else
            return float.MinValue;
#endif
        }

        public static float HeightAt(float x, float z)
        {
            float h = TerrainTop(x, z);
            return h > float.MinValue ? h : 0f;
        }

        /// <summary>Độ dốc (độ) tại x,z.</summary>
        public static float Slope(float x, float z)
        {
#if UNITY_TERRAIN
            if (terrain == null) return 0f;
            var td = terrain.terrainData;
            var p = terrain.transform.position;
            return td.GetSteepness((x - p.x) / td.size.x, (z - p.z) / td.size.z);
#else
            return 0f;
#endif
        }

        /// <summary>Có phải đất liền đi được không (trên mực nước, trong khung đảo).</summary>
        public static bool IsLand(Vector3 p)
        {
            if (!HasTerrain || Suspended) return true;
            if (!Contains(p.x, p.z)) return false;
            return HeightAt(p.x, p.z) > SeaLevel + ShoreMargin;
        }

        /// <summary>Điểm đất liền gần nhất (quét vòng tròn mở rộng dần). Trả về cả độ cao mặt đất.</summary>
        public static Vector3 NearestLand(Vector3 p, float maxRadius = 600f)
        {
            if (!HasTerrain) return p;
            if (IsLand(p)) { p.y = HeightAt(p.x, p.z); return p; }
            for (float r = 5f; r <= maxRadius; r += 5f)
            {
                int steps = Mathf.Max(8, Mathf.CeilToInt(2f * Mathf.PI * r / 8f));
                for (int i = 0; i < steps; i++)
                {
                    float a = i * Mathf.PI * 2f / steps;
                    var q = new Vector3(p.x + Mathf.Cos(a) * r, 0f, p.z + Mathf.Sin(a) * r);
                    if (IsLand(q)) { q.y = HeightAt(q.x, q.z); return q; }
                }
            }
            return p;
        }

        /// <summary>Điểm ngẫu nhiên trên đất liền trong hình vành khăn rMin..rMax quanh center, tránh dốc đứng.</summary>
        public static Vector3 RandomLandPoint(Vector3 center, float rMin, float rMax, float maxSlope = 40f)
        {
            for (int i = 0; i < 40; i++)
            {
                float a = Random.value * Mathf.PI * 2f;
                float r = Mathf.Sqrt(Mathf.Lerp(rMin * rMin, rMax * rMax, Random.value));
                var p = new Vector3(center.x + Mathf.Cos(a) * r, 0f, center.z + Mathf.Sin(a) * r);
                if (!IsLand(p)) continue;
                if (maxSlope < 89f && Slope(p.x, p.z) > maxSlope) continue;
                p.y = HeightAt(p.x, p.z);
                return p;
            }
            return NearestLand(new Vector3(center.x, 0f, center.z));
        }

        public static Vector3 RandomLandPoint(Vector3 center, float radius) { return RandomLandPoint(center, 0f, radius); }

        /// <summary>Điểm xuất phát của người chơi: cạnh tâm Trung Châu.</summary>
        public static Vector3 StartPoint()
        {
            var db = GameDatabase.Instance;
            var r = db != null ? db.GetRegion("trung_chau") : null;
            Vector3 c = r != null ? r.center : Vector3.zero;
            return NearestLand(new Vector3(c.x + 6f, 0f, c.z + 6f));
        }
    }
}