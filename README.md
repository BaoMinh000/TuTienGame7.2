# Thiên Hải Tu Tiên – Hướng dẫn sử dụng & tùy biến (v1.3)

Game tu tiên 3D low-poly cho mobile/PC viết bằng Unity. Tài liệu này gồm: cài đặt, **giải thích từng mục trong menu `Tu Tien`**, **dựng map đảo và Zone**, cách **thêm/chọn model nhân vật (Nam / Nữ / Khác)**, **trang bị & animation vũ khí**, cách **tùy biến mọi thứ**, **cách chơi**, xử lý sự cố và danh sách thay đổi.

> Dự án dùng đồ họa tạm (capsule/cube/hình cầu) ở những chỗ chưa có model, sẵn sàng thay art.
> Tài liệu chi tiết hơn nằm trong `Assets/_Project/Docs/` (`CAU_TRUC_DU_AN.md`, `HUONG_DAN_ZONE.md`).

## Yêu cầu
- Unity **6 (6000.6.12f1)**; tương thích 2022.3 LTS trở lên. Pipeline Built-in hoặc URP đều chạy. Input Handling: **Input Manager (cũ)**.
- Package **Terrain** của Unity phải bật (map đảo dùng Terrain; asmdef Runtime đã có `versionDefines` cho `UNITY_TERRAIN`).
- Asset bên thứ ba (không nằm trong thư mục `_Project`, tự cài vào `Assets/`):
  - **Kevin Iglesias – Human Animations** (`Assets/Kevin Iglesias`): animation nhân vật và vũ khí.
  - **JC Stylized Modular Characters** (`Assets/JC_StylizedModularCharacters`): bộ Ranger dùng làm áo/quần/giày/mũ (menu 6). Không có pack này thì trang bị mặc lên người sẽ không có model.
- Kiểm tra điều khoản của các pack trước khi đưa lên repo công khai hoặc phát hành.

---------------------------------------------------------------------

## 1. Chạy nhanh

### Cách A: Map đảo (khuyến nghị, scene `Map`)
1. Unity Hub → **Add** → chọn thư mục project. Lần đầu mở, công cụ tự dựng Animator nam/nữ, danh mục nhân vật và `WeaponAnims.asset` nếu còn thiếu (không ghi đè gì đã có).
2. Menu **Tu Tien → 0. Setup All** (an toàn: chỉ tạo phần còn thiếu).
3. Mở `Assets/_Project/Scenes/Map.unity` → **Tu Tien → Island → 1. Cài đặt Map.unity** (gắn `WorldBootstrap`, colormap, đưa `Map` và `BiCanh_Scene` vào Build Settings).
4. (Tùy chọn) **Tu Tien → Zone → Tạo khung Zone từ dữ liệu vùng** để dựng cây `Regions/...` (xem mục 4).
5. Nhấn **Play** → màn hình **Tạo nhân vật** xuất hiện.

### Cách B: Prototype_Scene (nền phẳng, thử nhanh)
1. **Tu Tien → 0. Setup All**.
2. Mở `Assets/_Project/Scenes/Prototype_Scene` → **Play**.
3. Muốn Prototype_Scene dùng map đảo: **Tu Tien → Island → 5. Cài đặt Prototype_Scene dùng map**.

> Bỏ qua mọi bước setup vẫn chơi được: chỉ cần một scene có 1 GameObject gắn `WorldBootstrap`, dữ liệu mặc định được dựng trong bộ nhớ (`DefaultGameData`).

---------------------------------------------------------------------

## 2. Menu `Tu Tien` – từng mục dùng để làm gì

### 2.1 Mục chính

| Mục menu | Công dụng | Khi nào dùng | Có ghi đè không? |
|---|---|---|---|
| **0. Setup All (an toàn - chỉ tạo phần còn thiếu)** | Lần lượt: material nền → dữ liệu → Animator nam/nữ → danh mục nhân vật → scene Prototype. Chỉ tạo cái nào chưa có; cuối cùng hiện hộp thoại tóm tắt. | Lần đầu mở project, hoặc sau khi thêm model/asset. | **Không.** |
| **1. Tạo Material nền** | Tạo `Resources/Materials/TuTien_Base.mat` đúng shader của pipeline hiện tại (Standard hoặc URP Lit). | Khi vật thể màu hồng, hoặc sau khi đổi Built-in ↔ URP: xóa `TuTien_Base.mat` rồi chạy lại. | Chỉ tạo nếu chưa có. |
| **2. Tạo lại dữ liệu ScriptableObject (GHI ĐÈ)** | Dựng lại dữ liệu mặc định (cảnh giới, linh căn, skill, vật phẩm, linh thú, môn phái, vùng, công pháp) và `Resources/GameDatabase.asset`. | Khi muốn **trả số liệu về mặc định**, hoặc sau khi sửa `DefaultGameData*.cs`. | **Có**: xóa mọi chỉnh sửa. Có hộp thoại xác nhận. Xem cảnh báo bên dưới. |
| **3. Dựng lại Prototype Scene (GHI ĐÈ)** | Tạo scene mới gồm camera, ánh sáng, mặt đất (cube `Ground`) và `WorldBootstrap`. | Khi scene hỏng hoặc muốn làm lại từ đầu. | **Có**: mất mọi thiết lập, **mất cả map đảo và Zone** (làm lại mục 1 ở trên). |
| **4. Dựng lại Animator nhân vật (GHI ĐÈ)** | Dựng lại `Resources/Animators/TuTien_Human_M` và `_F` từ pack Kevin Iglesias. | Khi lỡ sửa hỏng controller hoặc vừa thêm clip ngồi thiền mới. | **Có**: xóa chỉnh sửa tay trong 2 controller. |
| **5. Cập nhật danh mục nhân vật (quét model)** | Tạo/cập nhật `Resources/CharacterCatalog.asset`, quét `Prefabs/Player` và `Prefabs/NPC`, đoán giới tính theo tên (`HumanF`/`female`/`_F` → Nữ, còn lại → Nam). | Lần đầu, và mỗi khi bỏ thêm model vào các thư mục trên. | Không xóa/sửa mục đã có; chỉ **thêm** model chưa có. |
| **6. Gán model trang bị (Ranger + kiếm)** | Gán `model` / `modelNu` / `modelParts` cho các `ItemData` có id `ao_vai`, `quan_vai`, `giay_co`, `mu_vai`, `ao_choang`, `ba_lo`, `doan_kiem`, `bua_sat`, `kiem_sat`, `kiem_linh`. Áo/quần/giày/mũ lấy từ `SM_Ranger_Male/Female`, vũ khí từ `Prefabs/Trang Bi`. | Sau khi chạy mục 2 (mất cấu hình model trang bị), hoặc khi vừa cài lại pack. | Ghi đè các trường model của những vật phẩm kể trên. |
| **7. Dựng lại animation vũ khí (GHI ĐÈ)** | Tạo/cập nhật `Resources/WeaponAnims.asset`: clip đánh và tư thế chờ theo kiểu vũ khí (`MotTay`, `HaiTay`, `TruongThuong`, `Khien`, `Nem`) × giới tính. Tự chạy một lần khi mở Unity nếu asset chưa có. | Khi đổi clip vũ khí hoặc asset bị hỏng. | **Có**: ghi lại danh sách `entries`. |
| **Mở thư mục save** | Mở thư mục chứa `save.json` và các bản backup xoay vòng. | Khi muốn xóa/copy save, hoặc gửi file báo lỗi. | – |
| **Cấu hình Android (Player Settings)** | Đặt tên công ty/sản phẩm, package id, hướng ngang, IL2CPP, ARM64, minSdk 26. | Trước khi build Android. | Ghi đè các thiết lập tương ứng. |

