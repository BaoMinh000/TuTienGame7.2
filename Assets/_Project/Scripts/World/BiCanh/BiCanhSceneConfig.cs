using UnityEngine;

namespace TuTien
{
    /// <summary>
    /// Đặt 1 object gắn script này trong scene Bí Cảnh (BiCanh_Scene...). Không có cũng chạy được (dùng giá trị mặc định).
    /// Mỗi loại Bí Cảnh = 1 scene riêng với cấu hình riêng: địa hình, ánh sáng, sương mù, nhạc.
    /// </summary>
    public class BiCanhSceneConfig : MonoBehaviour
    {
        [Tooltip("Điểm người chơi xuất hiện. Để trống = vị trí của object này.")]
        public Transform spawnPoint;
        [Tooltip("Bật: hệ thống tự sinh chuỗi phòng + quái + Boss quanh điểm xuất hiện. Tắt: scene tự có địa hình/quái (bạn tự làm).")]
        public bool generateRooms = true;
        [Tooltip("Thời gian giới hạn (giây). 0 = dùng mặc định của BiCanhSystem.")]
        public float timeLimit = 0f;
        public string displayName = "Bí Cảnh";
        [Header("Nhạc nền (tuỳ chọn)")]
        public AudioClip music;
        [Range(0f, 1f)] public float musicVolume = 0.5f;

        public Vector3 SpawnPosition { get { return spawnPoint != null ? spawnPoint.position : transform.position; } }

        void Start()
        {
            if (music == null) return;
            var a = gameObject.AddComponent<AudioSource>();
            a.clip = music; a.loop = true; a.volume = musicVolume; a.spatialBlend = 0f;
            a.Play();
        }
    }
}
