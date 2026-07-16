using Basic;
using Battle;
using ScriptsObject;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class ConstructFrame : MonoBehaviour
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
        private List<Button> buttons;
        [SerializeField]
        private List<GameObject> pages;
        [SerializeField]
        private IntEventSO pageButton;

        void Awake()
        {
            rectTransform = GetComponent<RectTransform>();
            rectTransform.anchoredPosition = position1;
            position = 1;
        }
        void Start()
        {
            Image image = GetComponent<Image>();
            image.alphaHitTestMinimumThreshold = 0.1f;
        }
        private void OnEnable()
        {
            moveFrame.OnEventRaised += StartMovement;
            cancelFrame.OnEventRaised += Cancel;
            pageButton.OnEventRaised += PageCut;
        }
        private void OnDisable()
        {
            moveFrame.OnEventRaised -= StartMovement;
            cancelFrame.OnEventRaised -= Cancel;
            pageButton.OnEventRaised -= PageCut;
        }

        private void PageCut(int id)
        {
            foreach (GameObject page in pages)
            {
                page.SetActive(false);
            }
            pages[id - 1].SetActive(true);
        }

        public void StartMovement(int conID)
        {
            if (movementCoroutine != null)
            {
                StopCoroutine(movementCoroutine);
            }
            position = 2;
            movementCoroutine = StartCoroutine(MoveUIElement(position2));
            InfoDisplay(conID);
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
                foreach (Button button in buttons)
                {
                    button.interactable = true;
                }
            }
        }

        public void InfoDisplay(int conID)
        {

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