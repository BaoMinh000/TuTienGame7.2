using UnityEngine;

namespace TuTien
{
    public partial class HUD
    {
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
            // nền biển
            Tint(v.rect, Texture2D.whiteTexture, new Color(0.02f, 0.05f, 0.12f, 1f));

            // ảnh nền toàn đảo (colormap): trên xuống = Bắc -> Nam, phủ đúng khung Terrain 4180 x 2352 m
            Vector2 mtl = v.ToScreen(IslandWorld.MinX, IslandWorld.MaxZ);
            Rect mapRect = new Rect(mtl.x, mtl.y, IslandWorld.Width * v.scale, IslandWorld.Length * v.scale);
            if (IslandWorld.Colormap != null) GUI.DrawTexture(mapRect, IslandWorld.Colormap, ScaleMode.StretchToFill, false);
            else Tint(mapRect, Texture2D.whiteTexture, new Color(0.18f, 0.28f, 0.2f, 1f));

            // vùng đất: vòng viền + lớp phủ nhạt
            var regions = GameDatabase.Instance.regions;
            foreach (var rg in regions)
            {
                Vector2 c = v.ToScreen(rg.center); float rad = rg.radius * v.scale;
                if (!v.Sees(c, rad)) continue;
                var rc = new Rect(c.x - rad, c.y - rad, rad * 2f, rad * 2f);
                Color col = rg.mau;
                Tint(rc, MapSystem.Disc, new Color(col.r, col.g, col.b, 0.18f));
                Tint(rc, MapSystem.Ring, new Color(col.r, col.g, col.b, 0.95f));
            }

            // sương mù chưa khám phá (phủ toàn đảo)
            Vector2 tl = v.ToScreen(MapSystem.WorldMinX, MapSystem.WorldMinZ + MapSystem.WorldLength);
            if (ms.Fog != null) GUI.DrawTexture(new Rect(tl.x, tl.y, MapSystem.WorldWidth * v.scale, MapSystem.WorldLength * v.scale), ms.Fog);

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
    }
}
