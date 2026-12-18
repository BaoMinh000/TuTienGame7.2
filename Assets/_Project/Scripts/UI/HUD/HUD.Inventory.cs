using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace TuTien
{
    public partial class HUD
    {
        // ---------- Hành trang ----------
        static readonly EquipSlot[] LeftSlots = { EquipSlot.Dau, EquipSlot.Ao, EquipSlot.AoChoang, EquipSlot.Quan, EquipSlot.Giay, EquipSlot.BaLo };
        static readonly EquipSlot[] RightSlots = { EquipSlot.VuKhi, EquipSlot.TayTrai, EquipSlot.Nhan1, EquipSlot.Nhan2, EquipSlot.Ngoc };
        static string SlotName(EquipSlot e)
        {
            switch (e)
            {
                case EquipSlot.Dau: return "Đầu"; case EquipSlot.Ao: return "Áo"; case EquipSlot.Quan: return "Quần"; case EquipSlot.VuKhi: return "Vũ khí";
                case EquipSlot.AoChoang: return "Choàng"; case EquipSlot.BaLo: return "Ba lô"; case EquipSlot.TayTrai: return "Tay trái";
                case EquipSlot.Nhan1: return "Nhẫn 1"; case EquipSlot.Nhan2: return "Nhẫn 2"; case EquipSlot.Ngoc: return "Ngọc"; default: return "Giày";
            }
        }

        static string RarityColor(DoHiem r)
        {
            switch (r) { case DoHiem.Uncommon: return "#6f6"; case DoHiem.Rare: return "#6af"; case DoHiem.Epic: return "#c8f"; case DoHiem.Legendary: return "#fc4"; default: return "#ccc"; }
        }

        void DrawInventory(PlayerController pl)
        {
            var inv = pl.Inventory; var db = GameDatabase.Instance;
            Rect w = new Rect(vw / 2 - 400, 50, 800, 620);
            GUI.Box(w, "", box);
            GUI.Label(new Rect(w.x + 12, w.y + 6, 300, 30), "HÀNH TRANG", title);
            if (GUI.Button(new Rect(w.xMax - 90, w.y + 6, 80, 30), "[X] Đóng", btn)) panel = Panel.None;

            // Trái: trang bị
            float lx = w.x + 14, ly = w.y + 50;
            GUI.Label(new Rect(lx, ly, 330, 24), "TRANG BỊ & THÔNG SỐ", title);
            for (int i = 0; i < LeftSlots.Length; i++) EquipButton(inv, db, LeftSlots[i], new Rect(lx, ly + 32 + i * 48, 72, 45));
            for (int i = 0; i < RightSlots.Length; i++) EquipButton(inv, db, RightSlots[i], new Rect(lx + 250, ly + 32 + i * 48, 72, 45));
            GUI.Label(new Rect(lx + 80, ly + 90, 160, 80), "<b>" + pl.Combat.displayName + "</b>\nCảnh giới\n<color=#ffd24a>" + pl.Progression.Current.TenDayDu + "</color>", center);
            var st = pl.Combat.Stats;
            string stats = string.Format("Công: {0:0}   Thủ: {1:0}\nTốc: {2:0}   Bạo: {3:0}%\nMay mắn: {4:0}   Né tránh: {5:0}%\nHP tối đa: {6:0}   Linh lực: {7:0}\nBạo thương: {8:0}%  Kháng kiếp: {9:0}%",
                st.Value(StatType.Cong), st.Value(StatType.Thu), st.Value(StatType.Toc), st.Value(StatType.CritRate) * 100f,
                st.Value(StatType.MayMan), st.Value(StatType.NeTranh) * 100f, st.Value(StatType.MaxHP), st.Value(StatType.MaxLinhLuc),
                st.Value(StatType.CritDamage) * 100f, st.Value(StatType.KhangThienKiep) * 100f);
            GUI.Box(new Rect(lx, ly + 325, 330, 130), "", box);
            GUI.Label(new Rect(lx + 8, ly + 328, 316, 125), "<b>THÔNG SỐ CHI TIẾT</b>\n" + stats, small);

            if (GUI.Button(new Rect(lx, ly + 462, 330, 36), "Xem chi tiết chỉ số »", btn)) { panel = Panel.Stats; statScroll = Vector2.zero; }
            if (GUI.Button(new Rect(lx, ly + 504, 330, 36), "Đổi nhân vật / giới tính", btn)) OpenCreator();

            // Phải: túi đồ
            float rx = w.x + 370, ry = w.y + 50;
            GUI.Label(new Rect(rx, ry, 300, 24), "TÚI ĐỒ", title);
            string[] tabs = { "Tất cả", "Đan Dược", "Pháp Bảo" };
            for (int i = 0; i < 3; i++) if (GUI.Toggle(new Rect(rx + i * 100, ry + 28, 96, 28), tab == i, tabs[i], btn)) tab = i;
            int col = 0, row = 0;
            for (int i = 0; i < inv.slots.Count; i++)
            {
                var sl = inv.slots[i]; var it = sl.Item;
                bool pass = tab == 0 || (it != null && (tab == 1 ? it.type == ItemType.Pill : it.type != ItemType.Pill && it.type != ItemType.Material));
                if (!pass && !(tab == 0)) continue;
                var r = new Rect(rx + col * 52, ry + 64 + row * 52, 48, 48);
                var icon = ItemIcons.Get(it);
                string txt = it == null ? "" : icon != null ? (sl.count > 1 ? "\n<size=11>x" + sl.count + "</size>" : "") : "<color=" + RarityColor(it.doHiem) + ">" + (it.tenItem.Length > 7 ? it.tenItem.Substring(0, 7) : it.tenItem) + "</color>" + (sl.count > 1 ? "\nx" + sl.count : "");
                bool sel = selectedSlot == i;
                bool on = GUI.Toggle(r, sel, txt, btn);
                if (icon != null) DrawIcon(r, icon, it);
                if (on) selectedSlot = i; else if (sel) selectedSlot = -1;
                col++; if (col >= 8) { col = 0; row++; if (row >= 5) break; }
            }
            GUI.Label(new Rect(rx, ry + 330, 200, 24), "Linh thạch: <color=#ffd24a>" + inv.linhThach + "</color>", label);
            if (GUI.Button(new Rect(rx + 340, ry + 326, 70, 28), "Sắp xếp", btn)) { inv.SortSlots(); selectedSlot = -1; }

            // Mô tả
            GUI.Box(new Rect(rx, ry + 360, 420, 190), "", box);
            if (selectedSlot >= 0 && selectedSlot < inv.slots.Count && !inv.slots[selectedSlot].IsEmpty)
            {
                int idx = selectedSlot;
                var inst = inv.slots[idx]; var it = inst.Item;
                var sb = new StringBuilder();
                sb.AppendLine("<b><color=" + RarityColor(it.doHiem) + ">" + it.tenItem + "</color></b> (" + it.doHiem + ")");
                sb.AppendLine(it.moTa);
                foreach (var b2 in it.bonuses) sb.AppendLine(ItemRoller.StatText(b2));
                foreach (var b2 in inst.affixes) sb.AppendLine("<color=#8cf>" + ItemRoller.StatText(b2) + "</color>");
                if (inst.socketCap > 0) sb.AppendLine("Ổ khảm: " + inst.sockets.Count + "/" + inst.socketCap);
                if (it.hoiHP > 0) sb.AppendLine("Hồi " + it.hoiHP + " sinh lực");
                if (it.expThuong > 0) sb.AppendLine("+" + it.expThuong + " tu vi");
                if (it.bonusDotPha > 0) sb.AppendLine("+" + (it.bonusDotPha * 100) + "% đột phá lần tới");
                if (it.danDoc > 0) sb.AppendLine("<color=#fa8>+" + it.danDoc + " đan độc</color>");
                if (it.giaiDoc > 0) sb.AppendLine("<color=#8f8>-" + it.giaiDoc + " đan độc</color>");
                long unit = ItemRoller.PriceOf(inst);
                sb.AppendLine("Giá bán: " + unit);
                GUI.Label(new Rect(rx + 8, ry + 364, 404, 118), sb.ToString(), small);
                if (it.IsSocketGem)
                {
                    GUI.Label(new Rect(rx + 8, ry + 482, 70, 22), "Khảm vào:", small);
                    float gx = rx + 78;
                    foreach (var es in LeftSlots) gx = SocketButton(inv, es, idx, gx, ry + 482);
                    foreach (var es in RightSlots) gx = SocketButton(inv, es, idx, gx, ry + 482);
                }
                bool usable = it.IsEquipment || it.IsUsable || it.IsBook;
                bool changed = false;
                if (it.slot == EquipSlot.VuKhi && GUI.Button(new Rect(rx + 314, ry + 514, 96, 30), "TAY TRÁI", btn)) { inv.Equip(idx, EquipSlot.TayTrai); changed = true; }
                if (usable && GUI.Button(new Rect(rx + 10, ry + 514, 100, 30), it.IsEquipment ? "TRANG BỊ" : (it.IsBook ? "LĨNH NGỘ" : "DÙNG"), btn)) { inv.Use(idx); changed = true; }
                if (GUI.Button(new Rect(rx + 118, ry + 514, 90, 30), "BÁN", btn)) { inv.AddLinhThach(unit * inst.count); inv.RemoveAt(idx, inst.count); changed = true; }
                if (GUI.Button(new Rect(rx + 216, ry + 514, 90, 30), "VỨT", btn)) { inv.RemoveAt(idx, inst.count); changed = true; }
                if (changed) selectedSlot = -1;
            }
            else GUI.Label(new Rect(rx + 8, ry + 364, 404, 40), "Chọn một vật phẩm để xem mô tả.", small);
        }

        float SocketButton(Inventory inv, EquipSlot es, int gemIdx, float x, float y)
        {
            InventorySlot inst;
            if (!inv.equipped.TryGetValue(es, out inst) || inst.FreeSockets <= 0) return x;
            float right = vw / 2 + 390;
            if (x + 44 > right) { x = right - 332; y -= 26; }
            if (GUI.Button(new Rect(x, y, 42, 24), SlotName(es), btn)) { inv.Socket(es, gemIdx); selectedSlot = -1; }
            return x + 44;
        }

        void EquipButton(Inventory inv, GameDatabase db, EquipSlot slot, Rect r)
        {
            InventorySlot inst; inv.equipped.TryGetValue(slot, out inst);
            var it = inst != null ? inst.Item : null;
            var icon = ItemIcons.Get(it);
            string txt = icon != null ? "" : it != null
                ? "<color=" + RarityColor(it.doHiem) + ">" + it.tenItem + "</color>" + (inst.socketCap > 0 ? "\n<size=11>◇ " + inst.sockets.Count + "/" + inst.socketCap + "</size>" : "") + (inst.affixes.Count > 0 ? " +" + inst.affixes.Count : "")
                : "<color=#777>" + SlotName(slot) + "</color>";
            bool clicked = GUI.Button(r, txt, btn);
            if (icon != null) DrawIcon(r, icon, it);
            if (clicked && it != null) inv.Unequip(slot);
        }

        /// <summary>Vẽ icon + vạch màu theo độ hiếm.</summary>
        void DrawIcon(Rect r, Texture2D icon, ItemData it)
        {
            GUI.DrawTexture(new Rect(r.x + 3, r.y + 3, r.width - 6, r.height - 8), icon, ScaleMode.ScaleToFit);
            var old = GUI.color;
            GUI.color = ItemIcons.RarityColor(it.doHiem);
            GUI.DrawTexture(new Rect(r.x + 4, r.yMax - 5, r.width - 8, 3), Texture2D.whiteTexture);
            GUI.color = old;
        }
    }
}
