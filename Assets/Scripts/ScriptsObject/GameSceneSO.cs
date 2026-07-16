using UnityEngine;
using UnityEngine.AddressableAssets;

namespace ScriptsObject
{
    [CreateAssetMenu(menuName = "Game Scene/GameSceneSO")]
    public class GameSceneSO : ScriptableObject
    {
        [SerializeField]
        private SceneType sceneType;
        public AssetReference sceneReference;
    }
}