> ⚠ **Cảnh báo mục 2:** mục này chỉ sinh lại các asset trong `DefaultGameData` (cảnh giới, linh căn, skill, vật phẩm, linh thú, môn phái, vùng, công pháp). Nó **không** sinh `Monsters/` và ghi vật phẩm phẳng vào `ScriptableObjects/Items/` (trong khi project đang xếp vật phẩm vào thư mục con `Bi Tich`, `Dan Duoc`, `Linh Thach`, `Ngoc`, `Nguyen Lieu`, `Trang Bi`). Chạy nó trên project đã sắp xếp có thể tạo asset trùng và làm mất model trang bị. **Hãy commit Git trước**, và chạy mục 6 sau đó.

### 2.2 Nhóm `Tu Tien → Island` (map đảo)

| Mục menu | Công dụng | Ghi chú |
|---|---|---|
| **1. Cài đặt Map.unity (gắn gameplay + colormap + Build Settings)** | Tạo `WorldBootstrap` trong `Map.unity` nếu chưa có, sao chép prefab (Player/NPC/Quái/Tài nguyên) từ `WorldBootstrap` của Prototype_Scene, gán colormap cho minimap, thêm `Map` và `BiCanh_Scene` vào Build Settings. | Phải mở `Map.unity` trước. Chỉ **thêm** phần thiếu, không xóa gì. |
| **2. Tạo BiCanh_Scene (Additive)** | Tạo scene Bí Cảnh (`BiCanh_Scene.unity`) với `BiCanhConfig` và `SpawnPoint`. | Chỉ tạo nếu chưa có. Muốn Bí Cảnh loại khác: nhân đôi scene, đổi `Scene Name` trên `BiCanhSystem` (xem mục 7). |
| **3. Chuẩn bị địa hình 5 vùng** | Cửa sổ chỉnh Terrain theo tâm/bán kính của `RegionData`: **san phẳng**, **sơn layer** (`grass`, `rock`, `sand`, `redrock`, `snow`), **đào ao/đầm**. Hỗ trợ Ctrl+Z. | Nhớ lưu scene và Terrain Data (Ctrl+S). |
| **4. Rải model ngẫu nhiên** | Cửa sổ rải cây/đá/vật thể lên Terrain theo nhóm, tab **Đảo chính** và **Quần đảo**. Kết quả là object thật nằm cố định trong scene. | Cần `ScatterSettings.asset` (tạo ngay trong cửa sổ). "Rải lại" chỉ thay các object do công cụ này tạo. |
| **5. Cài đặt Prototype_Scene dùng map** | Lưu `IslandObjects` thành prefab, gán prefab Terrain + Objects + vị trí Terrain + colormap vào `WorldBootstrap`, tắt cube `Ground`, bật `Map From Prefab`. | Chạy lại mỗi khi dựng lại vật thể bằng `IslandMapImporter` để cập nhật prefab. |

### 2.3 Nhóm `Tools → Island Map`
- **Build Terrain**: cửa sổ `IslandMapImporter`. Đọc `IslandMap/heightmap.raw`, `splat.raw`, `map.json` rồi dựng Terrain và vật thể. Hai nút chính: **Dựng lại TẤT CẢ (Terrain + vật thể)** và **Chỉ dựng lại VẬT THỂ (giữ nguyên Terrain đã sculpt)**. Cần asset `IslandMapSettings.asset` (tạo trong cửa sổ).
- **Ép LineRenderer bám sát Terrain**: chọn object có `LineRenderer` (đường, sông…) rồi chạy để các điểm bám mặt đất.

### 2.4 Nhóm `Tu Tien → Zone` và menu chuột phải
- **Tu Tien → Zone → Tạo khung Zone từ dữ liệu vùng (chỉ thêm phần còn thiếu)**: dựng `Regions/Area_<id>/...` từ `RegionData` (cần đã có `GameDatabase`).
- **GameObject → Tu Tien → Zone → …** (chuột phải trong Hierarchy): thêm nhanh **Khu quái**, **Khu linh thú**, **Mỏ**, **Khu item**, **Khu linh khí**, **Slot cho mỏ đang chọn**.
- Chuột phải component `ResourceZone`: **Rải slot ngẫu nhiên theo 'So Luong'** / **Xoá hết slot con**.

Ngoài menu: **Window → General → Test Runner → EditMode** để chạy unit test (ngũ hành, linh căn, cảnh giới, chỉ số, trí nhớ NPC, vật phẩm, công pháp, danh mục nhân vật & giới tính, save, tài nguyên thu thập…). Nên chạy sau mỗi lần sửa số liệu.

---------------------------------------------------------------------

## 3. Nhân vật: tạo mới, nhiều model, giới tính

### Màn hình Tạo nhân vật
Khi **chơi mới** (hoặc save cũ chưa chọn nhân vật), game tạm dừng và mở màn *Tạo nhân vật*:

- **Đạo hiệu**: tên nhân vật (tối đa 16 ký tự).
- **Giới tính**: **Nam / Nữ**, và **Khác** (nút này chỉ hiện khi danh mục có ít nhất một model đặt giới tính *Khác*).
- **Ngoại hình**: danh sách model theo giới tính, bấm để xem ngay trên nhân vật.
- **Linh căn**: hiện tên, độ hiếm, mô tả và hệ số tu luyện. Có thể **Tung lại linh căn tối đa 3 lần**. Mỗi lần tung đổi chỉ số, hồi đầy máu, đổi màu vòng hào quang và bộ kỹ năng theo hệ mới.
- **Xoay**: thanh trượt 0–360° hoặc bật **Tự xoay**.
- **BẮT ĐẦU TU TIÊN** để xác nhận. Tên, giới tính, model và linh căn được lưu vào save.

Tung lại linh căn chỉ khi **tạo nhân vật lần đầu** và nhân vật còn "nguyên sơ". Về sau, ở **Túi đồ (I) → Đổi nhân vật / giới tính** bạn đổi được tên, giới tính, ngoại hình nhưng **không đổi được linh căn**.

### Bỏ qua màn tạo nhân vật
Chọn object `WorldBootstrap`, bỏ tick **Show Character Creation**: game dùng model đầu tiên đúng giới tính Nam của danh mục và bắt đầu ngay.

### Danh mục nhân vật (`Resources/CharacterCatalog.asset`)

