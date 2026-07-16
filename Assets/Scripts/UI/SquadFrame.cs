using Basic;
using ScriptsObject;
using System.Collections;
using TMPro;
using UnityEngine;

namespace UI
{
    public class SquadFrame : MonoBehaviour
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
        private EliteDataBaseSO eliteDataBase;
        [SerializeField]
        private TMP_Text text_Name;
        [SerializeField]
        private TMP_Text text_Health;
        [SerializeField]
        private TMP_Text text_Armor;
        [SerializeField]
        private TMP_Text text_Dimatter;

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

        public void InfoDisplay(int squadID)
        {
            EliteData elite = eliteDataBase.eliteData[SquadSystem.instance.squads[squadID].eliteID];
            SquadData data = (SquadData)DataManager.instance.Load(elite.Prefab.GetComponent<DataDefinition>().ID);
            if (data == null) return;

            text_Name.text = elite.Name + "小队";
            text_Health.text = "生命：" + (int)data.health + "/" + elite.MaxHealth;
            text_Armor.text = "护甲：" + (int)data.armor + "/" + elite.MaxArmor;
            text_Dimatter.text = "暗体：" + (int)data.dimatter + "/" + elite.MaxDimatter;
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