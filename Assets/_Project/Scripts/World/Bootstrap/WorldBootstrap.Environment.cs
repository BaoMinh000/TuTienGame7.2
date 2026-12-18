using System;
using System.Collections.Generic;
using UnityEngine;

namespace TuTien
{
    public partial class WorldBootstrap
    {
        void EnsureGround()
        {
            // Có sẵn đất (object Ground, Terrain...) thì không tạo thêm, chỉ bảo đảm Ground phủ hết các vùng
            float h;
            var existing = GameObject.Find("Ground");
            if (IslandWorld.HasTerrain)
            {
                // Đã có Terrain của đảo: cube Ground chỉ là đất tạm của scene thử, nếu còn bật thì nó che mặt biển / lấn đáy hồ -> tắt
                if (existing != null) existing.SetActive(false);
                return;
            }
            if (existing != null) { FitGroundToWorld(existing); return; }
            if (Ground.TryHeight(Vector3.zero, out h)) return;
            var g = Fx.Prim(PrimitiveType.Cube, new Color(0.35f, 0.5f, 0.3f), new Vector3(0, -0.5f, 0), new Vector3(400, 1, 400), null, true);
            g.name = "Ground";
            FitGroundToWorld(g);
        }

        /// <summary>
        /// Prototype_Scene không có Terrain: object Ground (cube 400x400) nhỏ hơn nhiều so với các vùng (tâm tới ~1450 m, bán kính 250 m),
        /// quái/linh thú/tài nguyên ngoài khung sẽ rơi xuống hư không. Phóng to Ground (chỉ phóng, không thu nhỏ) để phủ mọi vùng.
        /// </summary>
        void FitGroundToWorld(GameObject ground)
        {
            if (ground == null || IslandWorld.HasTerrain) return;
            var t = ground.transform;
            if (t.parent != null || Quaternion.Angle(t.rotation, Quaternion.identity) > 1f) return;
            if (ground.GetComponent<Collider>() == null) return;
            var db = GameDatabase.Instance;
            if (db == null || db.regions == null) return;

            float minX = t.position.x - t.localScale.x * 0.5f, maxX = t.position.x + t.localScale.x * 0.5f;
            float minZ = t.position.z - t.localScale.z * 0.5f, maxZ = t.position.z + t.localScale.z * 0.5f;
            const float margin = 80f;
            bool any = false;
            foreach (var r in db.regions)
            {
                if (r == null) continue;
                any = true;
                minX = Mathf.Min(minX, r.center.x - r.radius - margin);
                maxX = Mathf.Max(maxX, r.center.x + r.radius + margin);
                minZ = Mathf.Min(minZ, r.center.z - r.radius - margin);
                maxZ = Mathf.Max(maxZ, r.center.z + r.radius + margin);
            }
            if (!any) return;

            var p = t.position; p.x = (minX + maxX) * 0.5f; p.z = (minZ + maxZ) * 0.5f;
            var s = t.localScale; s.x = maxX - minX; s.z = maxZ - minZ;
            t.position = p;
            t.localScale = s;
        }

        void EnsureLight()
        {
            if (FindAnyObjectByType<Light>() != null) return;
            var go = new GameObject("Sun");
            var l = go.AddComponent<Light>();
            l.type = LightType.Directional;
            l.intensity = 1.1f;
            go.transform.rotation = Quaternion.Euler(50, -30, 0);
        }

        // ------------------------------------------------------------------ bản đồ đảo
        /// <summary>
        /// Bảo đảm scene có map: dùng bản trong scene, hoặc dựng từ prefab (xem mapFromPrefab).
        /// Chạy trước IslandWorld.Init() và trước mọi thứ cần mặt đất.
        /// </summary>
        void EnsureMap()
        {
            var terrainGo = GameObject.Find("IslandTerrain");
            var objectsGo = GameObject.Find("IslandObjects");
            bool changed = false;

            if (mapFromPrefab)
            {
                if (mapTerrainPrefab != null && terrainGo != null) { Retire(terrainGo); terrainGo = null; }
                if (mapObjectsPrefab != null && objectsGo != null) { Retire(objectsGo); objectsGo = null; }
            }
            if (terrainGo == null && mapTerrainPrefab != null)
            {
                var go = Instantiate(mapTerrainPrefab);
                go.name = "IslandTerrain";
                PlaceTerrain(go);
                changed = true;
            }
            if (objectsGo == null && mapObjectsPrefab != null)
            {
                var go = Instantiate(mapObjectsPrefab);
                go.name = "IslandObjects";
                changed = true;
            }
            if (changed) Physics.SyncTransforms();   // collider mới dựng phải sẵn sàng cho raycast ngay trong frame này
        }

        /// <summary>Bản cũ trong scene: đổi tên + tắt ngay (Destroy chỉ chạy cuối frame, GameObject.Find vẫn còn thấy).</summary>
        static void Retire(GameObject go)
        {
            go.name += "_Replaced";
            go.SetActive(false);
            Destroy(go);
        }

        void PlaceTerrain(GameObject go)
        {
            Vector3 p = mapTerrainPosition;
#if UNITY_TERRAIN
            if (p == Vector3.zero)
            {
                var t = go.GetComponent<Terrain>();
                if (t != null && t.terrainData != null)
                {
                    var sz = t.terrainData.size;
                    p = new Vector3(-sz.x * 0.5f, go.transform.position.y, -sz.z * 0.5f);   // gốc Blender (0,0) trùng gốc Unity
                }
            }
#endif
            if (p != Vector3.zero) go.transform.position = p;
        }

        void SetupCamera(GameObject player)
        {
            Camera cam = Camera.main;
            if (cam == null)
            {
                var c = new GameObject("Main Camera");
                c.tag = "MainCamera";
                cam = c.AddComponent<Camera>(); c.AddComponent<AudioListener>();
            }
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.55f, 0.75f, 0.9f);
            cam.farClipPlane = cameraFarClip;
            var tp = cam.GetComponent<ThirdPersonCamera>();
            if (tp == null) tp = cam.gameObject.AddComponent<ThirdPersonCamera>();
            tp.target = player.transform;
        }
    }
}
