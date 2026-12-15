using UnityEngine;

namespace TuTien
{
    /// <summary>
    /// Bản đồ: minimap ở góc trái (chạm vào để mở bản đồ lớn) và bảng bản đồ lớn (phím N / nút "Bản đồ").
    /// Chạm lên bản đồ lớn để đánh dấu điểm đến; sương mù tan dần khi người chơi đi qua (MapSystem).
    /// </summary>
    public partial class HUD
    {
        const float MiniSize = 140f, MiniRadius = 45f;
        int mapZoomIndex;
        static readonly float[] MapZooms = { 1f, 2f, 3.5f };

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

        // ---------- Hàm vẽ nhỏ ----------
        static void Tint(Rect r, Texture2D t, Color c)
        {
            var old = GUI.color; GUI.color = c;
            GUI.DrawTexture(r, t);
            GUI.color = old;
        }

        static void Dot(Vector2 p, float size, Color c)
        {
            Tint(new Rect(p.x - size * 0.5f, p.y - size * 0.5f, size, size), MapSystem.Disc, c);
        }

        static void Square(Vector2 p, float size, Color c, float angle = 0f)
        {
            var m = GUI.matrix;
            if (angle != 0f) GUIUtility.RotateAroundPivot(angle, p);
            Tint(new Rect(p.x - size * 0.5f, p.y - size * 0.5f, size, size), Texture2D.whiteTexture, c);
            GUI.matrix = m;
        }

        static void ArrowIcon(Vector2 p, float size, float angle, Color c)
        {
            var m = GUI.matrix;
            GUIUtility.RotateAroundPivot(angle, p);
            Tint(new Rect(p.x - size * 0.5f, p.y - size * 0.5f, size, size), MapSystem.Arrow, c);
            GUI.matrix = m;
        }

        static void Frame(Rect r, float t, Color c)
        {
            Tint(new Rect(r.x, r.y, r.width, t), Texture2D.whiteTexture, c);
            Tint(new Rect(r.x, r.yMax - t, r.width, t), Texture2D.whiteTexture, c);
            Tint(new Rect(r.x, r.y, t, r.height), Texture2D.whiteTexture, c);
            Tint(new Rect(r.xMax - t, r.y, t, r.height), Texture2D.whiteTexture, c);
        }

        void Shadow(Rect r, string text, GUIStyle st)
        {
            var old = GUI.contentColor;
            GUI.contentColor = Color.black;
            GUI.Label(new Rect(r.x + 1, r.y + 1, r.width, r.height), text, st);
            GUI.contentColor = old;
            GUI.Label(r, text, st);
        }

        static bool InBiCanh { get { return BiCanhSystem.HasInstance && BiCanhSystem.Instance.Active; } }

