using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace TuTien
{
    public partial class HUD
    {
        void PanelFrame(string titleText, out Rect w)
        {
            w = new Rect(vw / 2 - 330, 60, 660, 580);
            GUI.Box(w, "", box);
            GUI.Label(new Rect(w.x + 12, w.y + 6, 450, 30), titleText, title);
            if (GUI.Button(new Rect(w.xMax - 90, w.y + 6, 80, 30), "[X] Đóng", btn)) panel = Panel.None;
        }

        void DrawCongPhap(PlayerController pl)
        {
            Rect w; PanelFrame("CÔNG PHÁP", out w);
            var cps = pl.CongPhap; float y = w.y + 46;
            GUI.Label(new Rect(w.x + 16, y - 6, 630, 24), "Công pháp vận hành tăng tốc tu luyện, chỉ số và cho thêm một kỹ năng. Học từ trưởng lão môn phái, bí tịch hoặc Bí Cảnh.", small);
            y += 30;
            foreach (var cp in GameDatabase.Instance.congPhap)
            {
                bool has = cps.Has(cp.id), active = cps.activeId == cp.id;
                GUI.Box(new Rect(w.x + 10, y, 640, 62), "", box);
                var sb = new StringBuilder();
                sb.Append("<b><color=" + RarityColor(cp.phamCap) + ">" + cp.tenCongPhap + "</color></b> · " + cp.element + " · tu luyện +" + Mathf.RoundToInt(cp.expBonus * 100f) + "%");
                if (!string.IsNullOrEmpty(cp.skillId)) { var sk = GameDatabase.Instance.GetSkill(cp.skillId); if (sk != null) sb.Append(" · kỹ năng: " + sk.tenSkill); }
                sb.Append("\n");
                foreach (var b2 in cp.bonuses) sb.Append(ItemRoller.StatText(b2) + "  ");
                sb.Append(has ? "" : "<color=#aaa>Yêu cầu tầng " + (cp.minTier + 1) + (cp.giaHoc > 0 ? " · học: " + cp.giaHoc + " linh thạch" : "") + "</color>");
                GUI.Label(new Rect(w.x + 16, y + 2, 500, 58), sb.ToString(), small);
                if (has && !active && GUI.Button(new Rect(w.x + 540, y + 14, 100, 32), "Vận hành", btn)) cps.Activate(cp.id);
                if (active) GUI.Label(new Rect(w.x + 540, y + 18, 100, 28), "<color=#8f8>Đang dùng</color>", small);
                if (!has) GUI.Label(new Rect(w.x + 540, y + 18, 100, 28), "<color=#888>Chưa học</color>", small);
                y += 66;
            }
        }

        void DrawEnding()
        {
            var old = GUI.color; GUI.color = new Color(0.05f, 0.04f, 0.1f, 0.88f); GUI.DrawTexture(new Rect(0, 0, vw, vh), Texture2D.whiteTexture); GUI.color = old;
            var gs = GameManager.Instance.state;
            GUI.Label(new Rect(vw / 2 - 300, vh / 2 - 150, 600, 220), "<size=36><color=#ffe680>PHI THĂNG THÀNH CÔNG</color></size>\n\nThiên kiếp cuối cùng đã qua, ngươi bước vào tiên giới.\nSố lần phi thăng: " + gs.phiThang + " · Đạo Vận: " + gs.daoVan + "\n\nTái sinh vào kiếp mới (New Game+) với Đạo Vận tăng thêm 50.", center);
            if (GUI.Button(new Rect(vw / 2 - 120, vh / 2 + 90, 240, 44), "TÁI SINH (NEW GAME+)", btn)) GameManager.Instance.RestartAfterAscend();
        }

        void DrawDeath()
        {
            var old = GUI.color; GUI.color = new Color(0, 0, 0, 0.7f); GUI.DrawTexture(new Rect(0, 0, vw, vh), Texture2D.whiteTexture); GUI.color = old;
            var gs = GameManager.Instance.state;
            GUI.Label(new Rect(vw / 2 - 250, vh / 2 - 110, 500, 150), "<size=34><color=#ff6666>THÂN TỬ ĐẠO TIÊU</color></size>\n\nLuân hồi giữ lại 15% tu vi và cộng Đạo Vận.\nĐạo Vận hiện có: " + gs.daoVan + " · Luân hồi: " + gs.luanHoiCount, center);
            if (GUI.Button(new Rect(vw / 2 - 100, vh / 2 + 50, 200, 44), "LUÂN HỒI", btn)) GameManager.Instance.Reincarnate();
        }
    }
}
