using UnityEngine;

namespace TuTien
{
    /// <summary>Dịch chuyển nhanh tới tâm các vùng đã khám phá (đi bộ qua đảo mất gần 5 phút).</summary>
    public static class FastTravel
    {
        public const float Cooldown = 20f;
        static float readyAt;

        public static float CooldownLeft { get { return Mathf.Max(0f, readyAt - Time.time); } }

        public static bool IsUnlocked(RegionData r)
        {
            return r != null && MapSystem.HasInstance && MapSystem.Instance.IsExplored(r.center);
        }

        /// <summary>Có dịch chuyển được lúc này không; reason = lý do nếu không.</summary>
        public static bool CanUse(out string reason)
        {
            reason = null;
            var p = PlayerController.Instance;
            if (p == null || !p.Combat.IsAlive || GameManager.Instance.playerDead) { reason = "Không thể dịch chuyển lúc này."; return false; }
            if (BiCanhSystem.HasInstance && (BiCanhSystem.Instance.Active || BiCanhSystem.Instance.Busy)) { reason = "Không thể dịch chuyển trong Bí Cảnh."; return false; }
            if (p.Progression.tribulationActive) { reason = "Đang độ kiếp, không thể dịch chuyển."; return false; }
            if (CooldownLeft > 0f) { reason = "Chờ " + Mathf.CeilToInt(CooldownLeft) + "s nữa mới dịch chuyển được."; return false; }
            return true;
        }

        public static bool TryTravel(RegionData r)
        {
            string why;
            if (r == null) return false;
            if (!IsUnlocked(r)) { EventBus.Log("Chưa từng đặt chân tới " + r.tenVung + "."); return false; }
            if (!CanUse(out why)) { EventBus.Log(why); return false; }

            var p = PlayerController.Instance;
            Vector3 dest = IslandWorld.NearestLand(new Vector3(r.center.x, 0f, r.center.z));
            p.transform.position = dest;
            if (p.Pet != null) p.Pet.transform.position = Ground.Snap(dest + Vector3.right * 2f);
            p.Progression.isCultivating = false;
            readyAt = Time.time + Cooldown;
            if (MapSystem.HasInstance) MapSystem.Instance.Reveal(dest, MapSystem.Instance.revealRadius);
            EventBus.Log("<color=#66ccff>Dịch chuyển tới " + r.tenVung + ".</color>");
            return true;
        }
    }
}
