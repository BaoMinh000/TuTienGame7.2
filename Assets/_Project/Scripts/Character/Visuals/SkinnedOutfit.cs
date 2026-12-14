using System.Collections.Generic;
using UnityEngine;

namespace TuTien
{
    /// <summary>
    /// Mặc áo/quần/giày/mũ dạng SkinnedMeshRenderer lấy từ một bộ model khác (vd SM_Ranger_Male) lên nhân vật,
    /// kể cả khi hai bộ xương KHÁC tên và KHÁC tư thế (vd bộ Ranger tay buông xuôi, nhân vật dạng chữ T).
    ///
    /// Cách làm: với mỗi xương của bộ đồ, tạo một "xương đại diện" (proxy) gắn vào xương Humanoid tương ứng của nhân vật.
    /// Proxy được đặt lệch sao cho khi nhân vật ở tư thế gốc thì bộ đồ ôm đúng thân người, sau đó proxy đi theo xương
    /// nên áo chuyển động theo animation. Không cần sửa mesh, không cần bật Read/Write.
    /// </summary>
    public class SkinnedOutfit
    {
        class Pair
        {
            public Transform proxy;
            public Matrix4x4 targetRestInv; // nghịch đảo tư thế gốc của xương nhân vật
            public Matrix4x4 sourcePosed;   // xương của bộ đồ sau khi bị ép về tư thế gốc của nhân vật
        }

        readonly List<Pair> pairs = new List<Pair>();
        GameObject holder;
        Vector3 hipsTarget, hipsSource;
        float heightScale = 1f;

        public GameObject Holder { get { return holder; } }

        public static string Normalize(string n)
        {
            if (n == null) return "";
            return n.Replace("(Clone)", "").Replace("Female", "X").Replace("Male", "X").Trim();
        }

        /// <summary>Trả về null nếu không mặc được (đã log lý do).</summary>
        public static SkinnedOutfit Create(Animator target, GameObject modelPrefab, string[] parts, string label)
        {
            if (target == null || modelPrefab == null) return null;
            if (target.avatar == null || !target.avatar.isHuman)
            {
                Debug.LogWarning("[Trang bị] Nhân vật không phải Humanoid nên không mặc được " + label);
                return null;
            }

            var src = Object.Instantiate(modelPrefab, Vector3.zero, Quaternion.identity);
            var srcAnim = src.GetComponentInChildren<Animator>(true);
            if (srcAnim == null || srcAnim.avatar == null || !srcAnim.avatar.isHuman)
            {
                Debug.LogWarning("[Trang bị] Model của " + label + " cần có Animator + Avatar Humanoid (đặt Rig > Humanoid trong FBX).");
                Kill(src);
                return null;
            }

            // 1. Chọn các mảnh cần dùng
            var chosen = new List<SkinnedMeshRenderer>();
            var all = src.GetComponentsInChildren<SkinnedMeshRenderer>(true);
            var names = new List<string>();
            foreach (var r in all)
            {
                names.Add(r.name);
                if (parts == null || parts.Length == 0) { chosen.Add(r); continue; }
                foreach (var p in parts)
                    if (Normalize(p) == Normalize(r.name)) { chosen.Add(r); break; }
            }
            if (chosen.Count == 0)
            {
                Debug.LogWarning("[Trang bị] " + label + ": không tìm thấy mảnh nào khớp 'modelParts'. Các mảnh có trong model: " + string.Join(", ", names));
                Kill(src);
                return null;
            }

            // 2. Ép bộ xương của bộ đồ về ĐÚNG tư thế gốc của nhân vật (tư thế Humanoid dùng chung)
            var rec = target.GetComponent<RestPoseRecorder>();
            var srcMap = new Dictionary<Transform, HumanBodyBones>();
            for (int i = 0; i < (int)HumanBodyBones.LastBone; i++)
            {
                var t = srcAnim.GetBoneTransform((HumanBodyBones)i);
                if (t != null && !srcMap.ContainsKey(t)) srcMap.Add(t, (HumanBodyBones)i);
            }
            if (rec != null && rec.hasPose)
            {
                var h = new HumanPoseHandler(srcAnim.avatar, srcAnim.transform);
                var pose = rec.pose;
                h.SetHumanPose(ref pose);
                h.Dispose();
            }
            else Debug.LogWarning("[Trang bị] Chưa có tư thế gốc của nhân vật (model không tạo qua CharacterVisual.Attach?). Bộ đồ có thể lệch tay.");

            var tRoot = target.transform;
            var sRoot = srcAnim.transform;

            // 3. Hips + chiều cao chân để căn vị trí & tỉ lệ
            var tHips = target.GetBoneTransform(HumanBodyBones.Hips);
            var sHips = srcAnim.GetBoneTransform(HumanBodyBones.Hips);
            if (tHips == null || sHips == null) { Kill(src); return null; }

            var o = new SkinnedOutfit();
            Matrix4x4 mtHips = Rest(rec, tHips, tRoot);
            Matrix4x4 msHips = sRoot.worldToLocalMatrix * sHips.localToWorldMatrix;
            o.hipsTarget = mtHips.GetColumn(3);
            o.hipsSource = msHips.GetColumn(3);
            float footT = FootY(target, rec, tRoot, o.hipsTarget.y);
            float footS = FootYPosed(srcAnim, sRoot, o.hipsSource.y);
            float legT = o.hipsTarget.y - footT, legS = o.hipsSource.y - footS;
            o.heightScale = (legT > 1e-4f && legS > 1e-4f) ? legT / legS : 1f;

            // 4. Gom các xương dùng tới, tạo proxy
            o.holder = new GameObject("Outfit_" + label);
            o.holder.transform.SetParent(tRoot, false);
            var proxyOf = new Dictionary<Transform, Transform>();

            Transform ProxyFor(Transform srcBone)
            {
                if (srcBone == null) srcBone = sHips;
                Transform px;
                if (proxyOf.TryGetValue(srcBone, out px)) return px;

                // tìm xương Humanoid gần nhất (đi dần lên xương cha) mà nhân vật cũng có
                Transform tgt = null;
                for (var c = srcBone; c != null; c = c.parent)
                {
                    HumanBodyBones hb;
                    if (srcMap.TryGetValue(c, out hb)) { tgt = target.GetBoneTransform(hb); if (tgt != null) break; }
                    if (c == sRoot) break;
                }
                if (tgt == null) tgt = tHips;

                var go = new GameObject("p_" + srcBone.name);
                px = go.transform;
                px.SetParent(tgt, false);
                proxyOf[srcBone] = px;
                o.pairs.Add(new Pair
                {
                    proxy = px,
                    targetRestInv = Rest(rec, tgt, tRoot).inverse,
                    sourcePosed = sRoot.worldToLocalMatrix * srcBone.localToWorldMatrix
                });
                return px;
            }

            foreach (var smr in chosen)
            {
                var sb = smr.bones;
                var nb = new Transform[sb.Length];
                for (int i = 0; i < sb.Length; i++) nb[i] = ProxyFor(sb[i]);
                smr.bones = nb;
                smr.rootBone = ProxyFor(smr.rootBone != null ? smr.rootBone : sHips);
                smr.updateWhenOffscreen = true; // bộ đồ ít mảnh, tránh bị cắt nhầm khi bounds lệch
                smr.transform.SetParent(o.holder.transform, false);
            }

            Kill(src); // bỏ phần còn lại của bộ model (xương gốc, các mảnh không dùng)
            return o;
        }

