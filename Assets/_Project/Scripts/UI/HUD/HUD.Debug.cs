using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace TuTien
{
    public partial class HUD
    {
        // ---------- Debug ----------
        string debugSearch = "";
        int debugFilter;
        Vector2 debugScroll;
        static readonly string[] debugFilters = { "Tất cả", "Trang bị", "Đan", "Ngọc", "Bí tịch", "Khác" };

        void DrawDebug(PlayerController pl)
        {
            Rect w; PanelFrame("DEBUG (F1)", out w);
            var inv = pl.Inventory;

            // Cột trái: các nút chức năng
            float x = w.x + 12, y = w.y + 46;
            if (GUI.Button(new Rect(x, y, 180, 32), "+1000 tu vi", btn)) pl.Progression.AddExp(1000); y += 38;
            if (GUI.Button(new Rect(x, y, 180, 32), "Đầy tu vi", btn)) pl.Progression.AddExp(pl.Progression.ExpRequired); y += 38;
            if (GUI.Button(new Rect(x, y, 180, 32), "Tu luyện x10", btn)) pl.Progression.speedCheat = pl.Progression.speedCheat > 1f ? 1f : 10f; y += 38;
            if (GUI.Button(new Rect(x, y, 180, 32), "Thời gian x10", btn)) TimeManager.Instance.speedMultiplier = TimeManager.Instance.speedMultiplier > 1f ? 1f : 10f; y += 38;
            if (GUI.Button(new Rect(x, y, 180, 32), "+5000 linh thạch", btn)) pl.Inventory.AddLinhThach(5000); y += 38;
            if (GUI.Button(new Rect(x, y, 180, 32), "Hồi đầy HP/Linh lực", btn)) pl.Combat.Health.FillAll(); y += 38;
            if (GUI.Button(new Rect(x, y, 180, 32), "Dọn sạch túi đồ", btn))
            {
                foreach (var slot in inv.slots) slot.Clear();
                inv.SortSlots(); // cập nhật giao diện
            }
            y += 38;
            if (GUI.Button(new Rect(x, y, 180, 32), "Xóa file save", btn)) SaveSystem.DeleteSave();

            // Cột phải: tìm kiếm và bộ lọc
            float rx = w.x + 205, ry = w.y + 46;
            GUI.Label(new Rect(rx, ry + 4, 80, 28), "Tìm tên:", label);
            string search = GUI.TextField(new Rect(rx + 80, ry, 280, 30), debugSearch, 30);
            if (GUI.Button(new Rect(rx + 368, ry, 70, 30), "Xóa", btn)) { search = ""; GUIUtility.keyboardControl = 0; }
            ry += 38;

            int filter = GUI.SelectionGrid(new Rect(rx, ry, 440, 32), debugFilter, debugFilters, debugFilters.Length, btn);
            ry += 40;

            if (search != debugSearch || filter != debugFilter) debugScroll = Vector2.zero;
            debugSearch = search;
            debugFilter = filter;

            // Lọc danh sách
            string key = RemoveAccents(debugSearch.Trim());
            var list = new List<ItemData>();
            foreach (var item in GameDatabase.Instance.items)
                if (item != null && MatchFilter(item) && RemoveAccents(item.tenItem).Contains(key))
                    list.Add(item);

            GUI.Label(new Rect(rx, ry, 440, 24), "Tìm thấy: " + list.Count + " vật phẩm", small);
            ry += 26;

            // Danh sách có thanh cuộn
            var view = new Rect(rx, ry, 440, w.yMax - ry - 10);
            debugScroll = GUI.BeginScrollView(view, debugScroll, new Rect(0, 0, 420, list.Count * 38));
            float iy = 0;
            foreach (var item in list)
            {
                GUI.Label(new Rect(0, iy + 4, 210, 30), item.tenItem, label);
                if (GUI.Button(new Rect(215, iy, 55, 32), "+1", btn)) inv.Add(item, 1);
                if (GUI.Button(new Rect(275, iy, 55, 32), "+10", btn)) inv.Add(item, 10);
                if (item.IsEquipment && GUI.Button(new Rect(335, iy, 85, 32), "Mặc ngay", btn))
                {
                    int i = inv.slots.FindIndex(s => s.IsEmpty);
                    if (i >= 0 && inv.Add(item, 1) > 0) inv.Equip(i);
                }
                iy += 38;
            }
            GUI.EndScrollView();
        }

        bool MatchFilter(ItemData item)
        {
            switch (debugFilter)
            {
                case 1: return item.IsEquipment;
                case 2: return item.IsConsumable;
                case 3: return item.type == ItemType.Gem;
                case 4: return item.IsBook;
                case 5: return !item.IsEquipment && !item.IsConsumable && item.type != ItemType.Gem && !item.IsBook;
                default: return true;
            }
        }

        // "Kiếm Sắt" -> "kiem sat", để gõ không dấu vẫn tìm được
        static string RemoveAccents(string text)
        {
            if (string.IsNullOrEmpty(text)) return "";
            var sb = new StringBuilder();
            foreach (char c in text.ToLower().Normalize(NormalizationForm.FormD))
                if (System.Globalization.CharUnicodeInfo.GetUnicodeCategory(c) != System.Globalization.UnicodeCategory.NonSpacingMark)
                    sb.Append(c == 'đ' ? 'd' : c);
            return sb.ToString();
        }
    }
}
