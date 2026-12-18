using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TuTien
{
    /// <summary>
    /// Bí Cảnh: phụ bản nạp theo kiểu ADDITIVE (scene riêng, mặc định "BiCanh_Scene").
    /// Thế giới ngoài không bị huỷ: chỉ ẩn (SetActive false) rồi bật lại khi rời, nên không dựng lại WorldBootstrap,
    /// NPC/quái/tài nguyên không sinh lại, quay về nhanh.
    ///
    /// VÀO : màn hình chờ -> nạp scene Additive -> ẩn vật thể thế giới ngoài -> scene Bí Cảnh thành scene active
    ///       (ánh sáng/sương mù/nhạc của scene đó có hiệu lực) -> đưa người chơi tới điểm xuất hiện.
    /// RA  : quay scene chính thành active -> bật lại thế giới -> đặt người chơi ở cổng -> gỡ scene Bí Cảnh.
    ///
    /// KHÔNG bị ẩn : người chơi, linh thú đang theo, Camera, HUD, mọi Singleton (GameManager, TimeManager, MapSystem...).
    ///
    /// KHI ĐANG Ở BÍ CẢNH
    ///   Tạm dừng : NPC, quái, tài nguyên và bộ sinh quái của thế giới ngoài (bị ẩn); bản đồ không khám phá thêm.
    ///   Vẫn chạy : thời gian game (TimeManager, ngày/đêm, sự kiện sang ngày), tu luyện, chiến đấu, HUD, đồng hồ Bí Cảnh.
    ///   Lưu game : cho phép; vị trí lưu là CỔNG (thoát game trong Bí Cảnh -> lần sau vào lại ở cổng).
    /// </summary>
    public partial class BiCanhSystem : Singleton<BiCanhSystem>
    {
        public const string DefaultSceneName = "BiCanh_Scene";
        const float Cell = 34f, RoomSize = 22f, CorridorWidth = 6f;

        [Tooltip("Tên scene Bí Cảnh (phải có trong Build Settings; chưa có thì dùng scene trống tạo lúc chạy).")]
        public string sceneName = DefaultSceneName;
        public Vector3 portalPos;
        public float timeLimit = 600f;

        public bool Active { get; private set; }
        /// <summary>Đang chuyển cảnh (màn hình chờ). Khi Busy: chưa vào được, chưa rời được.</summary>
        public bool Busy { get; private set; }
        public float TimeLeft { get; private set; }
        public int Seed { get; private set; }
        public int RoomCount { get; private set; }
        public bool BossDead { get; private set; }

        Scene biScene;
        BiCanhSceneConfig config;
        bool useRooms;
        float fade;                       // 0 = trong suốt, 1 = màn hình chờ che kín
        string loadingText = "";
        GameObject root, exitPortal;
        readonly List<GameObject> hidden = new List<GameObject>();
        readonly List<Rect> walkable = new List<Rect>();
        float totalLimit;

        // ------------------------------------------------------------------ cập nhật
        void Update()
        {
            if (!Active) return;
            TimeLeft -= Time.deltaTime;
            var p = PlayerController.Instance;
            if (p == null) return;
            if (TimeLeft <= 0f) { EventBus.Log("Bí Cảnh sụp đổ do hết thời gian!"); Leave(false); return; }
            if (BossDead && exitPortal != null)
            {
                Vector3 a = p.transform.position; a.y = 0; Vector3 b = exitPortal.transform.position; b.y = 0;
                if (Vector3.Distance(a, b) < 2.5f) Leave(true);
            }
        }

        // ------------------------------------------------------------------ màn hình chờ
        IEnumerator Fade(float to, float seconds)
        {
            float from = fade, t = 0f;
            while (t < seconds)
            {
                t += Time.unscaledDeltaTime;
                fade = Mathf.Lerp(from, to, Mathf.Clamp01(t / seconds));
                yield return null;
            }
            fade = to;
        }

        GUIStyle loadStyle;

        void OnGUI()
        {
            if (fade <= 0.001f) return;
            GUI.depth = -1000;
            var old = GUI.color;
            GUI.color = new Color(0.03f, 0.02f, 0.07f, fade);
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
            GUI.color = new Color(1f, 1f, 1f, fade);
            if (loadStyle == null)
            {
                loadStyle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = 26, richText = true };
                loadStyle.normal.textColor = new Color(0.8f, 0.65f, 1f);
            }
            GUI.Label(new Rect(0, Screen.height * 0.5f - 30f, Screen.width, 60f), loadingText, loadStyle);
            GUI.color = old;
        }
    }
}