| Trường | Ý nghĩa |
|---|---|
| `Id` | Mã duy nhất, ghi vào save. **Đừng đổi sau khi đã phát hành.** |
| `Display Name` | Tên hiện ở màn tạo nhân vật. |
| `Gender` | `Nam`, `Nu` hoặc `Khac`. Model `Khac` dùng được cho **mọi** giới tính; chọn giới tính *Khác* thì hiện **tất cả** model. |
| `Prefab` | Prefab hoặc FBX. Nên là **Humanoid** để dùng chung animation. |
| `Description` | Mô tả ngắn. |
| `Playable` / `Npc` | Người chơi chọn được / dùng làm ngoại hình NPC. |
| `Target Height` | Chiều cao mong muốn (mét); `0` = giữ nguyên. |
| `Yaw Offset` | Xoay thêm nếu model quay sai hướng. |
| `Animator Override` | Để trống = dùng Animator tự dựng theo giới tính. |

### Thêm một model mới
1. Bỏ file model (FBX/prefab, **rig Humanoid**) vào `Assets/_Project/Prefabs/Player` (hoặc `Prefabs/NPC`).
2. Chạy **Tu Tien → 5. Cập nhật danh mục nhân vật**, hoặc mở `CharacterCatalog.asset` → **Entries** → **+** rồi điền tay.
3. Kiểm tra `Gender` (đoán theo tên có thể sai), chỉnh `Target Height`/`Yaw Offset`, điền `Description`.
4. Bấm Play để xem thử.

Chân nhân vật và độ cao được **tự căn theo mặt đất / Terrain**, không cần chỉnh Y. Model có sẵn: `HumanM_Model`, `HumanF_Model` (Player và NPC).

`WorldBootstrap` còn có mảng **Player Rules** (`characterId`, `gender`, `prefab`) để ép prefab theo nhân vật khi danh mục chưa đủ. Nếu danh mục trống, game dựng danh mục tạm từ `Player Prefabs`/`Default Npc Prefabs`, cuối cùng là hình capsule.

---------------------------------------------------------------------

## 4. Map đảo & hệ thống Zone

### 4.1 Map đảo
- Đảo rộng **4180 × 2352 m**, tâm ở gốc tọa độ, mực nước `y = 0`. Dữ liệu nằm trong `Assets/_Project/IslandMap/`: `heightmap.raw`, `splat.raw`, `map.json`, `Layers/` (grass, rock, sand, redrock, snow), `Materials/`, `Prefab/`, `Source/island_concept.png`.
- Đi bộ hết đảo mất gần 5 phút, nên có **Bản đồ** và **dịch chuyển nhanh** (mục 6).
- `WorldBootstrap` → nhóm **Bản đồ đảo**:

| Trường | Ý nghĩa |
|---|---|
| `Map Colormap` | Ảnh màu nền cho minimap/bản đồ lớn. |
| `Camera Far Clip` | Tầm nhìn xa của camera (mặc định 2500). |
| `Map From Prefab` | **Bật**: mỗi lần Play luôn dựng map từ prefab (bản đặt sẵn trong scene bị thay, scene không bị sửa). **Tắt**: dùng map trong scene; scene thiếu `IslandTerrain`/`IslandObjects` mới dựng từ prefab. |
| `Map Terrain Prefab` / `Map Objects Prefab` / `Map Terrain Position` | Prefab Terrain, prefab vật thể và vị trí đặt Terrain. |

Quy trình thay đổi map: sửa `IslandMapSettings` → **Tools → Island Map → Build Terrain** → (nếu dùng Prototype_Scene) chạy lại **Island → 5**.

### 4.2 Zone: kiểm soát quái / tài nguyên / linh khí theo khu vực
Mặc định quái, linh thú và tài nguyên rải ngẫu nhiên khắp vùng theo `RegionData`. Đặt **Zone** trong scene để điều khiển chính xác từng khu. Không đặt Zone thì game vẫn chạy như cũ.

```
Regions
└─ Area_trung_chau              (RegionZone)
   ├─ Monsters  -> MonsterZone_x   (MonsterZone)
   ├─ LinhThu   -> LinhThuZone_x   (LinhThuZone)
   ├─ Mines     -> Mine_x          (ResourceZone) -> Slot_01, Slot_02... (ResourceSlot)
   ├─ Items     -> ItemZone_x      (ResourceZone, không slot = rải ngẫu nhiên)
   └─ LinhKhi   -> LinhKhiZone_x   (LinhKhiZone)
```

| Zone | Công dụng |
|---|---|
| `MonsterZone` | Sinh `soLuong` con loài `monster` trong khu. Loài đã có khu thì **không** rải khắp vùng nữa. Có `respawnDelay` riêng (0 = theo `MonsterData`, rồi theo mặc định 25 s). |
| `LinhThuZone` | Khu linh thú hoang dã, cùng quy tắc ưu tiên. |
| `ResourceZone` | **Mỏ** (có `ResourceSlot` con: mỗi slot một điểm cố định, có thể ghi đè vật phẩm) hoặc **khu item** (không slot: rải ngẫu nhiên). Vật phẩm phải bật `canGather`. |
| `LinhKhiZone` | Khu linh khí nhỏ hơn một vùng, ưu tiên hơn hệ số của vùng (`Replace`/`Multiply`, `priority`, `smoothEdge`). |

Quy tắc chung: khu là hình tròn (hoặc vành khăn nếu `Min Radius` > 0) trên mặt phẳng XZ, có gizmo màu trong Scene view. Giữ **Scale = (1,1,1)**. Quái/node/linh thú sinh ra là **con** của khu tương ứng. Zone tạo từ `RegionData` mặc định phủ cả vùng nên chưa đổi gameplay cho tới khi bạn kéo/thu nhỏ.

⚠ Tên object vùng là `Area_<id>`, **đừng** đặt tên `Region_...` vì `TerritoryManager` tìm tên đó để đổi màu lãnh thổ.

Chi tiết từng bước: `Assets/_Project/Docs/HUONG_DAN_ZONE.md`.

---------------------------------------------------------------------

## 5. Animation, trang bị & vũ khí

### 5.1 Animator nhân vật
- Controller tự dựng: `Resources/Animators/TuTien_Human_M` (nam) và `TuTien_Human_F` (nữ). Giới tính **Khác** dùng controller nam trừ khi model có `Animator Override`.
- Tham số: `Speed` (float), `IsGrounded` (bool), `Dead` (bool), trigger `Jump`, `Attack`, `Cast`, `CastArea`, `Hit`; thêm `Meditate` (bool) nếu có clip ngồi thiền.
- `CharacterAnimationController` gắn cho **mọi nhân vật** (người chơi, NPC, quái) và **tự nghe sự kiện** đánh/niệm chú/trúng đòn/chết/tu luyện. Thiếu tham số nào thì bỏ qua. Model không có Animator dùng hiệu ứng thủ tục (nảy người khi đánh, đổ xuống khi chết).
- **Ngồi thiền**: chưa có clip thì ngồi bằng tư thế dựng bằng code. Muốn clip riêng: đặt vào `Assets/_Project/Animations` (tên chứa `Meditat` hoặc `Sit`) rồi chạy **Tu Tien → 4**.
- Đổi animation đánh/chết: mở `TuTien_Human_M/F` → chọn trạng thái → đổi *Motion*. **Đừng chạy mục 4 sau đó** (nó dựng lại từ đầu); mục 0 thì an toàn.

