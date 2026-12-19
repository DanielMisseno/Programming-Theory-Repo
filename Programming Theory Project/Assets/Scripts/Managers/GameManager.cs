using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Managers
{
    public partial class GameManager : MonoBehaviour
    {
        public string playerName;
    }

    public partial class GameManager : MonoBehaviour
    {
        [AutoStaticsCleanup]
        public static GameManager Instance { get; private set; }

        private void Awake()
        {
            if (Instance != null)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }
}
