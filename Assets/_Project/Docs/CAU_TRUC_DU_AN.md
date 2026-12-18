# Cấu trúc dự án `Assets/_Project`

```
_Project/
├─ Docs/              Tài liệu (hướng dẫn Zone, file này)
├─ Editor/            Công cụ Editor (asmdef: TuTien.Editor)
│  ├─ Island/         Dựng map đảo: IslandMapImporter (+ các phần .Build/.Water/.Placement/.Assets), Settings, Terrain tool
│  ├─ Scatter/        Rải model lên Terrain
│  ├─ Setup/          Menu "Tu Tien": dữ liệu, nhân vật, trang bị, animation vũ khí
│  └─ Zones/          Công cụ tạo Zone
├─ IslandMap/         Dữ liệu map đảo (heightmap, splat, map.json, Layers, Materials, Prefab, Source/ ảnh gốc)
├─ Models/LinhThu/    FBX linh thú
├─ Prefabs/           Player, NPC, Trang Bi, Resource/{Trees,Plants,Rocks,LinhThach}
├─ Resources/         Chỉ chứa thứ được Resources.Load (GameDatabase, CharacterCatalog, WeaponAnims, Animators, Materials, Shaders)
├─ Scenes/            Prototype_Scene, Map
├─ ScriptableObjects/ Dữ liệu game: Combat, CongPhap, Cultivation, Factions, Items/{Bi Tich,Dan Duoc,Linh Thach,Ngoc,Nguyen Lieu,Trang Bi}, LinhThu, Monsters, Regions
├─ Scripts/           (asmdef: TuTien.Runtime)
│  ├─ AI/{Monster,NPC}
│  ├─ Character/{Core,Factory,Visuals}
│  ├─ Combat/         Damage, Skill, CharacterCombat, HealthSystem, Projectile
│  ├─ Core/{Fx,Save}  Enums, EventBus, GameManager, Singleton, TimeManager...
│  ├─ Cultivation/{Systems,Character}
│  ├─ Data/{Definitions,Defaults,Rules}
│  ├─ Items/
│  ├─ Player/
│  ├─ UI/HUD/         HUD chia theo bảng: Overlay, Inventory, Social, Debug, Panels, Map, MapLayers, Stats, Character
│  └─ World/{Bootstrap,BiCanh,Creatures,Factions,Map,Regions,Resources,Social,Zones}
└─ Tests/EditMode/
```

## Quy ước
- File lớn được tách bằng `partial class`: `Ten.cs` giữ phần lõi (field, Awake/Update), các file `Ten.PhanViec.cs` giữ nhóm hàm theo chức năng.
  MonoBehaviour vẫn gắn vào scene qua file chính `Ten.cs`.
- Luôn di chuyển file / thư mục **trong cửa sổ Project của Unity** (hoặc kèm file `.meta`) để không mất tham chiếu.
- Không đổi tên / di chuyển `Resources/` và các tên file trong đó: code gọi `Resources.Load("GameDatabase")`, `"CharacterCatalog"`, `"WeaponAnims"`, `"Animators/..."`, `"Materials/TuTien_Base"`, `"Shaders/TuTienGlow"`.
- Các đường dẫn Editor đang dùng cứng (không đổi): `IslandMap/`, `Resources/`, `Scenes/`, `ScriptableObjects/`, `Prefabs/Player`, `Prefabs/NPC`, `Prefabs/Trang Bi`.
