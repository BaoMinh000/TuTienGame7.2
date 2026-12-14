using UnityEngine;

namespace TuTien
{
    public enum KieuKiemKhiTuLuyen { An, DoiTay }

    /// <summary>Vỏ kiếm ở hông, rút / tra kiếm, tu luyện, và phát sáng theo độ hiếm.</summary>
    public partial class EquipmentVisual
    {
        [Tooltip("Giữ kiếm trên tay thêm bao nhiêu giây sau đòn đánh / trúng đòn cuối.")]
        public float giuKiemSauKhiDanh = 6f;
        [Tooltip("Khi tu luyện: An = ẩn vũ khí và vỏ; DoiTay = chuyển kiếm chính sang tay trái (ẩn món tay trái).")]
        public KieuKiemKhiTuLuyen khiTuLuyen = KieuKiemKhiTuLuyen.An;

        enum WeaponState { None, Hand, Hip, OtherHand, Hidden }

        class WeaponRig
        {
            public WeaponState state;
            public Transform hand, hips;
            public Vector3 handPos, handScale, hipPos;
            public Quaternion handRot, hipRot;
            public GameObject sheath;   // null = món này không tra vỏ
        }

        CharacterCombat combat;
        CharacterProgression progression;
        float lastFight = -999f;
        MaterialPropertyBlock glowBlock;
        static Material glowMaterial;

        /// <summary>Vừa đánh hoặc trúng đòn gần đây.</summary>
        public bool DangChienDau { get { return Time.time - lastFight < giuKiemSauKhiDanh; } }

        void Start()
        {
            progression = GetComponent<CharacterProgression>();
            combat = GetComponent<CharacterCombat>();
            if (combat == null) return;
            combat.OnAttack += OnFightAttack;
            combat.OnReceivedHit += OnFightHit;
        }

        void Unsubscribe()
        {
            if (combat == null) return;
            combat.OnAttack -= OnFightAttack;
            combat.OnReceivedHit -= OnFightHit;
        }

        void OnFightAttack(AttackKind kind) { lastFight = Time.time; }
        void OnFightHit(CharacterCombat attacker, DamageResult result) { lastFight = Time.time; }

        // ------------------------------------------------------------------ vũ khí
        WeaponRig BuildRig(GameObject go, ItemData item, EquipSlot slot)
        {
            var t = go.transform;
            var r = new WeaponRig { hand = t.parent, handPos = t.localPosition, handRot = t.localRotation, handScale = t.localScale };
            if (slot == EquipSlot.TayTrai) { r.handPos = item.tayTraiPos; r.handRot = Quaternion.Euler(item.tayTraiRot); }
            r.hips = anim.GetBoneTransform(HumanBodyBones.Hips);

            Bounds b;
            if (!item.coVo || r.hips == null || !LocalBounds(t, out b)) return r;

            // trục dài nhất = thân kiếm, phía xa pivot (chuôi) = mũi; trục mỏng nhất = mặt kiếm
            Vector3 s = b.size;
            int longAxis = s.x > s.y ? (s.x > s.z ? 0 : 2) : (s.y > s.z ? 1 : 2);
            int thinAxis = s.x < s.y ? (s.x < s.z ? 0 : 2) : (s.y < s.z ? 1 : 2);
            if (thinAxis == longAxis) thinAxis = (longAxis + 1) % 3;
            int midAxis = 3 - longAxis - thinAxis;
            bool positive = Mathf.Abs(b.max[longAxis]) >= Mathf.Abs(b.min[longAxis]);
            Vector3 blade = Vector3.zero, flat = Vector3.zero;
            blade[longAxis] = positive ? 1f : -1f;
            flat[thinAxis] = 1f;
            float world = t.lossyScale.x;
            float length = Mathf.Abs(positive ? b.max[longAxis] : b.min[longAxis]) * world;

            // vị trí hông tính theo TƯ THẾ GỐC để không lệ thuộc khung hình animation hiện tại
            var root = anim.transform;
            var rec = anim.GetComponent<RestPoseRecorder>();
            Matrix4x4 hipsRest = root.localToWorldMatrix * (rec != null ? rec.RestOf(r.hips, root) : root.worldToLocalMatrix * r.hips.localToWorldMatrix);
            float side = slot == EquipSlot.TayTrai ? 1f : -1f;   // kiếm chính đeo hông trái
            float k = transform.lossyScale.y;
            Vector3 dir = root.TransformDirection(new Vector3(side * 0.15f, -0.8f, -0.55f)).normalized;
            Vector3 mouth = (Vector3)hipsRest.GetColumn(3) + root.right * (side * 0.19f * k) + root.forward * (0.03f * k);
            Vector3 pivot = mouth - dir * (length * 0.2f);
            Quaternion sheathRot = Quaternion.LookRotation(dir, root.right * side);
            Quaternion swordRot = sheathRot * Quaternion.Inverse(Quaternion.LookRotation(blade, flat));

            r.hipPos = hipsRest.inverse.MultiplyPoint3x4(pivot);
            r.hipRot = Quaternion.Inverse(hipsRest.rotation) * swordRot;

            var sheath = Fx.Prim(PrimitiveType.Cube, Color.Lerp(new Color(0.16f, 0.09f, 0.05f), item.mau, 0.2f), mouth, Vector3.one, r.hips);
            sheath.name = "Sheath";
            var st = sheath.transform;
            st.localPosition = hipsRest.inverse.MultiplyPoint3x4(pivot + dir * (length * 0.62f));
            st.localRotation = Quaternion.Inverse(hipsRest.rotation) * sheathRot;
            SetWorldScale(st, new Vector3(Mathf.Max(s[midAxis] * world * 0.6f, 0.035f), Mathf.Max(s[thinAxis] * world, 0.02f) + 0.012f, length * 0.8f));
            r.sheath = sheath;
            return r;
        }