        // ---------- Các lớp của bản đồ (dùng chung minimap + bản đồ lớn) ----------
        void DrawMapLayers(MapView v, PlayerController pl, bool mini)
        {
            var ms = MapSystem.Instance;
            Tint(v.rect, Texture2D.whiteTexture, new Color(0.05f, 0.06f, 0.07f, 1f));

            // vùng đất
            var regions = GameDatabase.Instance.regions;
            foreach (var rg in regions)
            {
                Vector2 c = v.ToScreen(rg.center); float rad = rg.radius * v.scale;
                if (!v.Sees(c, rad)) continue;
                var rc = new Rect(c.x - rad, c.y - rad, rad * 2f, rad * 2f);
                Color col = rg.mau;
                Tint(rc, MapSystem.Disc, new Color(col.r, col.g, col.b, 0.40f));
                Tint(rc, MapSystem.Ring, new Color(col.r, col.g, col.b, 0.95f));
            }

            // sương mù chưa khám phá
            float ws = MapSystem.WorldSize * v.scale;
            Vector2 tl = v.ToScreen(MapSystem.WorldMin, MapSystem.WorldMin + MapSystem.WorldSize);
            if (ms.Fog != null) GUI.DrawTexture(new Rect(tl.x, tl.y, ws, ws), ms.Fog);

            // tên vùng (chỉ vùng đã đến, chỉ trên bản đồ lớn)
            if (!mini)
            {
                foreach (var rg in regions)
                {
                    if (!ms.IsExplored(rg.center)) continue;
                    Vector2 c = v.ToScreen(rg.center);
                    if (!v.Sees(c, 0f)) continue;
                    Shadow(new Rect(c.x - 80f, c.y - 20f, 160f, 40f), rg.tenVung, center);
                }
            }

            // môn phái, cổng Bí Cảnh
            if (SectManager.HasInstance && SectManager.Instance.hasSect)
            {
                Vector2 s = v.ToScreen(SectManager.Instance.sectPos);
                if (v.Sees(s, 8f)) Square(s, mini ? 7f : 10f, ColSect);
            }
            if (BiCanhSystem.HasInstance)
            {
                Vector3 pp = BiCanhSystem.Instance.portalPos;
                if (mini || ms.IsExplored(pp))
                {
                    Vector2 s = v.ToScreen(pp);
                    if (v.Sees(s, 8f)) Square(s, mini ? 6f : 9f, ColPortal, 45f);
                }
            }

            // tài nguyên
            if (mini || v.scale > 2.5f)
            {
                foreach (var rn in ResourceNode.All)
                {
                    if (rn == null || !rn.Available) continue;
                    Vector3 p = rn.transform.position;
                    if (!mini && !ms.IsExplored(p)) continue;
                    Vector2 s = v.ToScreen(p);
                    if (v.Sees(s, 3f)) Dot(s, 3.5f, ColRes);
                }
            }

            // yêu thú
            foreach (var c in CharacterCombat.All)
            {
                if (c == null || c.team != Team.Monster || !c.IsAlive) continue;
                Vector3 p = c.transform.position;
                if (!mini && !ms.IsExplored(p)) continue;
                Vector2 s = v.ToScreen(p);
                if (v.Sees(s, 4f)) Dot(s, mini ? 4.5f : 5.5f, ColHostile);
            }

            // tu sĩ / đệ tử
            foreach (var n in NPCController.All)
            {
                if (n == null || n.Combat == null || !n.Combat.IsAlive) continue;
                Vector3 p = n.transform.position;
                if (!mini && !ms.IsExplored(p)) continue;
                Vector2 s = v.ToScreen(p);
                if (!v.Sees(s, 4f)) continue;
                Color col = n.isSectMember ? ColAlly : (n.isHunter || n.hostileToPlayer ? ColHostile : ColNpc);
                Dot(s, mini ? 5f : 6.5f, col);
            }

            // linh thú của người chơi
            if (pl.Pet != null)
            {
                Vector2 s = v.ToScreen(pl.Pet.transform.position);
                if (v.Sees(s, 4f)) Dot(s, mini ? 5f : 6.5f, ColPet);
            }

            // điểm đánh dấu (nằm ngoài khung thì dính vào mép)
            if (ms.HasWaypoint)
            {
                Vector2 s = v.ToScreen(ms.Waypoint);
                s.x = Mathf.Clamp(s.x, v.rect.xMin + 8f, v.rect.xMax - 8f);
                s.y = Mathf.Clamp(s.y, v.rect.yMin + 8f, v.rect.yMax - 8f);
                Dot(s, mini ? 11f : 15f, new Color(0f, 0f, 0f, 0.7f));
                Dot(s, mini ? 8f : 11f, ColWay);
                Dot(s, mini ? 3f : 4f, Color.white);
            }

            // người chơi (luôn ở trên cùng)
            Vector2 ps = v.ToScreen(pl.transform.position);
            float yaw = pl.transform.eulerAngles.y;
            ArrowIcon(ps, mini ? 18f : 22f, yaw, new Color(0f, 0f, 0f, 0.75f));
            ArrowIcon(ps, mini ? 14f : 18f, yaw, Color.white);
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
            float scale = mr.width / MapSystem.WorldSize * zoom;
            Vector3 pp = pl.transform.position;
            float mid = MapSystem.WorldMin + MapSystem.WorldSize * 0.5f, cx = mid, cz = mid;
            if (zoom > 1f)
            {
                float half = mr.width / (2f * scale);
                float lo = MapSystem.WorldMin + half, hi = MapSystem.WorldMin + MapSystem.WorldSize - half;
                cx = Mathf.Clamp(pp.x, lo, hi); cz = Mathf.Clamp(pp.z, lo, hi);
            }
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
            string[] zl = { "x1", "x2", "x3.5" };
            for (int i = 0; i < MapZooms.Length; i++)
            {
                string t = i == mapZoomIndex ? "<b><color=#ffd24a>" + zl[i] + "</color></b>" : zl[i];
                if (GUI.Button(new Rect(mr.x + i * 56f, by, 52f, 30f), t, btn)) mapZoomIndex = i;
            }
            if (ms.HasWaypoint)
            {
                if (GUI.Button(new Rect(mr.x + 176f, by, 90f, 30f), "Xóa dấu", btn)) ms.ClearWaypoint();
                GUI.Label(new Rect(mr.x + 272f, by + 4f, 200f, 24f), "<color=#66ff80>Đích: " + Mathf.RoundToInt(ms.DistanceToWaypoint(pp)) + "m</color>", small);
            }
            else GUI.Label(new Rect(mr.x + 176f, by + 4f, 296f, 24f), "<color=#aaa>Chạm vào bản đồ để đánh dấu điểm đến</color>", small);

            // cột phải: danh sách vùng
            float sx = w.x + 490f, sy = w.y + 46f;
            var regions = GameDatabase.Instance.regions;
            float rowH = Mathf.Min(58f, 290f / Mathf.Max(1, regions.Length));
            foreach (var rg in regions)
            {
                float d = Vector2.Distance(new Vector2(pp.x, pp.z), new Vector2(rg.center.x, rg.center.z));
                bool seen = ms.IsExplored(rg.center);
                string txt = "<b>" + rg.tenVung + "</b>\n" + Mathf.RoundToInt(d) + "m · " + (seen ? "đã đến" : "<color=#999>chưa đến</color>");
                if (GUI.Button(new Rect(sx, sy, 160f, rowH - 4f), txt, btn))
                {
                    ms.SetWaypoint(rg.center);
                    EventBus.Log("<color=#66ff80>Đã đánh dấu: " + rg.tenVung + ".</color>");
                }
                sy += rowH;
            }

            // chú giải
            sy += 8f;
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
