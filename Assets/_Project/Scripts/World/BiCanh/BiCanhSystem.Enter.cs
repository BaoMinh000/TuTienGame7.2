using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TuTien
{
    public partial class BiCanhSystem
    {
        // ------------------------------------------------------------------ vào
        public void Enter(int seed = 0)
        {
            var player = PlayerController.Instance;
            if (Active || Busy || player == null || !player.Combat.IsAlive) return;
            StartCoroutine(EnterRoutine(seed));
        }

        IEnumerator EnterRoutine(int seed)
        {
            Busy = true;
            bool prevLock = PlayerController.InputLocked;
            PlayerController.InputLocked = true;
            loadingText = "Đang tiến vào Bí Cảnh...";
            yield return Fade(1f, 0.35f);

            // 1. nạp scene Additive (hoặc scene trống nếu chưa tạo BiCanh_Scene)
            bool loaded = false;
            if (Application.CanStreamedLevelBeLoaded(sceneName))
            {
                var op = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
                while (!op.isDone) yield return null;
                biScene = SceneManager.GetSceneByName(sceneName);
                loaded = biScene.IsValid() && biScene.isLoaded;
            }
            if (!loaded)
            {
                Debug.LogWarning("[BiCanh] Chưa có scene '" + sceneName + "' trong Build Settings: dùng scene trống. Chạy menu Tu Tien > Island > Tạo BiCanh_Scene.");
                biScene = SceneManager.CreateScene(sceneName);
            }

            // 2. ẩn thế giới ngoài, đổi scene active (ánh sáng / sương mù của Bí Cảnh có hiệu lực)
            SceneRoute.World = gameObject.scene;
            HideWorld(SceneRoute.World);
            SceneManager.SetActiveScene(biScene);

            config = null;
            foreach (var r in biScene.GetRootGameObjects())
            {
                config = r.GetComponentInChildren<BiCanhSceneConfig>(true);
                if (config != null) break;
            }
            if (!loaded) BuildFallbackEnvironment();

            var player = PlayerController.Instance;
            Seed = seed != 0 ? seed : Random.Range(1, int.MaxValue);
            var rng = new System.Random(Seed);
            Vector3 origin = config != null ? config.SpawnPosition : Vector3.zero;
            useRooms = config == null || config.generateRooms;
            totalLimit = config != null && config.timeLimit > 0f ? config.timeLimit : timeLimit;

            Vector3 spawn = origin;
            walkable.Clear();
            RoomCount = 0;
            if (useRooms) spawn = Generate(rng, player.Progression.tierIndex, origin);
            Physics.SyncTransforms();

            player.transform.position = spawn;
            if (player.Pet != null) player.Pet.transform.position = spawn + Vector3.right * 2f;
            yield return null;

            Active = true; BossDead = false; TimeLeft = totalLimit;
            string nm = config != null ? config.displayName : "Bí Cảnh";
            EventBus.Log(string.Format("<color=#c8a0ff>Tiến vào {0} (seed {1}{2}). Hạ Boss trong {3} phút!</color>", nm, Seed, useRooms ? ", " + RoomCount + " phòng" : "", Mathf.RoundToInt(totalLimit / 60f)));

            yield return Fade(0f, 0.4f);
            PlayerController.InputLocked = prevLock;
            Busy = false;
        }

        void HideWorld(Scene world)
        {
            hidden.Clear();
            foreach (var r in world.GetRootGameObjects())
            {
                if (!r.activeSelf || IsExempt(r)) continue;
                r.SetActive(false);
                hidden.Add(r);
            }
        }

        static bool IsSingletonType(System.Type t)
        {
            for (; t != null; t = t.BaseType)
                if (t.IsGenericType && t.GetGenericTypeDefinition() == typeof(Singleton<>)) return true;
            return false;
        }

        static bool IsExempt(GameObject r)
        {
            var player = PlayerController.Instance;
            if (player != null && r.GetComponentInChildren<PlayerController>(true) != null) return true;
            if (player != null && player.Pet != null && r.GetComponentInChildren<LinhThuController>(true) == player.Pet) return true;
            var cam = Camera.main;
            if (cam != null && r.GetComponentInChildren<Camera>(true) == cam) return true;
            if (r.GetComponentInChildren<HUD>(true) != null) return true;
            if (r.GetComponentInChildren<WorldBootstrap>(true) != null) return true;
            foreach (var mb in r.GetComponentsInChildren<MonoBehaviour>(true))
                if (mb != null && IsSingletonType(mb.GetType())) return true;
            return false;
        }

        void BuildFallbackEnvironment()
        {
            var l = new GameObject("BiCanhLight").AddComponent<Light>();
            l.type = LightType.Directional; l.intensity = 0.9f; l.color = new Color(0.8f, 0.7f, 1f);
            l.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            RenderSettings.fog = true;
            RenderSettings.fogColor = new Color(0.12f, 0.08f, 0.2f);
            RenderSettings.fogDensity = 0.012f;
            RenderSettings.ambientLight = new Color(0.35f, 0.3f, 0.45f);
        }
    }
}
