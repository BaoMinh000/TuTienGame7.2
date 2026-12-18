using UnityEngine;

namespace TuTien
{
    /// <summary>
    /// Bản đồ: minimap ở góc trái (chạm vào để mở bản đồ lớn) và bảng bản đồ lớn (phím N / nút "Bản đồ").
    /// Chạm lên bản đồ lớn để đánh dấu điểm đến; sương mù tan dần khi người chơi đi qua (MapSystem).
    /// </summary>
    public partial class HUD
    {
        const float MiniSize = 140f, MiniRadius = 300f;   // minimap nhìn bán kính 300 m quanh người chơi
        int mapZoomIndex;
        static readonly float[] MapZooms = { 1f, 2f, 4f, 8f };

        static readonly Color ColNpc = new Color(1f, 0.88f, 0.3f);
        static readonly Color ColHostile = new Color(1f, 0.3f, 0.3f);
        static readonly Color ColAlly = new Color(0.45f, 1f, 0.65f);
        static readonly Color ColPet = new Color(0.4f, 0.9f, 1f);
        static readonly Color ColSect = new Color(1f, 0.82f, 0.2f);
        static readonly Color ColPortal = new Color(0.75f, 0.5f, 1f);
        static readonly Color ColWay = new Color(0.4f, 1f, 0.5f);
        static readonly Color ColRes = new Color(0.5f, 0.9f, 0.5f);

        struct MapView
        {
            public Rect rect;
            public float cx, cz, scale;      // tâm nhìn (toạ độ thế giới) và số pixel trên 1 mét

            public Vector2 ToScreen(float wx, float wz)
            {
                return new Vector2(rect.center.x + (wx - cx) * scale, rect.center.y - (wz - cz) * scale);
            }
            public Vector2 ToScreen(Vector3 p) { return ToScreen(p.x, p.z); }
            public Vector3 ToWorld(Vector2 s)
            {
                return new Vector3(cx + (s.x - rect.center.x) / scale, 0f, cz - (s.y - rect.center.y) / scale);
            }
            public bool Sees(Vector2 s, float pad)
            {
                return s.x > rect.xMin - pad && s.x < rect.xMax + pad && s.y > rect.yMin - pad && s.y < rect.yMax + pad;
            }
        }

        // ---------- Minimap ----------
        void DrawMinimap(PlayerController pl)
        {
            if (!(panel == Panel.None || panel == Panel.Talk)) return;
            var ms = MapSystem.Instance; if (ms == null) return;
            Rect r = new Rect(8f, 288f, MiniSize, MiniSize);

            if (Event.current.type == EventType.Repaint)
            {
                GUI.Box(new Rect(r.x - 3f, r.y - 3f, r.width + 6f, r.height + 26f), "", box);
                if (InBiCanh)
                {
                    GUI.Label(new Rect(r.x, r.y + 40f, r.width, 60f), "<color=#c8a0ff>Bí Cảnh</color>", center);
                }
                else
                {
                    GUI.BeginGroup(r);
                    var v = new MapView
                    {
                        rect = new Rect(0f, 0f, r.width, r.height),
                        cx = pl.transform.position.x, cz = pl.transform.position.z,
                        scale = r.width / (MiniRadius * 2f)
                    };
                    DrawMapLayers(v, pl, true);
                    GUI.EndGroup();
                    Frame(r, 2f, new Color(0.75f, 0.6f, 0.3f, 0.9f));
                    Shadow(new Rect(r.center.x - 10f, r.y, 20f, 18f), "B", center);

                    string cap;
                    if (ms.HasWaypoint) cap = "<color=#66ff80>Đích: " + Mathf.RoundToInt(ms.DistanceToWaypoint(pl.transform.position)) + "m</color>";
                    else
                    {
                        var region = RegionManager.Instance.RegionAt(pl.transform.position);
                        cap = region != null ? region.tenVung : "Hoang dã";
                    }
                    GUI.Label(new Rect(r.x - 3f, r.yMax + 2f, r.width + 6f, 22f), cap, small);
                }
            }

            // chạm vào minimap -> mở bản đồ lớn
            if (GUI.Button(r, GUIContent.none, GUIStyle.none)) panel = Panel.Map;
        }

