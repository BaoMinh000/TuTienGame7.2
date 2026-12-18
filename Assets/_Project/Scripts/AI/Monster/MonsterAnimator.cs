using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace TuTien
{
    /// <summary>
    /// Chạy animation đứng / đi / chạy cho quái bằng clip lấy thẳng từ FBX (Playables),
    /// nên không cần dựng Animator Controller cho từng con thú. Đánh và chết vẫn do
    /// CharacterAnimationController xử lý bằng hiệu ứng thủ tục.
    /// </summary>
    public class MonsterAnimator : MonoBehaviour
    {
        PlayableGraph graph;
        AnimationMixerPlayable mixer;
        bool built, stopped, looked;
        int count;
        readonly float[] weights = new float[3];
        EnemyAI ai;
        CharacterCombat combat;

        float runAt = 2.2f, speed, smoothSpeed;
        Vector3 lastPos;

        public void Setup(GameObject model, MonsterData d)
        {
            if (d == null) return;
            Setup(model, d.clipDung, d.clipDi, d.clipChay, 0f);
        }

        /// <summary>Dùng chung cho quái và linh thú. runAtSpeed = tốc độ (m/s) từ đó chuyển sang clip chạy; 0 = tự tính.</summary>
        public void Setup(GameObject model, AnimationClip dung, AnimationClip di, AnimationClip chay, float runAtSpeed)
        {
            if (model == null) return;
            if (runAtSpeed > 0f) runAt = runAtSpeed;
            lastPos = transform.position;
            var animator = model.GetComponentInChildren<Animator>();
            if (animator == null) animator = model.AddComponent<Animator>();
            animator.applyRootMotion = false;
            animator.runtimeAnimatorController = null;

            var clips = new[] { dung, di != null ? di : dung, chay != null ? chay : di };
            if (clips[0] == null) clips[0] = clips[1];
            if (clips[1] == null) return;
            if (clips[2] == null) clips[2] = clips[1];
            count = 3;

            graph = PlayableGraph.Create("Monster_" + name);
            graph.SetTimeUpdateMode(DirectorUpdateMode.GameTime);
            var output = AnimationPlayableOutput.Create(graph, "Anim", animator);
            mixer = AnimationMixerPlayable.Create(graph, count);
            for (int i = 0; i < count; i++)
            {
                var cp = AnimationClipPlayable.Create(graph, clips[i]);
                graph.Connect(cp, 0, mixer, i);
            }
            weights[0] = 1f;
            for (int i = 0; i < count; i++) mixer.SetInputWeight(i, weights[i]);
            output.SetSourcePlayable(mixer);
            graph.Play();
            built = true;
        }

        void Update()
        {
            if (!built || stopped) return;
            if (!looked) { ai = GetComponent<EnemyAI>(); combat = GetComponent<CharacterCombat>(); looked = true; }
            if (combat != null && !combat.IsAlive) { graph.Stop(); stopped = true; return; }

            float spd, run;
            if (ai != null) { spd = ai.CurrentSpeed; run = ai.moveSpeed * 0.7f; }
            else
            {
                // Không có EnemyAI (vd linh thú): suy ra tốc độ từ quãng đường di chuyển
                Vector3 p = transform.position;
                float dt = Mathf.Max(Time.deltaTime, 0.0001f);
                float inst = new Vector2(p.x - lastPos.x, p.z - lastPos.z).magnitude / dt;
                lastPos = p;
                smoothSpeed = Mathf.Lerp(smoothSpeed, inst, Mathf.Clamp01(dt * 8f));
                spd = smoothSpeed; run = runAt;
            }
            speed = spd;
            int want = spd < 0.15f ? 0 : (spd < run ? 1 : 2);
            float k = Time.deltaTime * 6f;
            for (int i = 0; i < count; i++)
            {
                weights[i] = Mathf.MoveTowards(weights[i], i == want ? 1f : 0f, k);
                mixer.SetInputWeight(i, weights[i]);
            }
        }

        void OnDestroy()
        {
            if (graph.IsValid()) graph.Destroy();
        }
    }
}