### 5.2 Animation vũ khí (`Resources/WeaponAnims.asset`)
`WeaponAnimSet` ánh xạ **kiểu vũ khí × giới tính** sang clip đánh (`danh`, `danhTrai` cho tay trái) và tư thế chờ chiến đấu (`thuThe`). Kiểu vũ khí (`KieuVuKhi`): `TuDong`, `MotTay`, `HaiTay`, `TruongThuong`, `Khien`, `Nem`. Đặt `kieuVuKhi` trong `ItemData` của vũ khí; `TuDong` để game tự suy ra. Dựng lại bằng **Tu Tien → 7**.

### 5.3 Model trang bị
Trường trong `ItemData` (mục *Model trang bị*):

| Trường | Ý nghĩa |
|---|---|
| `model` / `modelNu` | Prefab cho nam / nữ (nữ trống thì dùng bản nam). |
| `modelParts` | Tên mesh con cần lấy từ prefab (vd `SM_Ranger_Male_Shirt_01`) để mặc lên nhân vật. Áo/quần/giày/mũ dạng skinned được ghép lên bộ xương Humanoid của nhân vật dù khác tên xương và khác tư thế (`SkinnedOutfit`). |
| `modelPos` / `modelRot` / `modelScale` | Chỉnh vị trí/xoay/tỉ lệ khi gắn. |
| `tintStrength` | Mức nhuộm màu theo `mau` của vật phẩm (0 = giữ màu gốc). |
| `tayTraiPos` / `tayTraiRot` / `coVo` | Cầm vũ khí tay trái và vỏ ở hông. |
| `icon` / `iconPrefab` | Icon trong túi đồ (hoặc render từ prefab). |

Khe trang bị (`EquipSlot`): Đầu, Áo, Quần, Vũ khí, Nhẫn 1/2, Ngọc, Giày, Áo choàng, Ba lô, Tay trái. Trong Inspector của `ItemData` có thể chuột phải để dùng **Test: nhận bộ trang bị mẫu** (nếu có trên component tương ứng).

---------------------------------------------------------------------

## 6. Giao diện, bản đồ & dịch chuyển nhanh

- HUD, túi đồ, môn phái, nhiệm vụ… vẽ bằng IMGUI, **chia theo bảng** trong `Scripts/UI/HUD/`: `HUD.cs` (lõi + phím tắt trong `Update()`), `Overlay`, `Inventory`, `Social`, `Debug`, `Panels`, `Map`, `MapLayers`, `Stats`, `Character`. Icon vật phẩm: `UI/ItemIcons.cs`.
- **Minimap** ở góc trái: chạm/bấm để mở **bản đồ lớn** (phím **N** hoặc nút *Bản đồ*). Bản đồ có **sương mù khám phá** (đi tới đâu sáng tới đó, `revealRadius = 120` m, lưới ô 20 m), hiện người chơi, tu sĩ, yêu thú/kẻ địch, linh thú, đệ tử, môn phái.
- Bấm lên bản đồ lớn để **đánh dấu điểm đến** (hiện khoảng cách còn lại, nút *Xóa dấu*).
- **Dịch chuyển nhanh**: trong danh sách vùng của bản đồ, bấm **Dịch** ở vùng **đã khám phá**. Hồi chiêu **20 giây**. Không dùng được khi đang trong Bí Cảnh, đang độ kiếp hoặc đã chết.
- Save cũ có bản đồ khám phá dạng lưới 70×70 không khớp lưới mới nên bản đồ khám phá bắt đầu lại; phần còn lại của save vẫn đọc bình thường.

---------------------------------------------------------------------

## 7. Tùy biến mọi thứ – bảng tra nhanh

> **Quan trọng:** hầu hết hệ thống (CharacterProgression, TimeManager, BiCanhSystem…) được **tạo lúc chạy**, nên không có trên scene để chỉnh trong Inspector. Hãy sửa **giá trị mặc định trong file code** theo bảng dưới (hoặc dùng ScriptableObject cho dữ liệu). Riêng các trường của `WorldBootstrap` và các Zone chỉnh được trong Inspector.

### 7.1 Dữ liệu game (ScriptableObject – chỉnh bằng Inspector)
Thư mục `Assets/_Project/ScriptableObjects/`:

| Muốn đổi | Asset | Trường chính |
|---|---|---|
| Thời gian lên tầng, độ khó đột phá | `Cultivation/CanhGioi/*.asset` | `expYeuCau`, `tiLeDotPha`, `bonusHP`, `bonusCong`, `linhLucToiDa`, `thienKiepDamage`, `thienKiepSoDot` |
| Sức mạnh/độ hiếm linh căn | `Cultivation/LinhCan/*.asset` | `tocDoTuLuyenMultiplier`, `bonus*`, `tiLeXuatHien` (trọng số, tự chuẩn hóa) |
| Kỹ năng | `Combat/Skills/*.asset` | `heSo`, `linhLucTieuHao`, `hoiChieu`, `tamXa`, `aoe`, `banKinh` |
| Vật phẩm, trang bị | `Items/<nhóm>/*.asset` (`Bi Tich`, `Dan Duoc`, `Linh Thach`, `Ngoc`, `Nguyen Lieu`, `Trang Bi`) | `bonuses`, `hoiHP`, `expThuong`, `danDoc`, `giaBan`, `doHiem`, model trang bị (mục 5.3), thu thập (mục 7.6) |
| Công pháp | `CongPhap/*.asset` | `expBonus`, `skillId`, `bonuses`, `minTier`, `giaHoc`, `factionId` |
| **Quái** | `Monsters/*.asset` | `hanhVi`, `nguHanh`, `laBoss`, `hpMul`/`congMul`/`thuMul`/`speedMul`/`expMul`/`linhThachMul`, `aggroRadius`, `attackRange`, `attackInterval`, `minTier`/`maxTier` (-1 = theo vùng), `tierBonus`, `respawnDelay`, `drops`; hình dạng: `model`, `chieuCao`, `scale`, `yaw`, `mauNhuom`, `tintStrength`, `mau`; animation: `clipDung`, `clipDi`, `clipChay` |
| Linh thú | `LinhThu/*.asset` | `vaiTro`, `ngoTinh`, tốc độ, hình dạng/màu (có sẵn: gà, hươu, chó, ngựa, mèo, chim cánh cụt, hổ…) |
| Môn phái | `Factions/*.asset` | màu, hệ, vùng nhà, quan hệ ban đầu |
| Vùng bản đồ | `Regions/*.asset` | `linhKhiMultiplier`, `center`, `radius`, `minTier/maxTier`, **`quai`** (danh sách loài + số lượng), **`linhThu`** (loài + số lượng + tỉ lệ), `dacSan` (tài nguyên riêng, mục 7.6); `monsterName`/`soLuongQuai` chỉ dùng khi `quai` trống |

**Thêm mục mới** (vật phẩm, skill, công pháp, vùng…): chuột phải trong Project → *Create → TuTien → …*, đặt `id` duy nhất, rồi **kéo asset vào mảng tương ứng trong `Resources/GameDatabase.asset`** (`canhGioi`, `linhCan`, `skills`, `items`, `linhThu`, `factions`, `regions`, `congPhap`). Không làm bước này thì game không thấy asset mới.