        // ---------- Bản đồ lớn ----------
        void DrawMap(PlayerController pl)
        {
            Rect w; PanelFrame("BẢN ĐỒ THIÊN HẢI (N)", out w);
            var ms = MapSystem.Instance;
            if (InBiCanh)
            {
                GUI.Label(new Rect(w.x + 16f, w.y + 60f, 628f, 60f), "Đang ở trong Bí Cảnh — bản đồ thế giới tạm thời không dùng được. Rời Bí Cảnh để xem lại.", label);
                return;
            }

            Rect mr = new Rect(w.x + 10f, w.y + 46f, 470f, 470f);
            float zoom = MapZooms[Mathf.Clamp(mapZoomIndex, 0, MapZooms.Length - 1)];
            float scale = mr.width / IslandWorld.Width * zoom;
            Vector3 pp = pl.transform.position;
            // trục nào thế giới nhỏ hơn khung nhìn thì căn giữa, ngược lại bám người chơi (không trôi ra ngoài đảo)
            float cx = 0f, cz = 0f;
            float halfX = mr.width / (2f * scale), halfZ = mr.height / (2f * scale);
            if (IslandWorld.Width * 0.5f > halfX) cx = Mathf.Clamp(pp.x, IslandWorld.MinX + halfX, IslandWorld.MaxX - halfX);
            if (IslandWorld.Length * 0.5f > halfZ) cz = Mathf.Clamp(pp.z, IslandWorld.MinZ + halfZ, IslandWorld.MaxZ - halfZ);
            var view = new MapView { rect = new Rect(0f, 0f, mr.width, mr.height), cx = cx, cz = cz, scale = scale };

            if (Event.current.type == EventType.Repaint)
            {
                GUI.BeginGroup(mr);
                DrawMapLayers(view, pl, false);
                GUI.EndGroup();
                Frame(mr, 2f, new Color(0.75f, 0.6f, 0.3f, 0.9f));
            }

            // chạm bản đồ -> đánh dấu điểm đến
            if (GUI.Button(mr, GUIContent.none, GUIStyle.none))
            {
                Vector2 local = Event.current.mousePosition - mr.position;
                ms.SetWaypoint(view.ToWorld(local));
                EventBus.Log("<color=#66ff80>Đã đánh dấu điểm đến (" + Mathf.RoundToInt(ms.DistanceToWaypoint(pp)) + "m).</color>");
            }

            // hàng nút dưới bản đồ
            float by = mr.yMax + 6f;
            string[] zl = { "x1", "x2", "x4", "x8" };
            for (int i = 0; i < MapZooms.Length; i++)
            {
                string t = i == mapZoomIndex ? "<b><color=#ffd24a>" + zl[i] + "</color></b>" : zl[i];
                if (GUI.Button(new Rect(mr.x + i * 44f, by, 40f, 30f), t, btn)) mapZoomIndex = i;
            }
            if (ms.HasWaypoint)
            {
                if (GUI.Button(new Rect(mr.x + 180f, by, 80f, 30f), "Xóa dấu", btn)) ms.ClearWaypoint();
                GUI.Label(new Rect(mr.x + 266f, by + 4f, 204f, 24f), "<color=#66ff80>Đích: " + Mathf.RoundToInt(ms.DistanceToWaypoint(pp)) + "m</color>", small);
            }
            else GUI.Label(new Rect(mr.x + 180f, by + 4f, 290f, 24f), "<color=#aaa>Chạm vào bản đồ để đánh dấu điểm đến</color>", small);

            // cột phải: danh sách vùng
            float sx = w.x + 490f, sy = w.y + 46f;
            var regions = GameDatabase.Instance.regions;
            float rowH = Mathf.Min(58f, 290f / Mathf.Max(1, regions.Length));
            foreach (var rg in regions)
            {
                float d = Vector2.Distance(new Vector2(pp.x, pp.z), new Vector2(rg.center.x, rg.center.z));
                bool seen = ms.IsExplored(rg.center);
                string txt = "<b>" + rg.tenVung + "</b>\n" + Mathf.RoundToInt(d) + "m · " + (seen ? "đã đến" : "<color=#999>chưa đến</color>");
                if (GUI.Button(new Rect(sx, sy, 104f, rowH - 4f), txt, btn))
                {
                    ms.SetWaypoint(rg.center);
                    EventBus.Log("<color=#66ff80>Đã đánh dấu: " + rg.tenVung + ".</color>");
                }
                // dịch chuyển nhanh: chỉ vùng đã khám phá
                bool unlocked = FastTravel.IsUnlocked(rg);
                string tt = !unlocked ? "<color=#777>Khóa</color>" : (FastTravel.CooldownLeft > 0f ? Mathf.CeilToInt(FastTravel.CooldownLeft) + "s" : "<color=#7fd8ff>Dịch</color>");
                var oldEn = GUI.enabled; GUI.enabled = unlocked;
                if (GUI.Button(new Rect(sx + 108f, sy, 52f, rowH - 4f), tt, btn))
                {
                    if (FastTravel.TryTravel(rg)) panel = Panel.None;
                }
                GUI.enabled = oldEn;
                sy += rowH;
            }

            // chú giải
            sy += 8f;
            GUI.Label(new Rect(sx, sy - 6f, 160f, 20f), "<color=#7fd8ff>Dịch = dịch chuyển nhanh (hồi " + (int)FastTravel.Cooldown + "s)</color>", small);
            sy += 14f;
            LegendRow(sx, ref sy, "Ngươi", 0);
            LegendRow(sx, ref sy, "Tu sĩ", 1);
            LegendRow(sx, ref sy, "Yêu thú / kẻ địch", 2);
            LegendRow(sx, ref sy, "Linh thú", 3);
            LegendRow(sx, ref sy, "Đệ tử", 4);
            LegendRow(sx, ref sy, "Môn phái", 5);
            LegendRow(sx, ref sy, "Cổng Bí Cảnh", 6);
            LegendRow(sx, ref sy, "Điểm đánh dấu", 7);
        }

        void LegendRow(float x, ref float y, string text, int kind)
        {
            Vector2 p = new Vector2(x + 9f, y + 9f);
            switch (kind)
            {
                case 0: ArrowIcon(p, 14f, 0f, Color.white); break;
                case 1: Dot(p, 8f, ColNpc); break;
                case 2: Dot(p, 8f, ColHostile); break;
                case 3: Dot(p, 8f, ColPet); break;
                case 4: Dot(p, 8f, ColAlly); break;
                case 5: Square(p, 9f, ColSect); break;
                case 6: Square(p, 8f, ColPortal, 45f); break;
                default: Dot(p, 10f, ColWay); break;
            }
            GUI.Label(new Rect(x + 22f, y, 138f, 20f), text, small);
            y += 18f;
        }
    }
}
