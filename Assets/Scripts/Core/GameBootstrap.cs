using UnityEngine;

namespace TacticalDrill.Core
{
    /// <summary>
    /// 原型启动入口。正式版本中角色、相机、UI 和 AI 由场景预制体组合；
    /// 这里保留集中初始化位置，便于后续替换为 Addressables 或场景流程。
    /// </summary>
    public class GameBootstrap : MonoBehaviour
    {
        [SerializeField] private GameConfig config;

        public GameConfig Config => config;

        private void Awake()
        {
            if (config == null)
            {
                Debug.LogWarning("[TacticalDrill] GameConfig 未分配，请在场景或预制体中配置。");
            }

            Application.targetFrameRate = 60;
            QualitySettings.vSyncCount = 0;
        }
    }
}