> **Quái (`MonsterData`) không nằm trong `GameDatabase`**: chúng được tham chiếu trực tiếp từ `RegionData.quai` và từ `MonsterZone.monster`. Tạo quái mới = tạo asset rồi thêm vào `quai` của vùng hoặc đặt một `MonsterZone`.

⚠ Đừng chạy menu **2** nếu không muốn mất chỉnh sửa (xem cảnh báo mục 2.1).

### 7.2 Giá trị trong code (sửa mặc định rồi lưu file)

| Muốn đổi | File | Trường (mặc định) |
|---|---|---|
| Tốc độ tu luyện cơ bản | `Scripts/Cultivation/Character/CharacterProgression.cs` | `baseExpPerSecond = 3` |
| Mất tu vi khi đột phá hỏng | cùng file | `expLossOnFail = 0.4` |
| Thời gian Tâm Ma nhẹ | cùng file | `tamMaDuration = 60` giây |
| Cộng dồn sau mỗi lần hỏng (pity) | `Scripts/Cultivation/Systems/CultivationSystem.cs` | `PityPerFail = 0.02` |
| Tốc độ chạy / nhảy | `Scripts/Player/PlayerController.cs` | `baseSpeed = 5.5`, `jumpForce = 6.5`, `gravity = 18`, `jumpKey = V` (tốc độ thực còn cộng `Toc × 0.1`) |
| Số lần tung lại linh căn | `Scripts/UI/HUD/HUD.Character.cs` | `FreeRerolls = 3` |
| Tốc độ tự xoay màn tạo nhân vật | cùng file | `AutoRotateSpeed = 35` độ/giây |
| Số NPC mỗi môn phái / tán tu | `WorldBootstrap` (Inspector) | `npcPerFaction = 6`, `tanTuCount = 6` |
| Tự tải save / hiện màn tạo nhân vật / seed | `WorldBootstrap` (Inspector) | `autoLoadSave`, `showCharacterCreation`, `seed` (0 = ngẫu nhiên) |
| Độ dài 1 ngày game | `Scripts/Core/TimeManager.cs` | `secondsPerDay = 240` |
| Quái hồi sinh mặc định | `Scripts/AI/Monster/MonsterSpawner.cs` | `respawnDelay = 25` (ghi đè theo `MonsterData`/`MonsterZone`) |
| Cây thuốc / node hồi | `Scripts/World/Resources/ResourceNode.cs` | `respawnTime = 45` (hoặc `respawnTime` của `ItemData`) |
| Hệ số ngũ hành | `Scripts/Data/Rules/ElementChart.cs` | `KhacMult = 1.3`, `BiKhacMult = 0.8` |
| Bí Cảnh | `Scripts/World/BiCanh/BiCanhSystem.cs` | `timeLimit = 600`, `portalPos`, `sceneName` (mặc định `BiCanh_Scene`) |
| Bí Cảnh theo scene | `BiCanhSceneConfig` trong scene Bí Cảnh | `spawnPoint`, `generateRooms`, `timeLimit` (0 = mặc định), `displayName`, `music` |
| Tâm Ma: thời gian đánh | `Scripts/Cultivation/Systems/TamMaSystem.cs` | `fightTime = 90` |
| Truy sát | `Scripts/World/Social/CausalityManager.cs` | `huntDelay = 20`, `witnessRadius = 22` |
| Điều kiện lập môn phái | `Scripts/World/Factions/SectManager.cs` | `FoundTierRequired = 3` (Luyện Khí tầng 4), `FoundCost = 500` |
| Công thành | `Scripts/World/Regions/TerritoryManager.cs` | `SiegeCost = 1000`, `SiegeTime = 300` |
| Chiến tranh môn phái | `Scripts/World/Factions/FactionManager.cs` | điều kiện quan hệ `< -40`, xác suất mỗi ngày `0.35` |
| Nhiệm vụ tối đa cùng lúc | `Scripts/World/Social/QuestManager.cs` | `MaxActive = 5` |
| Tu luyện offline | `Scripts/Core/Save/SaveSystem.cs` | `OfflineMaxSeconds = 8 giờ`, `OfflineEfficiency = 0.5` |
| Giữ lại khi luân hồi | `Scripts/Cultivation/Systems/LuanHoiSystem.cs` | `KeepPercent = 0.15` |
| Dịch chuyển nhanh | `Scripts/World/Map/FastTravel.cs` | `Cooldown = 20` giây |
| Bán kính khám phá bản đồ | `Scripts/World/Map/MapSystem.cs` | `revealRadius = 120`, `CellSize = 20` |
| Công thức sát thương | `Scripts/Combat/DamageSystem.cs` | `(Cong × hệSốSkill − Thủ × 0.5) × ngũHành × (Crit ? CritDmg : 1) × Random(0.95..1.05)` |
| Chỉ số quái theo cảnh giới | `Scripts/Character/Factory/CharacterFactory.Creatures.cs` | HP = (40 + bonusHP×0.5) × `hpMul`; Công = (3 + bonusCong×0.6) × `congMul`; Thủ = bonusCong×0.15 × `thuMul` |
| Giá bán/giá mua | `Scripts/Data/Defaults/DefaultGameData.Items.cs` (hoặc `giaBan` trong asset) | – |

### 7.3 Model, prefab, hình ảnh
Trong object `WorldBootstrap` (Inspector):
- **Player Rules / Player Prefabs**: chỉ dùng khi danh mục nhân vật (mục 3) không đủ.
- **Npc Rules / Default Npc Prefabs**: prefab NPC theo môn phái, Hunter, Trưởng lão.
- **Monster Rules / Default Monster Prefabs**: prefab quái theo vùng hoặc hệ ngũ hành. Quái có `model` riêng trong `MonsterData` thì ưu tiên model đó.
- **Linh Thu Prefabs**.
- **Resource Node Rules / Resource Node Prefabs / Resource Node Prefab**: prefab điểm thu thập (thứ tự ưu tiên ở mục 7.6).

Để trống thì game dùng hình khối nguyên thủy có màu. Prefab tài nguyên có sẵn: `Prefabs/Resource/{LinhThach, Plants, Rocks, Trees}`; vũ khí: `Prefabs/Trang Bi` (Sword, Dagger, Hammer, Ax, Bow, Arrow, Shield); linh thú: `Models/LinhThu/*.fbx`.

Địa hình dùng `IslandTerrain` (Map.unity) hoặc cube `Ground` (Prototype_Scene khi chưa bật map). Nhân vật bám đất bằng raycast; đĩa màu đánh dấu vùng có thể bị đất che.

### 7.4 Giao diện
Phím tắt chỉnh trong `Update()` của `UI/HUD/HUD.cs` (bảng) và `Player/PlayerController.cs` (hành động). Bảng chỉ số chi tiết: `HUD.Stats.cs`. Màn tạo nhân vật: `HUD.Character.cs`.

### 7.5 Thêm tính năng
Nguyên tắc: **dữ liệu → ScriptableObject**, **logic → script**, **giao tiếp giữa hệ thống → `EventBus`**. Ví dụ thêm loại nhiệm vụ: thêm vào `QuestType` (hiện có `KillMonsters`, `Collect`, `ReachTier`, `ClearBiCanh`) và `QuestManager.Offer`, theo dõi tiến độ qua `EventBus`.

