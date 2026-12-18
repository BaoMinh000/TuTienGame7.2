using UnityEngine;
using UnityEngine.SceneManagement;

namespace TuTien
{
    public abstract class Singleton<T> : MonoBehaviour where T : MonoBehaviour
    {
        static T _instance;
        static bool _quitting;

        public static bool HasInstance { get { return _instance != null; } }

        public static T Instance
        {
            get
            {
                if (_quitting) return null;
                if (_instance == null)
                {
                    _instance = FindAnyObjectByType<T>();
                    if (_instance == null)
                    {
                        var go = new GameObject(typeof(T).Name);
                        // Đang ở Bí Cảnh (scene phụ là scene active): singleton mới tạo phải nằm ở scene chính, không bị gỡ cùng Bí Cảnh
                        if (SceneRoute.HasWorld && go.scene != SceneRoute.World) SceneManager.MoveGameObjectToScene(go, SceneRoute.World);
                        _instance = go.AddComponent<T>();
                    }
                }
                return _instance;
            }
        }

        protected virtual void Awake()
        {
            _quitting = false;
            if (_instance != null && _instance != this) { Destroy(gameObject); return; }
            _instance = this as T;
        }

        protected virtual void OnDestroy() { if (_instance == this) _instance = null; }
        protected virtual void OnApplicationQuit() { _quitting = true; }
    }
}
