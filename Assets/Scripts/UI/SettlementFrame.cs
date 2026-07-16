using Basic;
using Battle;
using ScriptsObject;
using System.Collections;
using TMPro;
using UnityEngine;

namespace UI
{
    public class SettlementFrame : MonoBehaviour
    {
        [Header("动画设置")]
        [SerializeField] private float animationDuration;
        [SerializeField]
        private AnimationCurve movementCurve =
            new(new Keyframe(0, 0), new Keyframe(1, 1));

        private RectTransform rectTransform;
        private Coroutine movementCoroutine;
        [SerializeField] private Vector2 position1;
        [SerializeField] private Vector2 position2;
        internal int position;
        [SerializeField] private IntEventSO moveFrame;
        [SerializeField] private VoidEventSO cancelFrame;

        [SerializeField]
        private MapDataBaseSO mapData;
        [SerializeField]
        private TMP_Text text_Name;
        [SerializeField]
        private TMP_Text text_State;
        [SerializeField]
        private TMP_Text text_Pop;
        [SerializeField]
        private TMP_Text text_Building;

        void Awake()
        {
            rectTransform = GetComponent<RectTransform>();
            rectTransform.anchoredPosition = position1;
            position = 1;
        }
        private void OnEnable()
        {
            moveFrame.OnEventRaised += StartMovement;
            cancelFrame.OnEventRaised += Cancel;
        }
        private void OnDisable()
        {
            moveFrame.OnEventRaised -= StartMovement;
            cancelFrame.OnEventRaised -= Cancel;
        }
        public void StartMovement(int squadID)
        {
            if (movementCoroutine != null)
            {
                StopCoroutine(movementCoroutine);
            }
            position = 2;
            rectTransform.anchoredPosition = position1;
            movementCoroutine = StartCoroutine(MoveUIElement(position2));
            InfoDisplay(squadID);
        }
        public void Cancel()
        {
            if (movementCoroutine != null)
            {
                StopCoroutine(movementCoroutine);
            }
            if (position == 2)
            {
                movementCoroutine = StartCoroutine(MoveUIElement(position1));
                position = 1;
            }
        }

        public void InfoDisplay(int settlementID)
        {
            SettlementData data = mapData.settlementData[settlementID];
            if (data == null) return;
            text_Name.text = data.Name;
            bool occupy = SquadSystem.instance.settlementOccupy[settlementID];
            text_State.text = "状态：" + (occupy ? "已占领" : "未知" );
            if (occupy)
            {
                ObjectPlacerData objectData = (ObjectPlacerData)DataManager.instance.Load(data.Name + "Object");
                if (objectData != null)
                {
                    text_Pop.text = "人口：敬请期待";
                    text_Building.text = "建筑：" + objectData.iDSaved.Count;
                }
                else
                {
                    text_Pop.text = "人口：敬请期待";
                    text_Building.text = "建筑：暂无数据";
                }

            }
            else
            {
                text_Pop.text = "敌人：暂无数据";
                text_Building.text = "建筑：暂无数据";
            }
        }

        /// <summary>
        /// 以曲线速度展开窗口到指定位置
        /// </summary>
        /// <param name="endPos"></param>
        /// <returns></returns>
        private IEnumerator MoveUIElement(Vector2 endPos)
        {
            Vector2 startPos = rectTransform.anchoredPosition;
            float elapsedTime = 0f;

            while (elapsedTime < animationDuration)
            {
                float t = movementCurve.Evaluate(elapsedTime / animationDuration);

                rectTransform.anchoredPosition = Vector2.Lerp(startPos, endPos, t);

                elapsedTime += Time.deltaTime;
                yield return null;
            }
            rectTransform.anchoredPosition = endPos;
            movementCoroutine = null;
        }
    }
}