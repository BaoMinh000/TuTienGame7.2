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
        bool built, stopped;
        int count;
        readonly float[] weights = new float[3];
        EnemyAI ai;
        CharacterCombat combat;

        public void Setup(GameObject model, MonsterData d)
        {
            if (model == null || d == null) return;
            var animator = model.GetComponentInChildren<Animator>();
            if (animator == null) animator = model.AddComponent<Animator>();
            animator.applyRootMotion = false;
            animator.runtimeAnimatorController = null;

            var clips = new[] { d.clipDung, d.clipDi != null ? d.clipDi : d.clipDung, d.clipChay != null ? d.clipChay : d.clipDi };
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
            if (ai == null) ai = GetComponent<EnemyAI>();
            if (combat == null) combat = GetComponent<CharacterCombat>();
            if (combat != null && !combat.IsAlive) { graph.Stop(); stopped = true; return; }

            float speed = ai != null ? ai.CurrentSpeed : 0f;
            float runAt = ai != null ? ai.moveSpeed * 0.7f : 2.2f;
            int want = speed < 0.05f ? 0 : (speed < runAt ? 1 : 2);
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
