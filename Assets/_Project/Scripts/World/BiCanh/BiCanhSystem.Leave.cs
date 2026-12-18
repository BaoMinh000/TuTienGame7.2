using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TuTien
{
    public partial class BiCanhSystem
    {
        // ------------------------------------------------------------------ rời
        public void Leave(bool completed, bool teleportBack = true)
        {
            if (!Active) return;
            Active = false; Busy = true;
            fade = 1f; loadingText = "Đang trở về...";
            var p = PlayerController.Instance;
            Scene leaving = biScene;

            // bật lại thế giới ngay (đồng bộ) để các hệ thống gọi Leave xong có thể đặt người chơi luôn
            if (SceneRoute.HasWorld) SceneManager.SetActiveScene(SceneRoute.World);
            foreach (var go in hidden) if (go != null) go.SetActive(true);
            hidden.Clear();
            walkable.Clear(); root = null; exitPortal = null; config = null;

            if (p != null && teleportBack)
            {
                Vector3 exit = PortalExit;
                p.transform.position = exit;
                if (p.Pet != null) p.Pet.transform.position = Ground.Snap(exit + Vector3.right * 2f);
            }
            if (completed && p != null) GiveRewards(p);
            StartCoroutine(UnloadRoutine(leaving));
        }

        IEnumerator UnloadRoutine(Scene leaving)
        {
            if (leaving.IsValid() && leaving.isLoaded)
            {
                var op = SceneManager.UnloadSceneAsync(leaving);
                while (op != null && !op.isDone) yield return null;
            }
            yield return Fade(0f, 0.4f);
            Busy = false;
        }

        void GiveRewards(PlayerController p)
        {
            var prog = p.Progression;
            long stone = 300L * (1 + prog.tierIndex / 3);
            p.Inventory.AddLinhThach(stone);
            prog.AddExp(prog.ExpRequired * 0.15);
            if (Random.value < 0.3f) p.Inventory.Add(GameDatabase.Instance.GetItem("truc_co_dan"), 1);
            if (Random.value < 0.5f) p.Inventory.Add(GameDatabase.Instance.GetItem("kiem_linh"), 1);
            GameManager.Instance.AddKarma(3f, 0f);
            if (Random.value < 0.25f) p.Inventory.Add(GameDatabase.Instance.GetItem(Random.value < 0.5f ? "bi_tich_loi_de" : "bi_tich_thien_dia"), 1);
            if (Random.value < 0.6f) p.Inventory.Add(GameDatabase.Instance.GetItem("ngoc_kim"), 1);
            EventBus.RaiseBiCanhCleared();
            EventBus.Log(string.Format("<color=#ffd24a>Hoàn thành Bí Cảnh! +{0} linh thạch, +15% tu vi.</color>", stone));
        }
    }
}