        static bool LocalBounds(Transform root, out Bounds bounds)
        {
            bounds = new Bounds();
            bool any = false;
            foreach (var mf in root.GetComponentsInChildren<MeshFilter>(true))
            {
                if (mf.sharedMesh == null) continue;
                var m = root.worldToLocalMatrix * mf.transform.localToWorldMatrix;
                var mb = mf.sharedMesh.bounds;
                for (int i = 0; i < 8; i++)
                {
                    var corner = mb.center + Vector3.Scale(mb.extents, new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1));
                    var p = m.MultiplyPoint3x4(corner);
                    if (!any) { bounds = new Bounds(p, Vector3.zero); any = true; }
                    else bounds.Encapsulate(p);
                }
            }
            return any;
        }

        void UpdateWeapons()
        {
            bool sitting = progression != null && progression.isCultivating;
            if (sitting) lastFight = -999f;
            bool fighting = Time.time - lastFight < giuKiemSauKhiDanh;

            foreach (var pair in entries)
            {
                var e = pair.Value;
                if (e == null || e.rig == null || e.go == null) continue;
                var r = e.rig;
                WeaponState want;
                if (sitting) want = khiTuLuyen == KieuKiemKhiTuLuyen.DoiTay && pair.Key == EquipSlot.VuKhi ? WeaponState.OtherHand : WeaponState.Hidden;
                else want = fighting || r.sheath == null ? WeaponState.Hand : WeaponState.Hip;
                if (want == r.state) continue;
                r.state = want;

                var t = e.go.transform;
                e.go.SetActive(want != WeaponState.Hidden);
                if (r.sheath != null) r.sheath.SetActive(!sitting);

                if (want == WeaponState.Hip)
                {
                    float scale = r.hand.lossyScale.x / Mathf.Max(r.hips.lossyScale.x, 1e-5f);
                    t.SetParent(r.hips, false);
                    t.localPosition = r.hipPos; t.localRotation = r.hipRot; t.localScale = r.handScale * scale;
                }
                else if (want == WeaponState.OtherHand)
                {
                    var left = anim.GetBoneTransform(HumanBodyBones.LeftHand);
                    if (left == null) continue;
                    t.SetParent(left, false);
                    t.localPosition = e.item.tayTraiPos; t.localRotation = Quaternion.Euler(e.item.tayTraiRot); t.localScale = r.handScale;
                }
                else if (want == WeaponState.Hand)
                {
                    t.SetParent(r.hand, false);
                    t.localPosition = r.handPos; t.localRotation = r.handRot; t.localScale = r.handScale;
                }
            }

            UpdateGlowPulse();
        }

        // ------------------------------------------------------------------ phát sáng theo độ hiếm
        readonly System.Collections.Generic.List<System.Collections.Generic.KeyValuePair<Renderer, ItemData>> glowing =
            new System.Collections.Generic.List<System.Collections.Generic.KeyValuePair<Renderer, ItemData>>();

        /// <summary>Thêm một material phủ (additive) rồi chỉnh màu bằng MaterialPropertyBlock. Từ phẩm Rare trở lên.</summary>
        void AddGlow(GameObject go, ItemData item)
        {
            if (go == null || item.doHiem < DoHiem.Rare) return;
            if (glowMaterial == null)
            {
                var shader = Resources.Load<Shader>("Shaders/TuTienGlow");
                if (shader == null) { Debug.LogWarning("[Trang bị] Thiếu Resources/Shaders/TuTienGlow.shader"); return; }
                glowMaterial = new Material(shader) { name = "TuTienGlow" };
            }
            foreach (var r in go.GetComponentsInChildren<Renderer>(true))
            {
                if (!(r is SkinnedMeshRenderer) && r.GetComponent<MeshFilter>() == null) continue;
                var mats = r.sharedMaterials;
                System.Array.Resize(ref mats, mats.Length + 1);
                mats[mats.Length - 1] = glowMaterial;
                r.sharedMaterials = mats;
                glowing.Add(new System.Collections.Generic.KeyValuePair<Renderer, ItemData>(r, item));
            }
        }

        void UpdateGlowPulse()
        {
            if (glowBlock == null) glowBlock = new MaterialPropertyBlock();
            for (int i = glowing.Count - 1; i >= 0; i--)
            {
                var r = glowing[i].Key;
                if (r == null) { glowing.RemoveAt(i); continue; }
                var rarity = glowing[i].Value.doHiem;
                float power = rarity == DoHiem.Legendary ? 1.2f : rarity == DoHiem.Epic ? 0.85f : 0.55f;
                power *= 0.85f + 0.15f * Mathf.Sin(Time.time * (rarity == DoHiem.Legendary ? 4f : 2f));
                int index = r.sharedMaterials.Length - 1;
                r.GetPropertyBlock(glowBlock, index);
                glowBlock.SetColor("_EmissionColor", ItemIcons.RarityColor(rarity) * power);
                r.SetPropertyBlock(glowBlock, index);
            }
        }
    }
}
