using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace TuTien
{
    public partial class HUD
    {
        // ---------- Môn phái ----------
        void DrawSect(PlayerController pl)
        {
            var sm = SectManager.Instance;
            Rect w = new Rect(vw / 2 - 330, 60, 660, 560);
            GUI.Box(w, "", box);
            GUI.Label(new Rect(w.x + 12, w.y + 6, 400, 30), "QUẢN LÝ MÔN PHÁI", title);
            if (GUI.Button(new Rect(w.xMax - 90, w.y + 6, 80, 30), "[X] Đóng", btn)) panel = Panel.None;
            float y = w.y + 46;
            if (!sm.hasSect)
            {
                string reason; bool can = sm.CanFound(out reason);
                GUI.Label(new Rect(w.x + 16, y, 620, 60), "Ngươi chưa có môn phái. Lập phái cần đạt Luyện Khí tầng " + (SectManager.FoundTierRequired + 1) + " và " + SectManager.FoundCost + " linh thạch.\n" + (can ? "<color=#8f8>Đủ điều kiện!</color>" : "<color=#f88>" + reason + "</color>"), label);
                sectInput = GUI.TextField(new Rect(w.x + 16, y + 80, 300, 32), sectInput, 24);
                if (GUI.Button(new Rect(w.x + 330, y + 80, 140, 32), "Lập môn phái", btn)) sm.Found(sectInput);
                return;
            }
            GUI.Label(new Rect(w.x + 16, y, 620, 26), "<b>" + sm.sectName + "</b> · Đệ tử: " + sm.members.Count + " · Bonus tu vi đệ tử: +" + Mathf.RoundToInt(sm.MemberExpBonus * 100f) + "%", label);
            y += 34;
            GUI.Label(new Rect(w.x + 16, y, 300, 24), "CÔNG TRÌNH", title); y += 30;
            foreach (BuildingType t in Enum.GetValues(typeof(BuildingType)))
            {
                GUI.Label(new Rect(w.x + 16, y, 400, 28), SectManager.BuildingName(t) + " — cấp " + sm.LevelOf(t), label);
                if (GUI.Button(new Rect(w.x + 440, y - 2, 200, 28), "Nâng cấp (" + sm.BuildCost(t) + ")", btn)) sm.Build(t);
                y += 32;
            }
            y += 6;
            GUI.Label(new Rect(w.x + 16, y, 300, 24), "ĐỆ TỬ", title); y += 30;
            scroll = GUI.BeginScrollView(new Rect(w.x + 10, y, 640, w.yMax - y - 10), scroll, new Rect(0, 0, 620, Mathf.Max(100, sm.members.Count * 30)));
            for (int i = 0; i < sm.members.Count; i++)
            {
                var m = sm.members[i]; if (m == null) continue;
                GUI.Label(new Rect(6, i * 30, 620, 28), m.npcName + " · " + m.Progression.Current.TenDayDu + " · Tư chất " + m.disciple.talent + " · May mắn " + m.disciple.luck + " · Trung thành " + m.disciple.loyalty + " · " + string.Join(", ", m.disciple.traits.ToArray()), small);
            }
            GUI.EndScrollView();
        }

        // ---------- Xếp hạng ----------
        void DrawRanking()
        {
            Rect w = new Rect(vw / 2 - 330, 60, 660, 560);
            GUI.Box(w, "", box);
            GUI.Label(new Rect(w.x + 12, w.y + 6, 400, 30), "BẢNG XẾP HẠNG MÔN PHÁI", title);
            if (GUI.Button(new Rect(w.xMax - 90, w.y + 6, 80, 30), "[X] Đóng", btn)) panel = Panel.None;
            var rank = FactionManager.Instance.Ranking(); float y = w.y + 46; int i = 1;
            foreach (var f in rank)
            {
                float st = FactionManager.Instance.GetStanding(f.Id);
                string col = st > 20 ? "#8f8" : st < -20 ? "#f88" : "#ddd";
                GUI.Label(new Rect(w.x + 16, y, 640, 26), string.Format("#{0} <b>{1}</b> · Sức mạnh {2:0} · Đệ tử {3} · Quỹ {4} · Thiện cảm với ngươi: <color={5}>{6:0}</color>", i++, f.Name, f.power, f.members.Count, f.funds, col, st), label);
                y += 28;
                if (f.data.congPhapTranPhai != null && f.data.congPhapTranPhai != "") { GUI.Label(new Rect(w.x + 36, y - 4, 600, 22), "Công pháp trấn phái: " + f.data.congPhapTranPhai, small); y += 20; }
            }
            y += 10; GUI.Label(new Rect(w.x + 16, y, 400, 24), "TIN TỨC", title); y += 28;
            var news = FactionManager.Instance.newsFeed;
            var sb = new StringBuilder();
            for (int k = Mathf.Max(0, news.Count - 8); k < news.Count; k++) sb.AppendLine(news[k]);
            GUI.Label(new Rect(w.x + 16, y, 630, w.yMax - y - 8), sb.Length > 0 ? sb.ToString() : "Chưa có biến cố nào.", small);
        }

        // ---------- Đối thoại ----------
        void DrawTalk(PlayerController pl)
        {
            if (talkNpc == null || !talkNpc.Combat.IsAlive) { panel = Panel.None; return; }
            var n = talkNpc; var inv = pl.Inventory;
            Rect w = new Rect(vw / 2 - 260, 90, 520, 480);
            GUI.Box(w, "", box);
            GUI.Label(new Rect(w.x + 12, w.y + 6, 400, 30), n.npcName, title);
            if (GUI.Button(new Rect(w.xMax - 90, w.y + 6, 80, 30), "[X] Đóng", btn)) panel = Panel.None;
            var f = FactionManager.Instance.Get(n.factionId);
            float aff = n.AffinityToPlayer;
            GUI.Label(new Rect(w.x + 16, w.y + 44, 490, 80), n.Progression.Current.TenDayDu + " · " + (f != null ? f.Name : "Tán tu") + "\nThiện cảm: <color=" + (aff > 20 ? "#8f8" : aff < -20 ? "#f88" : "#ddd") + ">" + aff.ToString("0") + "</color> · Tính cách: " + string.Join(", ", n.disciple.traits.ToArray()), label);
            GUI.Label(new Rect(w.x + 16, w.y + 120, 490, 60), "\"" + talkMsg + "\"", label);
            float y = w.y + 190;
            if (GUI.Button(new Rect(w.x + 16, y, 240, 34), "Tặng 50 linh thạch", btn))
            {
                if (inv.SpendLinhThach(50)) { n.memory.Remember(NPCController.PlayerId, MemoryType.Gift, 12f); talkMsg = "Đa tạ đạo hữu!"; GameManager.Instance.AddKarma(0.5f, 0); }
                else talkMsg = "(Ngươi không đủ linh thạch.)";
            }
            if (GUI.Button(new Rect(w.x + 264, y, 240, 34), "Tặng Linh Thảo", btn))
            {
                if (inv.Remove("linh_thao", 1)) { n.memory.Remember(NPCController.PlayerId, MemoryType.Gift, 8f); talkMsg = "Linh thảo tốt, cảm ơn ngươi."; }
                else talkMsg = "(Ngươi không có Linh Thảo.)";
            }
            y += 42;
            long price = (long)(40 * Mathf.Clamp(1f - aff / 200f, 0.6f, 1.6f));
            if (GUI.Button(new Rect(w.x + 16, y, 240, 34), "Mua Hồi Huyết Đan (" + price + ")", btn))
            {
                if (aff <= -40f) talkMsg = "Ta không bán cho ngươi!";
                else if (inv.SpendLinhThach(price)) { inv.Add(GameDatabase.Instance.GetItem("hoi_huyet_dan"), 1); n.memory.Remember(NPCController.PlayerId, MemoryType.Trade, 2f); talkMsg = "Giao dịch vui vẻ."; }
                else talkMsg = "Không đủ linh thạch.";
            }
            if (GUI.Button(new Rect(w.x + 264, y, 240, 34), "Mời vào môn phái", btn))
            {
                string reason; if (SectManager.Instance.Recruit(n, out reason)) talkMsg = "Ta nguyện theo đạo hữu!"; else talkMsg = reason;
            }
            y += 42;
            if (GUI.Button(new Rect(w.x + 16, y, 240, 34), "Giao đấu (khiêu chiến)", btn))
            {
                n.hostileToPlayer = true; n.target = pl.Combat; panel = Panel.None;
                EventBus.Log(n.npcName + " chấp nhận giao đấu!");
            }
            if (GUI.Button(new Rect(w.x + 264, y, 240, 34), "Tán gẫu (nghe tin đồn)", btn))
            {
                var news = FactionManager.Instance.newsFeed;
                talkMsg = news.Count > 0 ? news[news.Count - 1] : "Dạo này thiên hạ khá yên ổn.";
                n.memory.Remember(NPCController.PlayerId, MemoryType.Talked, 1f);
            }
            y += 42;
            if (GUI.Button(new Rect(w.x + 16, y, 240, 34), "Nhận nhiệm vụ", btn)) { string qmsg; QuestManager.Instance.Offer(n, out qmsg); talkMsg = qmsg; }
            if (GUI.Button(new Rect(w.x + 264, y, 240, 34), "Cửa hàng", btn)) { shopNpc = n; n.EnsureShop(TimeManager.Instance.Day); shopMsg = ""; panel = Panel.Shop; }
            y += 42;
            var teach = TeachableBy(n, pl);
            if (teach != null && GUI.Button(new Rect(w.x + 16, y, 488, 34), "Học " + teach.tenCongPhap + " (" + teach.giaHoc + " linh thạch)", btn))
            {
                if (FactionManager.Instance.GetStanding(n.factionId) < 30f && aff < 30f) talkMsg = "Ngươi chưa đủ thân tín để ta truyền công pháp (cần thiện cảm 30).";
                else if (pl.Progression.tierIndex < teach.minTier) talkMsg = "Cảnh giới của ngươi còn quá thấp (cần tầng " + (teach.minTier + 1) + ").";
                else if (!inv.SpendLinhThach(teach.giaHoc)) talkMsg = "Không đủ linh thạch.";
                else { pl.CongPhap.Learn(teach.id); talkMsg = "Hãy tu luyện cho tốt, đừng làm nhục môn phái."; }
            }
            y += 42;
            GUI.Label(new Rect(w.x + 16, y, 490, 60), "<color=#999>NPC ghi nhớ hành động của ngươi và chia sẻ tin đồn với nhau. Cứu người, tặng quà sẽ được nhớ ơn; giết người sẽ bị truy sát.</color>", small);
        }

        CongPhapData TeachableBy(NPCController n, PlayerController pl)
        {
            if (string.IsNullOrEmpty(n.factionId)) return null;
            foreach (var cp in GameDatabase.Instance.congPhap)
                if (cp.factionId == n.factionId && !pl.CongPhap.Has(cp.id)) return cp;
            return null;
        }

        void DrawQuest(PlayerController pl)
        {
            Rect w; PanelFrame("NHIỆM VỤ (J)", out w);
            var qm = QuestManager.Instance; float y = w.y + 46;
            if (qm.active.Count == 0) GUI.Label(new Rect(w.x + 16, y, 620, 60), "Chưa có nhiệm vụ. Hãy nói chuyện (G) với tu sĩ gần đó và chọn «Nhận nhiệm vụ».", label);
            foreach (var q in new List<QuestData>(qm.active))
            {
                int prog = qm.ProgressOf(q); bool done = qm.IsComplete(q);
                GUI.Box(new Rect(w.x + 10, y, 640, 90), "", box);
                string rw = "+" + q.rewardLinhThach + " linh thạch, +" + Mathf.RoundToInt(q.rewardExp) + " tu vi" + (string.IsNullOrEmpty(q.rewardItemId) ? "" : ", vật phẩm") + (string.IsNullOrEmpty(q.rewardCongPhapId) ? "" : ", <color=#ffd24a>công pháp</color>");
                GUI.Label(new Rect(w.x + 16, y + 2, 500, 86), "<b>" + q.title + "</b> (từ " + q.giverName + ")\n" + q.desc + "\nTiến độ: <color=" + (done ? "#8f8" : "#ddd") + ">" + prog + "/" + q.amount + "</color>\nThưởng: " + rw, small);
                if (GUI.Button(new Rect(w.x + 530, y + 10, 110, 32), done ? "Nhận thưởng" : "Chưa xong", btn) && done) qm.Claim(q);
                if (GUI.Button(new Rect(w.x + 530, y + 48, 110, 28), "Bỏ", btn)) qm.Abandon(q);
                y += 96;
            }
        }

        void DrawTerritory(PlayerController pl)
        {
            Rect w; PanelFrame("LÃNH THỔ (L)", out w);
            var tm = TerritoryManager.Instance; float y = w.y + 46;
            GUI.Label(new Rect(w.x + 16, y - 6, 630, 48), "Các môn phái tranh giành địa bàn. Có môn phái và ≥3 đệ tử, đứng trong vùng đối phương rồi bấm Công thành (" + TerritoryManager.SiegeCost + " linh thạch). Địa bàn của ngươi cho thu nhập mỗi ngày.", small);
            y += 50;
            foreach (var r in GameDatabase.Instance.regions)
            {
                string oid = tm.OwnerOf(r.id);
                bool mine = oid == "player_sect";
                GUI.Box(new Rect(w.x + 10, y, 640, 54), "", box);
                GUI.Label(new Rect(w.x + 16, y + 2, 500, 50), "<b>" + r.tenVung + "</b> · " + r.canhGioiDeNghi + " · linh khí x" + r.linhKhiMultiplier.ToString("0.0") + "\nChủ: <color=" + (mine ? "#ffd24a" : "#ddd") + ">" + tm.OwnerName(r.id) + "</color>", small);
                string reason; bool can = tm.CanSiege(r.id, out reason);
                if (!mine && !string.IsNullOrEmpty(oid))
                {
                    if (GUI.Button(new Rect(w.x + 520, y + 10, 120, 32), "Công thành", btn)) tm.StartSiege(r.id);
                    if (!can) GUI.Label(new Rect(w.x + 340, y + 30, 180, 22), "<color=#f99>" + reason + "</color>", small);
                }
                y += 58;
            }
        }

        void DrawShop(PlayerController pl)
        {
            if (shopNpc == null || !shopNpc.Combat.IsAlive) { panel = Panel.None; return; }
            Rect w; PanelFrame("CỬA HÀNG — " + shopNpc.npcName, out w);
            float y = w.y + 46;
            GUI.Label(new Rect(w.x + 16, y - 6, 630, 24), "Linh thạch của ngươi: <color=#ffd24a>" + pl.Inventory.linhThach + "</color>   " + shopMsg, small);
            y += 26;
            foreach (var e in shopNpc.shop)
            {
                var it = e.slot.Item; if (it == null) continue;
                GUI.Box(new Rect(w.x + 10, y, 640, 78), "", box);
                var sb = new StringBuilder();
                sb.AppendLine("<b><color=" + RarityColor(it.doHiem) + ">" + it.tenItem + "</color></b>" + (e.slot.count > 1 ? " x" + e.slot.count : "") + " — " + it.moTa);
                foreach (var b2 in it.bonuses) sb.Append(ItemRoller.StatText(b2) + "  ");
                foreach (var b2 in e.slot.affixes) sb.Append("<color=#8cf>" + ItemRoller.StatText(b2) + "</color>  ");
                if (e.slot.socketCap > 0) sb.Append("◇ x" + e.slot.socketCap);
                GUI.Label(new Rect(w.x + 16, y + 2, 520, 74), sb.ToString(), small);
                if (e.sold) GUI.Label(new Rect(w.x + 540, y + 24, 100, 28), "<color=#888>Đã bán</color>", small);
                else if (GUI.Button(new Rect(w.x + 540, y + 20, 100, 36), "Mua " + e.price, btn)) { string m; shopNpc.Buy(e, pl.Inventory, out m); shopMsg = m; }
                y += 82;
            }
            if (GUI.Button(new Rect(w.x + 16, w.yMax - 44, 160, 32), "« Quay lại", btn)) { talkNpc = shopNpc; panel = Panel.Talk; }
        }
    }
}
