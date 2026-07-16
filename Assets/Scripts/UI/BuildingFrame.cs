using Battle;
using ScriptsObject;
using System;
using System.Collections;
using TMPro;
using UnityEngine;

namespace UI
{
    public class BuildingFrame : MonoBehaviour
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
        [SerializeField] private BuildingEventSO moveFrame;
        [SerializeField] private VoidEventSO cancelFrame;

        [SerializeField]
        private ObjectDataBaseSO data;
        [SerializeField]
        private TMP_Text text_Info;
        private BuildingMovement building;
        [SerializeField]
        private StringEventSO buttonEvent;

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
            buttonEvent.OnEventRaised += Button;
        }
        private void OnDisable()
        {
            moveFrame.OnEventRaised -= StartMovement;
            cancelFrame.OnEventRaised -= Cancel;
            buttonEvent.OnEventRaised -= Button;
        }

        private void Button(string type)
        {
            if (type == "Remove")
            {
                if (building == null) return;
                
            }
        }

        public void StartMovement(BuildingMovement building)
        {
            if (movementCoroutine != null)
            {
                StopCoroutine(movementCoroutine);
            }
            position = 2;
            rectTransform.anchoredPosition = position1;
            this.building = building; 
            movementCoroutine = StartCoroutine(MoveUIElement(position2));
            InfoDisplay(building);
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
            building = null;
        }

        public void InfoDisplay(BuildingMovement building)
        {
            int id = building.ID;
            int health = (int)building.GetComponent<Health>().health;
            int maxHealth = (int)building.GetComponent<Health>().maxHealth;
            string info = data.objectData[id].Name_C + "\n耐久：" + health + "/" + maxHealth;
            if (data.objectData[id].ObjectProduction.Count != 0)
            {
                info += "\n产出\n";
                foreach (ObjectProduction objectProduction in data.objectData[id].ObjectProduction)
                {
                    info += SwitchType(objectProduction.type) + "：";
                    info += objectProduction.production + "\n";
                }
            }
            text_Info.text = info;
        }

        public string SwitchType(int id)
        {
            var type = id switch
            {
                1 => "食材",
                2 => "木材",
                3 => "铁矿",
                4 => "暗体",
                5 => "石材",
                6 => "器械",
                _ => null
            };
            return type;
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