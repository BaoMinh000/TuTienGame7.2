# Hướng dẫn: Map đảo + Zone trong Prototype_Scene

## 1. Làm một lần
1. Mở `Prototype_Scene`.
2. `Tu Tien > Island > 5. Cài đặt Prototype_Scene dùng map`
   - lưu `IslandObjects` thành prefab (`IslandMap/Prefab/IslandObjects.prefab`),
   - gán prefab Terrain + Objects, vị trí Terrain, colormap vào `WorldBootstrap`,
   - tắt cube `Ground`, bật `Map From Prefab`.
3. `Tu Tien > Zone > Tạo khung Zone từ dữ liệu vùng` -> dựng `Regions/Region_x/...` (cần đã có GameDatabase asset: `Tu Tien > 0. Setup All`).
4. Lưu scene.

Khi Play: nếu `Map From Prefab` BẬT thì map luôn được dựng lại từ prefab (bản đặt sẵn trong scene bị thay, scene không bị sửa).
Tắt thì dùng map trong scene; scene thiếu IslandTerrain/IslandObjects mới dựng từ prefab.
Sau khi dựng lại vật thể bằng IslandMapImporter, chạy lại mục 5 để cập nhật prefab IslandObjects.

## 2. Cây Hierarchy
```
Regions
└─ Region_trung_chau            (RegionZone)
   ├─ Monsters      -> MonsterZone_x   (MonsterZone)
   ├─ LinhThu       -> LinhThuZone_x   (LinhThuZone)
   ├─ Mines         -> Mine_x          (ResourceZone) -> Slot_01, Slot_02... (ResourceSlot)
   ├─ Items         -> ItemZone_x      (ResourceZone, không slot = rải ngẫu nhiên)
   └─ LinhKhi       -> LinhKhiZone_x   (LinhKhiZone)
```
Quái / node / linh thú sinh ra là CON của khu tương ứng. Giữ Scale = (1,1,1) cho các object này.

## 3. Quy tắc
- Khu là hình tròn (hoặc vành khăn nếu `Min Radius` > 0) trên mặt phẳng XZ, vẽ gizmo màu trong Scene view.
- Loài quái / linh thú / vật phẩm đã có khu trong vùng -> khu phụ trách, không rải ngẫu nhiên khắp vùng nữa. Loài chưa có khu vẫn rải như cũ.
- Khu tạo từ RegionData mặc định phủ cả vùng nên chưa đổi gameplay cho tới khi bạn kéo / thu nhỏ.
- Mỏ: ResourceZone + ResourceSlot con (slot có thể ghi đè vật phẩm). Chuột phải component ResourceZone > "Rải slot ngẫu nhiên".
- Linh khí: LinhKhiZone ưu tiên hơn hệ số của vùng (Replace / Multiply, `priority`, `smoothEdge`).
- Vật phẩm trong ResourceZone phải bật `canGather` trong ItemData.
- Thêm khu nhanh: chuột phải trong Hierarchy > Tu Tien > Zone.

## 4. Lưu ý
- `Tu Tien > 3. Dựng lại Prototype Scene (GHI ĐÈ)` xoá scene và dựng cube Ground mới -> mất map + zone; sau đó chạy lại mục 1.
- Asmdef Runtime đã thêm `versionDefines` cho `UNITY_TERRAIN` (trước đó define này không có thì IslandWorld coi như không có Terrain).
