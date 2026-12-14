using System.Collections.Generic;
using UnityEngine;

namespace TuTien
{
    /// <summary>
    /// Chụp "tư thế gốc" của model nhân vật ngay lúc vừa tạo (trước khi Animator chạy lần đầu).
    /// SkinnedOutfit cần tư thế này để cho áo/quần/giày của một bộ model KHÁC khớp vào bộ xương của nhân vật.
    /// Được gọi tự động trong CharacterVisual.Attach.
    /// </summary>
    public class RestPoseRecorder : MonoBehaviour
    {
        /// <summary>Ma trận của từng Transform so với Animator root, lúc còn ở tư thế gốc.</summary>
        public readonly Dictionary<Transform, Matrix4x4> rootRelative = new Dictionary<Transform, Matrix4x4>();
        public HumanPose pose;
        public bool hasPose;

        public static void Capture(GameObject model)
        {
            if (model == null) return;
            var a = model.GetComponentInChildren<Animator>(true);
            if (a == null || a.avatar == null || !a.avatar.isHuman) return;
            var rec = a.GetComponent<RestPoseRecorder>();
            if (rec == null) rec = a.gameObject.AddComponent<RestPoseRecorder>();
            rec.Record(a);
        }

        void Record(Animator a)
        {
            rootRelative.Clear();
            var root = a.transform;
            var inv = root.worldToLocalMatrix;
            foreach (var t in root.GetComponentsInChildren<Transform>(true))
                rootRelative[t] = inv * t.localToWorldMatrix;

            var handler = new HumanPoseHandler(a.avatar, root);
            pose = new HumanPose();
            handler.GetHumanPose(ref pose);
            handler.Dispose();
            hasPose = true;
        }

        /// <summary>Ma trận (so với root) của bone ở tư thế gốc; nếu chưa chụp thì lấy tư thế hiện tại.</summary>
        public Matrix4x4 RestOf(Transform bone, Transform root)
        {
            Matrix4x4 m;
            if (rootRelative.TryGetValue(bone, out m)) return m;
            return root.worldToLocalMatrix * bone.localToWorldMatrix;
        }
    }
}
