using BuildingSystem;
using ScriptsObject;
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Events;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.SceneManagement;

namespace Basic
{
    public class SceneLoader : MonoBehaviour
    {
        [SerializeField]
        private AssetReference initialScene;
        [SerializeField]
        private GameObject objectPlacerPrefab;
        [SerializeField]
        private SceneLoadEventSO settlementEventSO;
        [SerializeField]
        private SettlementFightEventSO fightSettlementEventSO;
        [SerializeField]
        private StringEventSO buttonEventSO;
        [SerializeField]
        private GameSceneSO[] settlement;
        [SerializeField]
        private int currentStructure;
        [SerializeField]
        private GameSceneSO currentSettlement;
        [SerializeField]
        private UnityEvent<Vector3> setInitialPosition;
        [SerializeField]
        private UnityEvent<int> switchSystem;
        [SerializeField]
        private UnityEvent<int> sceneCut;
        private bool lockC = false;
        [SerializeField]
        private Transform GI2;
        private void Awake()
        {
            currentSettlement = settlement[0];
            currentSettlement.sceneReference.LoadSceneAsync(LoadSceneMode.Additive);
        }
        private void OnEnable()
        {
            settlementEventSO.OnEventRaised += OnLoadSettlementEvent;
            fightSettlementEventSO.onEventRaised += OnLoadFightSettlementEvent;
            buttonEventSO.OnEventRaised += ButtonEvent;
        }

        private void OnDisable()
        {
            settlementEventSO.OnEventRaised -= OnLoadSettlementEvent;
            fightSettlementEventSO.onEventRaised -= OnLoadFightSettlementEvent;
            buttonEventSO.OnEventRaised -= ButtonEvent;
        }

        private void ButtonEvent(string type)
        {
            if (type == "Exit")
            {
                lockC = true;
                StartCoroutine(Exit());
                GI2.SetAsFirstSibling();
                sceneCut.Invoke(0);
            }
        }
        private IEnumerator Exit()
        {
            yield return new WaitForSeconds(1f);
            Addressables.LoadSceneAsync(initialScene);
        }
        private IEnumerator CutSettlementStrucure(int Structure)
        {
            yield return new WaitForSeconds(1f);
            currentStructure = Structure;
            switchSystem.Invoke(Structure);
            sceneCut.Invoke(1);
        }

        private void OnLoadFightSettlementEvent(GameSceneSO locationToload, Vector3 position)
        {
            if (locationToload == currentSettlement)
            {
                switchSystem.Invoke(2);
                setInitialPosition?.Invoke(position);
                currentStructure = 2;
                return;
            }
            if (lockC) return;
            lockC = true;
            sceneCut.Invoke(0);
            StartCoroutine(LoadFightSettlementRoutine(locationToload, position));
        }
        private void OnLoadSettlementEvent(GameSceneSO locationToload)
        {
            if (locationToload == currentSettlement)
            {
                return;
            }
            if (lockC) return;
            lockC = true;
            sceneCut.Invoke(0);
            StartCoroutine(LoadSettlementRoutine(locationToload));
        }
        private IEnumerator LoadSettlementRoutine(GameSceneSO locationToLoad)
        {
            yield return new WaitForSeconds(1f);
            Resources.UnloadUnusedAssets();
            AsyncOperationHandle<SceneInstance> sceneHandle1 = currentSettlement.sceneReference.UnLoadScene();
            currentSettlement = locationToLoad;
            yield return sceneHandle1;
            AsyncOperationHandle<SceneInstance> sceneHandle2 = currentSettlement.sceneReference.LoadSceneAsync(LoadSceneMode.Additive);
            yield return sceneHandle2;

            if (currentSettlement != settlement[0])
            {
                currentStructure = 1;
                ProductionSystem.instance.SetCurrentChange();
                ProductionSystem.instance.CurrentUIUpdate();
            }
            else
            {
                currentStructure = 0;
                ProductionSystem.instance.MapUIUpdate();
            }
            yield return null;
            sceneCut.Invoke(1);
            lockC = false;
        }
        private IEnumerator LoadFightSettlementRoutine(GameSceneSO locationToLoad, Vector3 position)
        {
            yield return new WaitForSeconds(1f);
            Resources.UnloadUnusedAssets();
            AsyncOperationHandle<SceneInstance> sceneHandle1 = currentSettlement.sceneReference.UnLoadScene();
            currentSettlement = locationToLoad;
            yield return sceneHandle1;
            AsyncOperationHandle<SceneInstance> sceneHandle2 = currentSettlement.sceneReference.LoadSceneAsync(LoadSceneMode.Additive);
            yield return sceneHandle2;

            switchSystem.Invoke(2);
            setInitialPosition?.Invoke(position);
            currentStructure = 2;
            yield return null;
            sceneCut.Invoke(1);
            lockC = false;
        }

        public bool StructureJudgment(int a)
        {
            if (a == currentStructure) return true;
            return false;
        }
    }
}

