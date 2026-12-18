// Đặt vào: Assets/_Project/Editor/Island/IslandMapSettings.cs  (cùng thư mục với IslandMapImporter.cs)
#if UNITY_EDITOR
using UnityEngine;

namespace IslandMap
{
    public enum FitMode
    {
        [InspectorName("Giữ nguyên kích thước prefab")] None,
        [InspectorName("Khớp bán kính trên bản đồ")] ToRadius,
        [InspectorName("Khớp khung rộng x dài trên bản đồ")] ToFootprint
    }

    public enum ClusterFit
    {
        [InspectorName("Giữ nguyên kích thước prefab")] None,
        [InspectorName("Khớp chiều rộng (Đông-Tây)")] FitWidth,
        [InspectorName("Khớp chiều dài (Bắc-Nam)")] FitLength,
        [InspectorName("Khớp cả hai (vừa khung, giữ tỉ lệ)")] FitBoth,
        [InspectorName("Kéo giãn cho đầy khung (chỉ nên dùng khi Yaw = 0)")] Stretch
    }

    [System.Serializable]
    public class ObjectSetting
    {
        public GameObject prefab;
        [Tooltip("Cách tự co giãn prefab theo kích thước thiết kế trên bản đồ")]
        public FitMode fit = FitMode.None;
        [Tooltip("Hệ số nhân kích thước ngẫu nhiên trong khoảng Min..Max (1 = giữ nguyên)")]
        public float scaleMin = 1f, scaleMax = 1f;
        [Tooltip("Dịch lên (+) / chìm xuống (-) so với mặt đất hoặc mặt nước, đơn vị mét")]
        public float yOffset = 0f;
        [Tooltip("Bật: đáy prefab chạm mặt đất/nước (bất kể pivot đặt ở đâu). Tắt: dùng pivot của prefab")]
        public bool alignBottom = true;
        public bool randomYaw = false;
        [Tooltip("Góc xoay cố định khi không bật Random Yaw")]
        public float yaw = 0f;
    }

    [System.Serializable]
    public class ClusterSetting
    {
        [Tooltip("Prefab cả cụm quần đảo (đặt một lần). Để trống = rải 70 khối đá tạm")]
        public GameObject prefab;
        public ClusterFit fit = ClusterFit.FitBoth;
        [Tooltip("Nhân thêm lên sau khi khớp khung. 1 = vừa khít, 1.2 = to hơn 20%")]
        public float scale = 1f;
        [Tooltip("Xoay quanh trục Y (độ)")]
        public float yaw = 0f;
        [Tooltip("Dịch cụm so với tâm tính từ bản đồ, mét (x = Đông, z = Bắc, y = độ cao)")]
        public Vector3 offset = Vector3.zero;
        [Tooltip("Bật: đáy cụm nằm ở mực nước trừ đi 'Độ chìm'. Tắt: dùng pivot + offset.y")]
        public bool bottomAtSea = true;
        [Tooltip("Cụm chìm dưới mực nước bao nhiêu mét")]
        public float seaDepth = 2f;
        [Tooltip("Chừa thêm viền quanh các khối đá khi tính khung cụm (đơn vị Blender)")]
        public float padding = 0f;
    }

    public class IslandMapSettings : ScriptableObject
    {
        [Header("Dữ liệu & kích thước thế giới")]
        public string folder = "Assets/_Project/IslandMap";
        [Tooltip("1 đơn vị Blender = ? mét (chỉ áp dụng khi dựng Terrain mới)")]
        public float metersPerUnit = 50f;
        [Tooltip("Nhân độ cao núi (chỉ áp dụng khi dựng Terrain mới)")]
        public float verticalScale = 50f;
        public int alphamapRes = 1024;
        public float riverWidth = 12f;
        [Tooltip("Seed cho các giá trị ngẫu nhiên (xoay, scale). Đổi số để xáo lại")]
        public int randomSeed = 1;

        [Header("Quần đảo phía Đông (cả cụm)")]
        public ClusterSetting archipelago = new ClusterSetting();

        [Header("Vật thể")]
        [Tooltip("Thành phố / thành chính lớn trên đảo (ví dụ khu vực trung tâm như Trung Châu)")]
        public ObjectSetting city = new ObjectSetting();

        [Tooltip("Pháo đài / đồn lũy / cứ điểm phòng thủ")]
        public ObjectSetting fort = new ObjectSetting();

        [Tooltip("Cây cối / rừng cây trên đảo: tự co theo bán kính thiết kế và xoay ngẫu nhiên quanh trục Y")]
        public ObjectSetting tree = new ObjectSetting { fit = FitMode.ToRadius, randomYaw = true };

        [Tooltip("Đá / tảng đá / vách đá trên đảo: tự co theo bán kính thiết kế và xoay ngẫu nhiên quanh trục Y")]
        public ObjectSetting rock = new ObjectSetting { fit = FitMode.ToRadius, randomYaw = true };

        [Tooltip("Đảo nhỏ / cồn đảo / mỏm đá nổi riêng lẻ quanh đảo chính: tự co theo bán kính và xoay ngẫu nhiên")]
        public ObjectSetting islet = new ObjectSetting { fit = FitMode.ToRadius, randomYaw = true };

        [Tooltip("Thuyền / tàu nhỏ trên mặt nước hoặc vùng ven biển: xoay ngẫu nhiên quanh trục Y")]
        public ObjectSetting boat = new ObjectSetting { randomYaw = true };

        [Tooltip("Tinh thể / điểm khoáng thạch hoặc tài nguyên đặc biệt (ví dụ tinh thể linh thạch)")]
        public ObjectSetting crystal = new ObjectSetting();

        [Tooltip("Bến tàu / cầu cảng nhô ra mặt nước để neo đậu hoặc nối bờ")]
        public ObjectSetting pier = new ObjectSetting();
    }
}
#endif