        static void Kill(GameObject src)
        {
            if (src == null) return;
            src.SetActive(false);   // không để lọt 1 khung hình ở gốc toạ độ
            Object.Destroy(src);
        }

        static Matrix4x4 Rest(RestPoseRecorder rec, Transform bone, Transform root)
        {
            return rec != null ? rec.RestOf(bone, root) : root.worldToLocalMatrix * bone.localToWorldMatrix;
        }

        static float FootY(Animator a, RestPoseRecorder rec, Transform root, float fallback)
        {
            float sum = 0; int n = 0;
            foreach (var hb in new[] { HumanBodyBones.LeftFoot, HumanBodyBones.RightFoot })
            {
                var t = a.GetBoneTransform(hb);
                if (t != null) { sum += Rest(rec, t, root).GetColumn(3).y; n++; }
            }
            return n > 0 ? sum / n : fallback * 0.1f;
        }

        static float FootYPosed(Animator a, Transform root, float fallback)
        {
            float sum = 0; int n = 0;
            foreach (var hb in new[] { HumanBodyBones.LeftFoot, HumanBodyBones.RightFoot })
            {
                var t = a.GetBoneTransform(hb);
                if (t != null) { sum += (root.worldToLocalMatrix * t.localToWorldMatrix).GetColumn(3).y; n++; }
            }
            return n > 0 ? sum / n : fallback * 0.1f;
        }

        /// <summary>Đặt/chỉnh lại độ khớp. Gọi lại được lúc đang Play để chỉnh modelPos/modelRot/modelScale.</summary>
        public void Apply(Vector3 posOffset, Vector3 rotEuler, float scaleMul)
        {
            if (scaleMul <= 0f) scaleMul = 1f;
            var H = Matrix4x4.Translate(hipsTarget + posOffset)
                  * Matrix4x4.Rotate(Quaternion.Euler(rotEuler))
                  * Matrix4x4.Scale(Vector3.one * (heightScale * scaleMul))
                  * Matrix4x4.Translate(-hipsSource);
            foreach (var p in pairs)
            {
                if (p.proxy == null) continue;
                var L = p.targetRestInv * H * p.sourcePosed;
                p.proxy.localPosition = L.GetColumn(3);
                p.proxy.localRotation = L.rotation;
                p.proxy.localScale = L.lossyScale;
            }
        }

        public void Dispose()
        {
            foreach (var p in pairs) if (p.proxy != null) Object.Destroy(p.proxy.gameObject);
            pairs.Clear();
            if (holder != null) Object.Destroy(holder);
        }
    }
}
