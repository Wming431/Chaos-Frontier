using ScriptsObject;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;

namespace MapSystem
{
    public class SettlementMovement : MonoBehaviour
    {
        [SerializeField]
        private UnityEvent<GameSceneSO> loadCurrentSettlement;
        [SerializeField]
        private UnityEvent<GameSceneSO,Vector3> fightCurrentSettlement;
        [SerializeField]
        private UnityEvent<Vector3> cameraMove;
        [SerializeField]
        private GameSceneSO gameScene;
        [SerializeField]
        internal bool occupy;
        [SerializeField]
        private List<Transform> transformStructure;
        [SerializeField]
        private Material materialGrey;
        [SerializeField]
        private Material materialOrange;
        [SerializeField]
        private float minSpeed;
        [SerializeField]
        private float maxSpeed;
        [SerializeField]
        private float boundary;
        private float clock;
        [SerializeField]
        internal int ID;
        private bool select;

        public void LoadCurrentSettlement()
        {
            cameraMove.Invoke(transform.position);
            StartCoroutine(LoadSettlement());
        }
        public IEnumerator LoadSettlement()
        {
            yield return new WaitForSeconds(0.5f);
            loadCurrentSettlement?.Invoke(gameScene);
        }
        public void FightCurrentSettlement(Vector3 direction)
        {
            if (occupy)
            {
                LoadCurrentSettlement();
                return;
            }
            Vector3 position = boundary * direction;
            cameraMove.Invoke(transform.position);
            StartCoroutine(FightSettlement(position));
        }
        public IEnumerator FightSettlement(Vector3 position)
        {
            yield return new WaitForSeconds(0.5f);
            fightCurrentSettlement?.Invoke(gameScene, position);
        }

        void Start()
        {
            occupy = FindAnyObjectByType<Basic.SquadSystem>().settlementOccupy[ID];
            clock = Random.Range(0, 2) * 2 - 1;
            foreach (Transform child in transform)
            {
                transformStructure.Add(child);
                child.GetComponent<Renderer>().material = occupy ? materialOrange : materialGrey;
            }
            minSpeed = 20f;
            maxSpeed = 80f;
        }
        void Update()
        {
            if (select)
            {
                FastTurning();
            }
            else if(occupy)
            {
                SlowTurning();
            }
        }

        public void SlowTurning()
        {
            for (int i = 0; i < transformStructure.Count; i++)
            {
                int a = i % 2 == 0 ? 1 : -1;
                transformStructure[i].Rotate(Vector3.up, minSpeed * a * clock * Time.deltaTime);
            }
        }

        public void FastTurning()
        {
            for (int i = 0; i < transformStructure.Count; i++)
            {
                int a = i % 2 == 0 ? 1 : -1;
                transformStructure[i].Rotate(Vector3.up, maxSpeed * a * clock * Time.deltaTime);
            }
        }

        public void Amplify()
        {
            transform.localScale = new Vector3(1.2f, 1.2f, 1.2f);
            select = true;
        }

        public void Reduce()
        {
            transform.localScale = Vector3.one;
            select = false;
        }
    }
}