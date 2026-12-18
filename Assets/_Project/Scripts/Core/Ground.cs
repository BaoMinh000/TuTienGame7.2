using UnityEngine;

namespace TuTien
{
    /// <summary>
    /// Tìm độ cao mặt đất bằng raycast, bỏ qua collider của nhân vật/linh thú. Dùng được với Terrain cao hàng trăm mét:
    /// tia bắt đầu từ trên đỉnh Terrain tại đúng vị trí đó, nên đặt vật thể ở y = 0 vẫn tìm ra đất.
    /// </summary>
    public static class Ground
    {
        const float RayStart = 60f, MaxStep = 1.2f;
        static readonly RaycastHit[] hits = new RaycastHit[24];

        public static bool TryHeight(Vector3 pos, out float height)
        {
            float terrainTop = IslandWorld.TerrainTop(pos.x, pos.z);
            float top = Mathf.Max(Mathf.Max(pos.y, 0f), terrainTop > float.MinValue ? terrainTop : 0f);
            var origin = new Vector3(pos.x, top + RayStart, pos.z);
            float length = RayStart + Mathf.Max(top, 0f) + 120f;
            int n = Physics.RaycastNonAlloc(origin, Vector3.down, hits, length, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            float reachable = float.MinValue, any = float.MinValue;
            for (int i = 0; i < n; i++)
            {
                if (IsActor(hits[i].collider)) continue;
                float y = hits[i].point.y;
                any = Mathf.Max(any, y);
                // Terrain luôn đi lên được (dốc dài); mái nhà/tán cây thì không tự leo lên
                if (y <= pos.y + MaxStep || hits[i].collider is TerrainCollider) reachable = Mathf.Max(reachable, y);
            }
            height = reachable > float.MinValue ? reachable : any;
            if (height <= float.MinValue && terrainTop > float.MinValue) height = terrainTop;
            return height > float.MinValue;
        }

        public static float HeightAt(Vector3 pos, float fallback = 0f)
        {
            float h;
            return TryHeight(pos, out h) ? h : fallback;
        }

        /// <summary>Đặt pos lên mặt đất, giữ khoảng cách offset từ pivot tới chân.</summary>
        public static Vector3 Snap(Vector3 pos, float offset = 0f)
        {
            pos.y = HeightAt(new Vector3(pos.x, pos.y - offset, pos.z)) + offset;
            return pos;
        }

        public static bool IsActor(Collider c)
        {
            return c.GetComponentInParent<CharacterCombat>() != null || c.GetComponentInParent<LinhThuController>() != null;
        }
    }
}
