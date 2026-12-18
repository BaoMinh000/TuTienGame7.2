using System;
using System.Collections.Generic;
using UnityEngine;

namespace TuTien.EditorTools
{
    public enum ScatterSpace
    {
        [InspectorName("Đất liền (đặt theo mặt Terrain)")] Land,
        [InspectorName("Biển (đặt ở mực nước)")] Sea
    }

    public enum ScatterArea
    {
        [InspectorName("Toàn bản đồ")] Whole,
        [InspectorName("Hình tròn")] Circle,
        [InspectorName("Hình chữ nhật")] Rect
    }

    [Serializable]
    public class ScatterEntry
    {
        public GameObject prefab;
        [Tooltip("Tỉ lệ xuất hiện tương đối so với các model khác trong nhóm (2 = nhiều gấp đôi 1)")]
        [Min(0f)] public float weight = 1f;
    }

    [Serializable]
    public class ScatterGroup
    {
        public string name = "Nhóm mới";
        public bool enabled = true;
        [Tooltip("Kéo model (prefab) vào đây")]
        public List<ScatterEntry> models = new List<ScatterEntry>();
        public ScatterSpace space = ScatterSpace.Land;
        [Min(0)] public int count = 100;

        [Header("Kích thước")]
        public float scaleMin = 0.8f;
        public float scaleMax = 1.2f;

        [Header("Điều kiện đặt")]
        [Tooltip("Độ cao so với mực nước (m) của mặt đất. Với Biển: độ sâu đáy (số âm) hoặc để rộng.")]
        public float heightMin = 1f;
        public float heightMax = 600f;
        [Tooltip("Độ dốc (độ)")]
        public float slopeMin = 0f;
        public float slopeMax = 35f;
        [Tooltip("Loại nền được đặt, cách nhau dấu phẩy. Layer: rock, snow, sand, redrock, grass. Để trống = mọi loại. Chỉ áp dụng cho Đất liền.")]
        public string allowedLayers = "";
        [Tooltip("Khoảng cách tối thiểu giữa 2 vật thể (mét)")]
        public float minDistance = 6f;
        public int seed = 1;

        [Header("Vùng rải")]
        public ScatterArea area = ScatterArea.Whole;
        [Tooltip("Tâm (x, z) khi chọn Hình tròn")] public Vector2 center;
        public float radius = 250f;
        [Tooltip("Góc dưới-trái (x, z) khi chọn Hình chữ nhật")] public Vector2 rectMin = new Vector2(-500f, -500f);
        [Tooltip("Góc trên-phải (x, z) khi chọn Hình chữ nhật")] public Vector2 rectMax = new Vector2(500f, 500f);

        [Header("Đặt vật thể")]
        public bool randomYaw = true;
        public bool alignBottom = true;
        [Tooltip("Dịch lên (+) / chìm xuống (-) so với mặt đất hoặc mực nước")]
        public float yOffset = 0f;
    }

    /// <summary>Cấu hình công cụ rải model: đảo chính và quần đảo có danh sách riêng.</summary>
    public class ScatterSettings : ScriptableObject
    {
        public string mainRoot = "Scatter_DaoChinh";
        public List<ScatterGroup> mainIsland = new List<ScatterGroup>();
        public string archipelagoRoot = "Scatter_QuanDao";
        public List<ScatterGroup> archipelago = new List<ScatterGroup>();
    }
}
