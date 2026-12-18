using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace TuTien
{
    public partial class HUD
    {
        static void Bar(Rect r, float frac, Color c)
        {
            var old = GUI.color;
            GUI.color = new Color(0, 0, 0, 0.6f); GUI.DrawTexture(r, Texture2D.whiteTexture);
            GUI.color = c; GUI.DrawTexture(new Rect(r.x, r.y, r.width * Mathf.Clamp01(frac), r.height), Texture2D.whiteTexture);
            GUI.color = old;
        }

        void DrawStatus(PlayerController pl)
        {
            var prog = pl.Progression; var h = pl.Combat.Health;
            var region = RegionManager.Instance.RegionAt(pl.transform.position);
            GUI.Box(new Rect(8, 8, 330, 196), "", box);
            string lc = pl.Combat.LinhCan.data != null ? pl.Combat.LinhCan.data.tenLinhCan : "?";
            GUI.Label(new Rect(16, 10, 320, 24), "<b>" + pl.Combat.displayName + "</b> · " + prog.Current.TenDayDu, label);
            GUI.Label(new Rect(16, 32, 320, 22), "<color=#9ad>" + lc + "</color> · " + (region != null ? region.tenVung : "Hoang dã") + " (linh khí x" + RegionManager.Instance.LinhKhiAt(pl.transform.position).ToString("0.0") + ")", small);
            Bar(new Rect(16, 58, 314, 16), h.CurrentHP / h.MaxHP, new Color(0.85f, 0.2f, 0.2f));
            GUI.Label(new Rect(16, 56, 314, 20), Mathf.CeilToInt(h.CurrentHP) + " / " + Mathf.CeilToInt(h.MaxHP), center);
            Bar(new Rect(16, 80, 314, 14), h.CurrentLinhLuc / h.MaxLinhLuc, new Color(0.25f, 0.5f, 0.95f));
            GUI.Label(new Rect(16, 76, 314, 20), Mathf.FloorToInt(h.CurrentLinhLuc) + " / " + Mathf.FloorToInt(h.MaxLinhLuc), center);
            double req = prog.ExpRequired;
            Bar(new Rect(16, 100, 314, 14), req > 0 ? (float)(prog.exp / req) : 1f, new Color(0.9f, 0.75f, 0.2f));
            GUI.Label(new Rect(16, 96, 314, 20), prog.Next == null ? "Đỉnh cảnh giới" : Mathf.FloorToInt((float)prog.exp) + " / " + (long)req + " tu vi", center);
            string st = prog.isCultivating ? "<color=#8f8>Đang tu luyện +" + prog.ExpPerSecond.ToString("0.0") + "/s</color>" : "Nhấn Tu luyện (C)";
            if (prog.tamMaTimer > 0) st += " <color=#f88>Tâm ma " + Mathf.CeilToInt(prog.tamMaTimer) + "s</color>";
            GUI.Label(new Rect(16, 118, 320, 22), st, small);
            if (prog.CanBreakthrough) GUI.Label(new Rect(16, 138, 320, 22), "<color=#ffd24a>Có thể đột phá! Tỷ lệ " + Mathf.RoundToInt(prog.SuccessChance * 100f) + "%" + (prog.IsMajorBreakthrough ? " + Thiên kiếp" : "") + "</color>", small);
            var gs = GameManager.Instance.state;
            GUI.Label(new Rect(16, 158, 320, 22), "Công đức " + gs.congDuc.ToString("0") + " · Nghiệp lực " + gs.nghiepLuc.ToString("0") + " · Luân hồi " + gs.luanHoiCount, small);

            GUI.Label(new Rect(16, 178, 320, 22), "Đan độc: <color=" + (prog.danDoc > 70 ? "#f88" : "#ddd") + ">" + Mathf.RoundToInt(prog.danDoc) + "</color>/100 · Công pháp: " + (pl.CongPhap.Active != null ? pl.CongPhap.Active.tenCongPhap : "-"), small);
            if (pl.Pet != null)
                GUI.Label(new Rect(8, 224, 330, 24), "Linh thú: <b>" + pl.Pet.DisplayName + "</b> Lv" + pl.Pet.level + " · vui " + Mathf.RoundToInt(pl.Pet.happiness) + (pl.Pet.EffMult < 1f ? " <color=#f88>(đói)</color>" : ""), small);
            var t = pl.CurrentTarget;
            if (t != null && t.IsAlive)
            {
                GUI.Box(new Rect(vw / 2 - 150, 8, 300, 46), "", box);
                GUI.Label(new Rect(vw / 2 - 144, 8, 290, 22), t.displayName + " [" + t.Element + "]", center);
                Bar(new Rect(vw / 2 - 140, 32, 280, 14), t.Health.CurrentHP / t.Health.MaxHP, new Color(0.9f, 0.3f, 0.3f));
            }
            if (BiCanhSystem.Instance.Active)
                GUI.Label(new Rect(vw / 2 - 200, 60, 400, 26), "<color=#c8a0ff>Bí Cảnh · còn " + Mathf.CeilToInt(BiCanhSystem.Instance.TimeLeft) + "s · " + (BiCanhSystem.Instance.BossDead ? "Boss đã hạ — tìm cổng xanh" : "Hạ Boss ở phòng cuối") + "</color>", center);
            GUI.Label(new Rect(16, 204, 330, 22), "Ngày " + TimeManager.Instance.Day + " · " + TimeManager.Instance.Hour.ToString("0") + "h · Linh thạch " + pl.Inventory.linhThach, small);
        }

        void DrawTopBar()
        {
            float x = vw / 2 + 170; float y = 8; float w = 74, h = 34;
            if (HudButton(new Rect(x, y, w, h), "Túi đồ")) Toggle(Panel.Inventory);
            if (HudButton(new Rect(x + w + 4, y, w, h), "Môn phái")) Toggle(Panel.Sect);
            if (HudButton(new Rect(x + (w + 4) * 2, y, w, h), "Xếp hạng")) Toggle(Panel.Ranking);
            if (HudButton(new Rect(x + (w + 4) * 3, y, w, h), "Bản đồ")) Toggle(Panel.Map);
            if (HudButton(new Rect(x, y + 38, w, h), "Công pháp")) Toggle(Panel.CongPhap);
            if (HudButton(new Rect(x + w + 4, y + 38, w, h), "Nhiệm vụ")) Toggle(Panel.Quest);
            if (HudButton(new Rect(x + (w + 4) * 2, y + 38, w, h), "Lãnh thổ")) Toggle(Panel.Territory);
            if (HudButton(new Rect(x - (w + 4), y, w, h), "Camera")) ThirdPersonCamera.Instance.ToggleMode();
            if (HudButton(new Rect(8, vh - 40, 56, 32), "Lưu")) SaveSystem.Save();
            if (HudButton(new Rect(68, vh - 40, 56, 32), "Tải")) SaveSystem.Load();
        }

        void DrawLog()
        {
            var lines = EventBus.LogLines; int n = Mathf.Min(6, lines.Count);
            var sb = new StringBuilder();
            for (int i = lines.Count - n; i < lines.Count; i++) sb.AppendLine(lines[i]);
            GUI.Label(new Rect(8, vh - 245, 420, 130), sb.ToString(), small);
        }

        void DrawControls(PlayerController pl)
        {
            // joystick
            var old = GUI.color;
            GUI.color = new Color(1, 1, 1, 0.25f);
            GUI.DrawTexture(new Rect(stickCenter.x - stickRadius, stickCenter.y - stickRadius, stickRadius * 2, stickRadius * 2), Texture2D.whiteTexture);
            GUI.color = new Color(1, 1, 1, 0.6f);
            GUI.DrawTexture(new Rect(stickCenter.x + stickKnob.x - 25, stickCenter.y + stickKnob.y - 25, 50, 50), Texture2D.whiteTexture);
            GUI.color = old;
            if (attackRect.width > 0) GUI.Box(attackRect, "Đánh", btn);
            foreach (var a in actions) GUI.Box(a.rect, a.dynamicLabel(), btn);
        }

        void DrawTribulation()
        {
            if (TamMaSystem.HasInstance && TamMaSystem.Instance.Active)
                GUI.Label(new Rect(vw / 2 - 250, 120, 500, 40), "<size=24><color=#b070ff>TÂM MA — còn " + Mathf.CeilToInt(TamMaSystem.Instance.TimeLeft) + "s</color></size>", center);
            if (TerritoryManager.HasInstance && TerritoryManager.Instance.SiegeActive)
                GUI.Label(new Rect(vw / 2 - 250, 150, 500, 30), "<color=#ff9966>Công thành: " + TerritoryManager.Instance.SiegeKills + "/" + TerritoryManager.Instance.SiegeNeeded + " · còn " + Mathf.CeilToInt(TerritoryManager.Instance.SiegeTimeLeft) + "s</color>", center);
            if (!ThienKiepSystem.HasInstance || !ThienKiepSystem.Instance.Active) return;
            GUI.Label(new Rect(vw / 2 - 250, 90, 500, 40), "<size=26><color=#ffd24a>THIÊN KIẾP  " + ThienKiepSystem.Instance.CurrentWave + "/" + ThienKiepSystem.Instance.TotalWaves + " — tránh vòng đỏ!</color></size>", center);
        }
    }
}