Quy ước code: file lớn tách bằng `partial class`; file chính `Ten.cs` giữ lõi và là file để gắn MonoBehaviour vào scene, các file `Ten.PhanViec.cs` giữ nhóm hàm.

### 7.6 Tài nguyên thu thập & đặc sản vùng (không cần sửa code)

Điểm thu thập (linh thảo, linh thạch, quặng…) **tự sinh theo dữ liệu**, không có id cố định trong code.

**Bước 1: khai báo trong vật phẩm** (`Items/*/*.asset`, mục *Thu thập trên bản đồ*):

| Trường | Ý nghĩa |
|---|---|
| `Can Gather` | Công tắc chính. Tắt = không bao giờ xuất hiện trên bản đồ. |
| `Nodes Per Region` | Số điểm rải **đều ở mọi vùng**. `0` = chỉ xuất hiện ở vùng có đặc sản. |
| `Gather Amount` | Số vật phẩm nhận mỗi lần nhặt. |
| `Gather Linh Thach` | Tiền linh thạch cộng kèm (0 = không). NPC nhặt node không kèm tiền sẽ nhận theo giá bán. |
| `Respawn Time` | Số giây mọc lại. |
| `Node Prefab` | Prefab riêng của vật phẩm. |

**Bước 2 (tùy chọn): đặc sản vùng** (`Regions/*.asset`, mục *Dac San*): thêm dòng `Item` + `So Luong`. Dòng này **ghi đè** số mặc định ở riêng vùng đó (đặt `0` để vùng không có) hoặc **thêm** vật phẩm chỉ có ở vùng đó.

**Bước 3 (tùy chọn): đặt chính xác bằng Zone.** Vật phẩm đã có `ResourceZone` trong vùng thì **không** rải theo `ItemData`/`dacSan` nữa (mục 4.2).

**Thêm một tài nguyên mới** (ví dụ "Linh thạch trung"): *Create → TuTien → Item* → đặt `id`, `giaBan`, `expThuong` (nếu hấp thụ được) → bật `Can Gather` → gán `Node Prefab` → kéo asset vào mảng `Items` của `GameDatabase` → (nếu là đặc sản) thêm vào `Dac San` của các vùng mong muốn.

**Thứ tự chọn prefab của một điểm thu thập:** (1) rule khớp `itemId` trong `WorldBootstrap`; (2) `Node Prefab` của vật phẩm; (3) danh sách chung `Resource Node Prefabs`; (4) `Resource Node Prefab` dự phòng; (5) hình khối tạm tô màu `mau` của vật phẩm. ⚠ Danh sách chung (3) dùng cho **mọi** vật phẩm không có rule/prefab riêng, nên **đừng bỏ prefab của một vật phẩm cụ thể vào đó**.

**Dùng và bán vật phẩm:** vật phẩm có hiệu ứng (`expThuong`, `hoiHP`…) hiện nút **DÙNG** trong Túi đồ dù không phải đan dược; nút **BÁN** luôn có. Cửa hàng NPC chỉ bán đan dược thật sự (`type = Pill`).

**Mặc định hiện có:** `linh_thao` rải đều 8 điểm/vùng (+8 linh thạch/lần nhặt); `linh_thach_ha` chỉ ở vùng đặc sản (2 viên/lần nhặt, bán 10, +25 tu vi khi dùng). Dữ liệu mặc định nằm trong `DefaultGameData.ApplyRegionResources`. Có sẵn thêm prefab linh thạch Hạ/Trung/Thượng.

---------------------------------------------------------------------

## 8. Cách chơi

### Điều khiển
| PC | Mobile |
|---|---|
| **WASD** di chuyển, **V** nhảy | Joystick trái, nút **Nhảy** |
| **Space** đánh (giữ), **1 / 2** kỹ năng | Nút **Đánh**, hai nút kỹ năng |
| **C** tu luyện / dừng, **B** đột phá | Nút Tu luyện, Đột phá |
| **T** khế ước linh thú, **M** cưỡi, **H** uống Hồi Huyết Đan | Nút Khế ước, Cưỡi, Đan |
| **G** nói chuyện NPC gần nhất | Nút Nói chuyện (hiện khi đứng gần NPC) |
| **I** túi đồ · **K** công pháp · **J** nhiệm vụ · **P** môn phái · **L** lãnh thổ · **F** xếp hạng · **N** bản đồ | Thanh nút phía trên, minimap (chạm để mở bản đồ lớn) |
| **Tab** camera top-down · **Q/E** hoặc chuột phải xoay camera | Vuốt nửa phải màn hình |
| **F1** menu debug · **Esc** đóng bảng | – |

Khi đang gõ chữ (ô đạo hiệu, tên môn phái…) các phím tắt tạm tắt.

### Vòng chơi cơ bản
1. **Tạo nhân vật** (tên, giới tính, model, linh căn).
2. **Tu luyện (C)** để tăng tu vi, **đánh quái** để lấy tu vi, linh thạch, vật phẩm. Đi gần **Linh Thảo/rương/linh thạch** là tự nhặt.
3. Khi thanh tu vi đầy, bấm **Đột phá (B)**. Thất bại mất tu vi và bị Tâm Ma nhẹ, nhưng lần sau dễ hơn (pity).
4. **Đột phá đại cảnh giới** (Luyện Khí → Trúc Cơ → Kim Đan → Nguyên Anh → Hóa Thần) có thể gặp **Tâm Ma** (đánh bản sao của chính mình) rồi **Thiên Kiếp** (né các vòng đỏ trước khi sét giáng).
5. Vào vùng **linh khí cao** (Bắc Mang Hoang, Tây Hoang Mạc, Nam Đầm Lầy) để tu luyện nhanh hơn nhưng quái mạnh hơn. Đảo có 5 vùng: **Trung Châu**, **Đông Thương Mãnh**, **Bắc Mang Hoang**, **Tây Thạch Hoang Mạc**, **Nam Cương Đầm Lầy**.
6. Khám phá để **mở sương mù bản đồ**, rồi dùng **dịch chuyển nhanh** giữa các vùng đã đến.

