using System;
using System.Collections.Generic;
using UnityEngine;

namespace TuTien
{
    /// <summary>
    /// Điểm khởi động duy nhất của scene: dựng singleton, thế giới, NPC, quái, người chơi, camera và HUD.
    /// Scene chỉ cần 1 object gắn script này (Tu Tien > Build Prototype Scene sẽ làm giúp).
    /// </summary>
    [DefaultExecutionOrder(-100)]
    public partial class WorldBootstrap : MonoBehaviour
    {
        public static WorldBootstrap Instance;

        //[Header("Prefab")]
        [Tooltip("Quy tắc chọn prefab Player theo characterId / giới tính (tùy chọn)")]
        [SerializeField] private PlayerPrefabRule[] playerRules;

        [Tooltip("Danh sách nhiều prefab Player")]
        [SerializeField] private GameObject[] playerPrefabs;

        [Tooltip("Quy tắc chọn prefab NPC theo môn phái / Hunter / Trưởng lão")]
        [SerializeField] private NpcPrefabRule[] npcRules;

        [Tooltip("Danh sách prefab NPC dự phòng chung")]
        [SerializeField] private GameObject[] defaultNpcPrefabs;

        [Tooltip("Quy tắc chọn prefab Monster theo vùng hoặc ngũ hành")]
        [SerializeField] private MonsterPrefabRule[] monsterRules;

        [Tooltip("Danh sách prefab Monster dự phòng chung")]
        [SerializeField] private GameObject[] defaultMonsterPrefabs;

        [Tooltip("Danh sách prefab Linh Thú (nếu để trống sẽ dùng primitive)")]
        [SerializeField] private GameObject[] linhThuPrefabs;

        [Tooltip("Quy tắc chọn prefab Resource Node theo itemId (ưu tiên cao nhất). Có thể bỏ trống nếu đã gán 'Node Prefab' trong ItemData.")]
        [SerializeField] private ResourceNodePrefabRule[] resourceNodeRules;

        [Tooltip("Danh sách prefab chung, chọn ngẫu nhiên. CHỈ dành cho vật phẩm không có rule và không có 'Node Prefab' riêng. Đừng đặt prefab của một vật phẩm cụ thể (vd đá) vào đây.")]
        [SerializeField] private GameObject[] resourceNodePrefabs;

        [Tooltip("Prefab Resource Node dự phòng (nếu danh sách/dữ liệu trống sẽ dùng primitive)")]
        [SerializeField] private GameObject resourceNodePrefab;

        [Header("Bản đồ đảo")]
        [Tooltip("Ảnh nền bản đồ/minimap (IslandMap/colormap.png). Menu Tu Tien > Island > Cài đặt Map.unity tự gán.")]
        [SerializeField] private Texture2D mapColormap;
        [Tooltip("Tầm nhìn xa của camera (mét). Đảo rộng 4,2 km nên cần lớn.")]
        [SerializeField] private float cameraFarClip = 2500f;
        [Tooltip("BẬT: lúc Play luôn dựng map từ 2 prefab bên dưới (bản IslandTerrain / IslandObjects đang đặt sẵn trong scene bị thay bằng bản prefab, không ghi vào scene). TẮT: dùng map đang có trong scene; chỉ khi scene thiếu mới dựng từ prefab.")]
        [SerializeField] private bool mapFromPrefab = false;
        [Tooltip("Prefab Terrain của đảo (IslandMap/Prefab/Terrain.prefab).")]
        [SerializeField] private GameObject mapTerrainPrefab;
        [Tooltip("Prefab vật thể trên đảo: biển, cây, đá, thành... (IslandMap/Prefab/IslandObjects.prefab, tạo bằng menu Tu Tien > Island > 3).")]
        [SerializeField] private GameObject mapObjectsPrefab;
        [Tooltip("Vị trí đặt Terrain khi dựng từ prefab. (0,0,0) = tự căn giữa đảo (-Rộng/2, y của prefab, -Dài/2). Menu Tu Tien > Island > 3 tự ghi vị trí đang dùng trong scene.")]
        [SerializeField] private Vector3 mapTerrainPosition = Vector3.zero;

        [Header("Thông số")]
        public int npcPerFaction = 6;
        public int tanTuCount = 6;
        public bool autoLoadSave = true;
        public int seed = 0;
        [Tooltip("Hiện màn hình tạo nhân vật khi chơi mới. Tắt = dùng nhân vật mặc định (model đầu tiên của catalog), vẫn đổi được ở Túi đồ.")]
        public bool showCharacterCreation = true;

        System.Random rng;

        void Awake()
        {
            Instance = this;
            SceneRoute.World = gameObject.scene;
            IslandWorld.Colormap = mapColormap;
            EnsureMap();   // phải có map TRƯỚC IslandWorld.Init (Init đi tìm IslandTerrain / Sea)
            IslandWorld.Init();
            Application.targetFrameRate = 30;
            QualitySettings.vSyncCount = 0;
            EventBus.ClearAll();
            NPCController.All.Clear();
            EnemyAI.All.Clear();
            ResourceNode.All.Clear();
            GameDatabase.ResetCache();
            rng = seed != 0 ? new System.Random(seed) : new System.Random();

            var combinedPlayerPrefabs = BuildPlayerPrefabList();
            CharacterCatalog.LoadOrBuild(combinedPlayerPrefabs, defaultNpcPrefabs);
            PlayerController.InputLocked = false;
            Time.timeScale = 1f;
            CharacterFactory.ConfigurePrefabs(
                npcRules,
                defaultNpcPrefabs,
                monsterRules,
                defaultMonsterPrefabs,
                linhThuPrefabs,
                resourceNodePrefab,
                combinedPlayerPrefabs,
                playerRules,
                resourceNodeRules,
                resourceNodePrefabs
            );

            var gm = GameManager.Instance;
            var tm = TimeManager.Instance;
            FactionManager.Instance.Init();
            TerritoryManager.Instance.Init();
            RegionManager.Instance.Init();
            var qm = QuestManager.Instance;
            var tmm = TamMaSystem.Instance;
            var cm = CausalityManager.Instance;
            var sm = SectManager.Instance;
            var tk = ThienKiepSystem.Instance;

            BiCanhSystem.Instance.CreatePortal();
            EnsureGround();
            EnsureLight();
            BuildRegions();
            TerritoryManager.Instance.RefreshVisuals();
            SpawnNpcs();
            var player = SpawnPlayer();
            SetupCamera(player);
            new GameObject("HUD").AddComponent<HUD>();

            if (autoLoadSave && SaveSystem.HasSave) SaveSystem.Load();
            // HUD chỉ mở màn tạo nhân vật khi chưa tạo; đánh dấu đã tạo để bỏ qua (sau khi nạp save vì Load thay GameState)
            if (!showCharacterCreation) gm.state.characterCreated = true;
            EventBus.Log("Chào mừng đến Thiên Hải. Linh căn của ngươi: " + player.GetComponent<CharacterLinhCan>().data.tenLinhCan);
        }

        GameObject[] BuildPlayerPrefabList()
        {
            var list = new List<GameObject>();
            if (playerPrefabs != null)
                foreach (var p in playerPrefabs)
                    if (p != null && !list.Contains(p)) list.Add(p);

            if (playerRules != null)
                foreach (var r in playerRules)
                    if (r.prefab != null && !list.Contains(r.prefab)) list.Add(r.prefab);

            return list.ToArray();
        }

    }
}