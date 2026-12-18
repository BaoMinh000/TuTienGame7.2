using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TuTien
{
    public partial class BiCanhSystem
    {
        // ------------------------------------------------------------------ cổng
        /// <summary>Điểm người chơi đứng khi ra khỏi Bí Cảnh (cạnh cổng).</summary>
        public Vector3 PortalExit
        {
            get { return IslandWorld.NearestLand(new Vector3(portalPos.x, 0f, portalPos.z - 4f)); }
        }

        public bool NearPortal(Vector3 p)
        {
            if (Active || Busy) return false;
            Vector3 a = p; a.y = 0f; Vector3 b = portalPos; b.y = 0f;
            return Vector3.Distance(a, b) < 4f;
        }

        public void CreatePortal()
        {
            var db = GameDatabase.Instance;
            var trung = db != null ? db.GetRegion("trung_chau") : null;
            Vector3 c = trung != null ? trung.center : Vector3.zero;
            portalPos = IslandWorld.NearestLand(new Vector3(c.x + 35f, 0f, c.z + 25f));   // cạnh Trung Châu
            var g = Fx.Prim(PrimitiveType.Cylinder, new Color(0.6f, 0.3f, 0.9f), portalPos + Vector3.up * 1.2f, new Vector3(2.5f, 1.2f, 2.5f));
            g.name = "BiCanhPortal";
            Fx.MakeLabel("Bí Cảnh", null, portalPos + Vector3.up * 4f, new Color(0.8f, 0.6f, 1f), 0.25f);
        }

        public bool IsWalkable(Vector3 pos)
        {
            if (!Active) return IslandWorld.IsLand(pos);          // ngoài đảo: chặn biển
            if (!useRooms) return true;                           // scene tự làm địa hình: dùng collider
            for (int i = 0; i < walkable.Count; i++) if (walkable[i].Contains(new Vector2(pos.x, pos.z))) return true;
            return false;
        }

        // ------------------------------------------------------------------ lưu game
        /// <summary>Vị trí để lưu: đang ở Bí Cảnh thì lưu vị trí cổng.</summary>
        public static Vector3 PersistPosition(Vector3 current)
        {
            return HasInstance && Instance.Active ? Instance.PortalExit : current;
        }

        /// <summary>Mọi NPC kể cả những NPC đang bị ẩn do người chơi ở trong Bí Cảnh (để lưu game đúng).</summary>
        public static List<NPCController> AllNpcs()
        {
            var list = new List<NPCController>(NPCController.All);
            if (HasInstance)
                foreach (var go in Instance.hidden)
                    if (go != null) list.AddRange(go.GetComponentsInChildren<NPCController>(true));
            return list;
        }

        /// <summary>Vật thể thế giới ngoài vừa được tạo lúc đang ở Bí Cảnh (đệ tử mới, sát thủ...): đưa về scene chính và tạm ẩn.</summary>
        public static void AdoptWorldObject(GameObject go)
        {
            if (go == null || !HasInstance) return;
            var bc = Instance;
            if (!bc.Active && !bc.Busy) return;
            if (SceneRoute.HasWorld && go.scene != SceneRoute.World) SceneManager.MoveGameObjectToScene(go, SceneRoute.World);
            go.SetActive(false);
            bc.hidden.Add(go);
        }
    }
}