### Các hệ thống
- **Linh căn & ngũ hành:** Kim khắc Mộc, Mộc khắc Thổ, Thổ khắc Thủy, Thủy khắc Hỏa, Hỏa khắc Kim. Khắc ×1.3, bị khắc ×0.8. Dị linh căn Lôi/Băng/Phong và Thiên Linh Căn hiếm và mạnh, mỗi loại có kỹ năng riêng.
- **Quái:** mỗi vùng có nhiều loài (hổ vương, linh lộc, yêu kê, mèo độc…), có hành vi, hệ ngũ hành, Boss và bảng rơi đồ riêng (`MonsterData`).
- **Công pháp (K):** 7 công pháp có phẩm cấp, tăng tốc tu luyện, thêm chỉ số và một kỹ năng. Học từ trưởng lão môn phái (thiện cảm ≥ 30 và đủ cảnh giới), bí tịch hoặc phần thưởng.
- **Nhiệm vụ (J):** nói chuyện NPC (G) → *Nhận nhiệm vụ* (diệt yêu, thu thập, đột phá, Bí Cảnh). Hoàn thành để nhận thưởng và tăng thiện cảm môn phái.
- **NPC có trí nhớ:** nhớ bạn đã giúp/tặng quà/đánh/giết, quên dần và truyền tin đồn cho nhau. Giết đệ tử một phái sẽ bị **truy sát** sau ít giây, nhân chứng ghi nhớ.
- **Cửa hàng NPC:** nói chuyện → *Cửa hàng*. Hàng đổi mỗi 3 ngày game, giá phụ thuộc thiện cảm; thiện cảm ≤ −40 thì không bán.
- **Trang bị:** nhìn thấy được trên người (áo, quần, giày, mũ, áo choàng, ba lô, vũ khí), có thuộc tính phụ ngẫu nhiên và **ổ khảm**. Chọn ngọc trong túi → chọn ô trang bị đang mặc để **khảm**. Bảng **Xem chi tiết chỉ số »** cho biết mỗi chỉ số đến từ nguồn nào. Mỗi kiểu vũ khí có animation đánh riêng.
- **Đan độc:** dùng đan dược tích độc; độc cao làm tu luyện chậm, giảm tỷ lệ đột phá. Dùng *Giải Độc Đan* để giải.
- **Linh thú:** đứng gần linh thú hoang (≤ 5m), bấm **Khế ước (T)** (tốn 30 linh lực). Cho ăn để giữ độ vui; lên cấp khi cùng bạn săn quái; **tiến hóa** Phàm → Linh → Tiên bằng Yêu Đan. Thú đói hiệu quả giảm một nửa. Một số thú có thể **cưỡi**.
- **Môn phái của bạn (P):** cần Luyện Khí tầng 4 và 500 linh thạch. Mời NPC gia nhập khi thiện cảm ≥ 30; xây 4 công trình (Linh Tuyền, Đan Phòng, Kho Lương, Võ Đường). **Karma** ảnh hưởng lòng trung thành.
- **Lãnh thổ (L):** các phái tranh địa bàn theo ngày. Có ≥ 3 đệ tử, đứng trong vùng đối phương và bấm **Công thành** để chiếm; địa bàn cho thu nhập mỗi ngày.
- **Bí Cảnh:** cổng tím gần điểm xuất phát, mở một **scene riêng (additive)** `BiCanh_Scene`. Gồm 6–8 phòng sinh theo seed (chiến đấu, kho báu, bẫy, suối hồi phục); hạ Boss, bước vào cổng xanh để nhận thưởng. Giới hạn 10 phút, không lưu và không dịch chuyển nhanh được bên trong.
- **Luân hồi:** khi chết bạn giữ lại một phần tu vi (15%), nhận Đạo Vận và đổi linh căn. **Phi Thăng** ở đỉnh Hóa Thần hậu kỳ để kết thúc và mở New Game+.
- **Lưu/Tải:** nút *Lưu/Tải* góc dưới trái; save JSON có backup xoay vòng. Có tu luyện **offline** (tối đa 8 giờ, hiệu suất 50%).
- **Thế giới tự vận hành:** 4 môn phái (Hợp Hoan, Ma La, Thần Tiên, Tuyết Sơn) + tán tu, chiến tranh môn phái theo ngày, bảng xếp hạng, tin tức, tuyển đệ tử bù, NPC dùng State Machine + Utility với LOD AI.

### Mẹo mở đầu
- **F1** để thử nhanh: +1000 tu vi, đầy tu vi, tăng tốc tu luyện/thời gian ×10, +5000 linh thạch, hồi đầy, xóa file save.
- Tặng quà cho NPC để mua đồ rẻ hơn và nhận nhiệm vụ; tránh giết người vô cớ nếu không muốn bị truy sát.
- Giữ vài *Giải Độc Đan* trước khi đột phá lớn.
- Linh căn chỉ tung lại được **trước khi bấm BẮT ĐẦU TU TIÊN**: hãy chọn kỹ.

---------------------------------------------------------------------

## 9. Cấu trúc

```
Assets/_Project/
  Docs/              CAU_TRUC_DU_AN.md, HUONG_DAN_ZONE.md
  Editor/            (asmdef TuTien.Editor, menu Tu Tien)
    Island/ Scatter/ Setup/ Zones/
  IslandMap/         heightmap.raw, splat.raw, map.json, Layers/, Materials/, Prefab/, Source/
  Models/LinhThu/    FBX linh thú
  Prefabs/           Player, NPC, Trang Bi, Resource/{Trees,Plants,Rocks,LinhThach}
  Resources/         GameDatabase, CharacterCatalog, WeaponAnims, Animators/, Materials/, Shaders/
  Scenes/            Prototype_Scene, Map, BiCanh_Scene (tạo bằng menu Island → 2)
  ScriptableObjects/ Combat, CongPhap, Cultivation, Factions, Items/*, LinhThu, Monsters, Regions
  Scripts/           (asmdef TuTien.Runtime)
    AI/{Monster,NPC}  Character/{Core,Factory,Visuals}  Combat/  Core/{Fx,Save}
    Cultivation/{Systems,Character}  Data/{Definitions,Defaults,Rules}  Items/  Player/
    UI/HUD/  World/{Bootstrap,BiCanh,Creatures,Factions,Map,Regions,Resources,Social,Zones}
  Tests/EditMode/    (unit test, asmdef TuTien.Tests)
```

**Không đổi tên/di chuyển** thư mục `Resources/` và các file trong đó (code gọi `Resources.Load` với `GameDatabase`, `CharacterCatalog`, `WeaponAnims`, `Animators/...`, `Materials/TuTien_Base`, `Shaders/TuTienGlow`). Các đường dẫn Editor đang dùng cứng: `IslandMap/`, `Resources/`, `Scenes/`, `ScriptableObjects/`, `Prefabs/Player`, `Prefabs/NPC`, `Prefabs/Trang Bi`. Luôn di chuyển file **trong cửa sổ Project của Unity** (hoặc kèm file `.meta`).

---------------------------------------------------------------------

## 10. Xử lý sự cố

