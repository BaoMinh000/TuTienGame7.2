using System.Collections.Generic;
using UnityEngine;

namespace TuTien
{
    /// <summary>
    /// Icon túi đồ chụp từ chính model (mỗi vật phẩm chụp 1 lần rồi nhớ lại).
    /// HUD gọi Get(); việc chụp chạy ở LateUpdate vì không nên Camera.Render trong OnGUI.
    /// </summary>
    public class ItemIcons : MonoBehaviour
    {
        const int Layer = 31, Size = 128;
        static readonly Vector3 Studio = new Vector3(0f, -5000f, 0f);
        static readonly Dictionary<ItemData, Texture2D> cache = new Dictionary<ItemData, Texture2D>();
        static readonly Queue<ItemData> queue = new Queue<ItemData>();
        static ItemIcons runner;

        public static Color RarityColor(DoHiem r)
        {
            switch (r)
            {
                case DoHiem.Uncommon: return new Color(0.35f, 0.9f, 0.4f);
                case DoHiem.Rare: return new Color(0.3f, 0.6f, 1f);
                case DoHiem.Epic: return new Color(0.75f, 0.35f, 1f);
                case DoHiem.Legendary: return new Color(1f, 0.7f, 0.15f);
                default: return new Color(0.75f, 0.75f, 0.75f);
            }
        }

        /// <summary>Trả về null khi chưa chụp xong hoặc vật phẩm không có model (HUD vẽ chữ như cũ).</summary>
        public static Texture2D Get(ItemData item)
        {
            if (item == null) return null;
            if (item.icon != null) return item.icon;
            Texture2D tex;
            if (cache.TryGetValue(item, out tex)) return tex;
            if (item.iconPrefab == null && item.model == null) return null;
            cache[item] = null;
            queue.Enqueue(item);
            if (runner == null)
            {
                var go = new GameObject("ItemIcons");
                DontDestroyOnLoad(go);
                runner = go.AddComponent<ItemIcons>();
            }
            return null;
        }

        void LateUpdate()
        {
            if (queue.Count == 0) return;
            var item = queue.Dequeue();
            cache[item] = Shoot(item);
        }

        static Texture2D Shoot(ItemData item)
        {
            var prefab = item.iconPrefab != null ? item.iconPrefab : item.model;
            var model = Instantiate(prefab, Studio, Quaternion.identity);
            var camGo = new GameObject("IconCamera");
            var lightGo = new GameObject("IconLight");
            RenderTexture rt = null;
            var oldActive = RenderTexture.active;
            bool fog = RenderSettings.fog;
            try
            {
                Bounds b = new Bounds();
                bool any = false;
                foreach (var r in model.GetComponentsInChildren<Renderer>(true))
                {
                    bool wanted = item.iconPrefab != null || item.modelParts == null || item.modelParts.Length == 0
                        || !(r is SkinnedMeshRenderer)
                        || System.Array.Exists(item.modelParts, p => SkinnedOutfit.Normalize(p) == SkinnedOutfit.Normalize(r.name));
                    r.enabled = wanted;
                    if (!wanted) continue;
                    r.gameObject.layer = Layer;
                    if (item.tintStrength > 0f) CharacterVisual.Tint(r.gameObject, item.mau, item.tintStrength);
                    if (!any) { b = r.bounds; any = true; } else b.Encapsulate(r.bounds);
                }
                if (!any) return null;

                // Vũ khí: nhìn vào mặt mỏng và xoay chéo. Ba lô / áo choàng: nhìn từ sau lưng.
                Vector3 s = b.size;
                Vector3 look = Vector3.back;
                float roll = 0f;
                if (item.slot == EquipSlot.BaLo || item.slot == EquipSlot.AoChoang) look = Vector3.forward;
                Vector3 up = Vector3.up;
                if (item.type == ItemType.Weapon)
                {
                    look = s.x < s.y && s.x < s.z ? Vector3.right : s.y < s.z ? Vector3.down : Vector3.forward;
                    up = s.y > s.x && s.y > s.z ? Vector3.up : s.x > s.z ? Vector3.right : Vector3.forward;
                    roll = -45f;
                }

                var cam = camGo.AddComponent<Camera>();
                cam.enabled = false;
                cam.orthographic = true;
                cam.cullingMask = 1 << Layer;
                cam.clearFlags = CameraClearFlags.SolidColor;
                cam.backgroundColor = Color.clear;
                float radius = Mathf.Max(b.extents.magnitude, 0.01f);
                cam.orthographicSize = item.type == ItemType.Weapon ? radius * 0.85f : Mathf.Max(s.x, s.y) * 0.55f;
                cam.nearClipPlane = 0.01f;
                cam.farClipPlane = radius * 6f;
                camGo.transform.rotation = Quaternion.LookRotation(look, up) * Quaternion.Euler(0f, 0f, roll);
                camGo.transform.position = b.center - look * radius * 3f;

                var light = lightGo.AddComponent<Light>();
                light.type = LightType.Directional;
                light.cullingMask = 1 << Layer;
                lightGo.transform.rotation = camGo.transform.rotation * Quaternion.Euler(30f, -30f, 0f);

                RenderSettings.fog = false;
                rt = RenderTexture.GetTemporary(Size, Size, 16, RenderTextureFormat.ARGB32);
                cam.targetTexture = rt;
                cam.Render();
                cam.targetTexture = null;
                RenderTexture.active = rt;
                var tex = new Texture2D(Size, Size, TextureFormat.RGBA32, false);
                tex.ReadPixels(new Rect(0, 0, Size, Size), 0, 0);
                tex.Apply();
                return tex;
            }
            finally
            {
                RenderSettings.fog = fog;
                RenderTexture.active = oldActive;
                if (rt != null) RenderTexture.ReleaseTemporary(rt);
                DestroyImmediate(model);
                DestroyImmediate(camGo);
                DestroyImmediate(lightGo);
            }
        }
    }
}