| Triệu chứng | Cách xử lý |
|---|---|
| Vật thể màu hồng | Xóa `Resources/Materials/TuTien_Base.mat` rồi chạy menu **1** (hoặc **0**). |
| Màn tạo nhân vật báo "Chưa có model cho giới tính này" | Chạy menu **5** hoặc thêm model vào danh mục (mục 3). Nếu chỉ có model giới tính khác, đặt `Gender = Khac` để dùng chung. |
| Không thấy nút giới tính **Khác** | Bình thường: nút chỉ hiện khi danh mục có model `Gender = Khac`. |
| Nhân vật quay sai hướng / quá cao thấp | Chỉnh `Yaw Offset` / `Target Height` trong danh mục. |
| Nhân vật không có animation đánh/chết | Kiểm tra model là Humanoid và Animator có controller; thử menu **4** (ghi đè). Không có Animator thì game dùng hiệu ứng thủ tục. |
| Cảnh báo "không có Animator Controller, dùng hiệu ứng thủ tục" | Chạy menu **0** hoặc **4**, hoặc gán `Animator Override` cho model đó. |
| Cầm vũ khí nhưng không có animation đánh riêng / báo "Không tìm thấy clip" | Kiểm tra pack Kevin Iglesias nằm ở `Assets/Kevin Iglesias/Human Animations/Animations`, rồi chạy menu **7**. |
| Mặc trang bị nhưng không thấy áo/quần | Cần pack `JC_StylizedModularCharacters`; chạy menu **6**. Kiểm tra `modelParts` đúng tên mesh con. |
| Sau khi chạy menu **2** trang bị mất model | Chạy menu **6** để gán lại; hoặc khôi phục từ Git. |
| Map không hiện / nhân vật rơi xuyên đất | Kiểm tra `Map From Prefab` và các prefab Terrain/Objects trong `WorldBootstrap`; chạy **Island → 1** (Map.unity) hoặc **Island → 5** (Prototype_Scene). Kiểm tra package Terrain đã bật. |
| Minimap trắng / không có nền | Gán `Map Colormap` (chạy Island → 1 hoặc 5 sẽ tự tìm `colormap.png` trong `IslandMap`). |
| Quái/tài nguyên không xuất hiện đúng chỗ | Kiểm tra Zone: loài đã có khu trong vùng thì chỉ sinh trong khu đó. Giữ Scale (1,1,1), kiểm tra `radius`/`minRadius`, kiểm tra tên object vùng là `Area_<id>`. |
| Vào Bí Cảnh báo thiếu scene | Chạy **Island → 2** để tạo `BiCanh_Scene` và đưa vào Build Settings; kiểm tra `Scene Name` trên `BiCanhSystem`. |
| Không dịch chuyển nhanh được | Vùng phải **đã khám phá**; hồi chiêu 20 giây; không dùng được trong Bí Cảnh, khi độ kiếp hoặc khi đã chết. |
| Nhặt vật phẩm A nhưng nhận vật phẩm B / hình dạng không khớp | Prefab của A đang nằm trong danh sách chung `Resource Node Prefabs`. Chuyển sang `Node Prefab` của ItemData hoặc `Resource Node Rules` (mục 7.6). |
| Vật phẩm thu thập mới không xuất hiện | Kiểm tra: `Can Gather` bật; `Nodes Per Region` > 0 hoặc vùng có `Dac San`; asset đã nằm trong mảng `Items` của `GameDatabase`; vật phẩm chưa bị `ResourceZone` khác chiếm. Console sẽ cảnh báo nếu thiếu. |
| Chữ tiếng Việt thiếu dấu | Font mặc định thiếu glyph: đặt font Unicode riêng trong `Fx.DefaultFont`. |
| Số liệu bị về mặc định | Có thể đã chạy menu **2**. Khôi phục từ Git/backup. |
| Muốn xóa save | Menu **Mở thư mục save**, xóa `save.json` (hoặc F1 → Xóa file save). |
| Chơi lại vẫn không hiện màn tạo nhân vật | Save cũ đã có nhân vật: xóa save, hoặc dùng *Đổi nhân vật / giới tính* trong Túi đồ. |

---------------------------------------------------------------------

## 11. Lịch sử thay đổi

### v1.3
- **Map đảo 4180 × 2352 m** (Terrain từ heightmap/splat/`map.json`), scene `Map.unity`, công cụ **Island** (cài đặt scene, chuẩn bị địa hình 5 vùng, rải model, dựng lại Terrain/vật thể) và `WorldBootstrap` hỗ trợ `Map From Prefab`.
- **Hệ thống Zone**: `RegionZone`, `MonsterZone`, `LinhThuZone`, `ResourceZone`/`ResourceSlot`, `LinhKhiZone` cùng công cụ Editor và tài liệu `HUONG_DAN_ZONE.md`.
- **Bản đồ & dịch chuyển nhanh**: minimap, bản đồ lớn (N), sương mù khám phá, đánh dấu điểm đến, dịch chuyển nhanh (hồi 20 giây).
- **Quái dạng dữ liệu** (`MonsterData`, thư mục `Monsters/`): hành vi, hệ, Boss, drops, model/animation riêng; `RegionData` có danh sách `quai` và `linhThu` theo vùng.
- **Bí Cảnh dạng scene riêng (additive)** với `BiCanhSceneConfig` (điểm xuất hiện, tự sinh phòng, giới hạn thời gian, nhạc).
- **Trang bị nhìn thấy được**: `EquipmentVisual`, `SkinnedOutfit` (ghép áo/quần/giày/mũ từ bộ khác lên nhân vật), áo choàng, ba lô, vũ khí tay phải/trái và vỏ; icon vật phẩm.
- **Animation vũ khí** theo kiểu vũ khí × giới tính (`WeaponAnims.asset`).
- **Menu mới**: `6. Gán model trang bị`, `7. Dựng lại animation vũ khí`, nhóm `Island`, nhóm `Zone`, `Tools → Island Map`.
- **Cấu trúc lại mã nguồn**: tách file lớn bằng `partial class`, HUD chia thành nhiều bảng, thư mục con theo chức năng (xem mục 9).
- Thêm 5 vùng, các loài quái và linh thú mới, prefab tài nguyên (cây, cây bụi, nấm, đá, linh thạch Hạ/Trung/Thượng).
- Thêm `Tests/EditMode` cho tài nguyên thu thập và đặc sản vùng.

### v1.1 (hoàn chỉnh, tích hợp từ bản vá 1.2 cũ)
- Tung lại linh căn khi tạo nhân vật (3 lần), giới tính **Khác** (giữ nguyên `Nam=0, Nữ=1` nên save cũ vẫn đọc đúng), xoay/tự xoay model, tùy chọn `showCharacterCreation`.
- Công cụ Editor an toàn hơn: *Setup All* chỉ tạo phần còn thiếu; các mục ghi đè có nhãn **(GHI ĐÈ)** và hỏi xác nhận.
- Animation tự nghe sự kiện, hiệu ứng thủ tục khi thiếu Animator, `CastArea`/`Meditate`, bám đất/Terrain, camera chặn vật cản, bảng chỉ số chi tiết (`StatReport`), đổi nhân vật ngay trong game.

**Chưa có trong bản này:** model quái/cây hoàn chỉnh (bạn tự thêm), VFX/SFX, tutorial, uGUI, Localization.

---------------------------------------------------------------------

## 12. Lộ trình tiếp theo
1. Thay primitive còn lại bằng model low-poly, uGUI/UI Toolkit cổ phong, VFX/SFX, font tiếng Việt tùy chỉnh (nếu font mặc định thiếu dấu).
2. Chuyển AI sang Job System/Burst khi vượt ~200 NPC.
3. Addressables, Localization.
4. Build Android: menu **Tu Tien → Cấu hình Android**, rồi Build Settings.

## Lưu ý
- Code được viết và rà soát không qua trình biên dịch Unity trong môi trường tạo; nếu có lỗi nhỏ khi mở lần đầu, hãy gửi log Console để sửa.
- IMGUI cho HUD là giải pháp prototype; nên thay bằng uGUI ở giai đoạn sau.
