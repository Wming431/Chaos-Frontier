using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace MapSystem
{
    public class InteractiveSystem : MonoBehaviour
    {
        [SerializeField]
        private InputManager inputManager;
        [SerializeField]
        private UnityEvent cancel;
        private Transform clickTransform;//鼠标指向的物体
        private Control input;
        private Transform settlementSurface;//当前选中的据点
        private Transform pointTransform;
        private bool isClick;
        [SerializeField] private int currentSquadID;
        [SerializeField] UnityEvent<int, int> squadMove;
        [SerializeField]
        private UnityEvent<int> squadFrameUp;
        [SerializeField]
        private UnityEvent<int> settlementFrameUp;
        [SerializeField] ScriptsObject.StringEventSO fightSettlement;
        [SerializeField]
        private UnityEvent tip;
        [SerializeField]
        private bool lockI = false;
        void Start()
        {
            currentSquadID = -1;
            input = inputManager.input;
            input.Share.Click.started += Click;
            input.Share.Click.canceled += Release;
            input.Share.Cancel.started += Cancel;
        }
        private void OnEnable()
        {
            fightSettlement.OnEventRaised += FightSettlement;
        }
        private void OnDisable()
        {
            input.Share.Click.started -= Click;
            input.Share.Click.canceled -= Release;
            input.Share.Cancel.started -= Cancel;
            fightSettlement.OnEventRaised -= FightSettlement;
        }

        private void FightSettlement(string buttonID)
        {
            if (buttonID != "FightSettlement") return;
            if (lockI) return;
            SettlementMovement settlement = settlementSurface.GetComponent<SettlementMovement>();
            if (currentSquadID != -1)
            {
                squadMove.Invoke(currentSquadID, settlement.ID);
                return;
            }
            if (settlement.occupy)
            {
                lockI = true;
                settlement.LoadCurrentSettlement();
                return;
            }
            tip.Invoke();    
        }

        private void Release(UnityEngine.InputSystem.InputAction.CallbackContext obj)
        {
            isClick = false;
        }

        private void Cancel(UnityEngine.InputSystem.InputAction.CallbackContext obj)
        {
            cancel.Invoke();
            if (settlementSurface != null)
            {
                settlementSurface.GetComponent<SettlementMovement>().Reduce();
                settlementSurface = null;
            }
            currentSquadID = -1;
        }

        private void Click(UnityEngine.InputSystem.InputAction.CallbackContext obj)
        {
            if (clickTransform == null) return;
            if (lockI) return;
            isClick = true;
            if (clickTransform.tag == "Settlement")
            {
                SettlementMovement settlement = clickTransform.GetComponent<SettlementMovement>();
                if (settlementSurface == clickTransform)
                {
                    if (currentSquadID != -1)
                    {
                        //选中小队再次点击据点进行移动
                        squadMove.Invoke(currentSquadID, settlement.ID);
                    }
                    else if(settlement.occupy)
                    {
                        lockI = true;
                        settlement.LoadCurrentSettlement();
                    }
                }
                else
                {
                    if (settlementSurface != null)
                    {
                        //结束取消选中据点的快速旋转
                        settlementSurface.GetComponent<SettlementMovement>().Reduce();
                    }

                    settlementSurface = clickTransform;
                    settlementFrameUp.Invoke(settlement.ID);
                    settlement.Amplify();

                    if (currentSquadID != -1)
                    {
                        //向其他据点的箭头前进波浪特效
                    }
                }
            }
            if (clickTransform.tag == "Profile")
            {
                currentSquadID = clickTransform.GetChild(0).GetComponent<SpriteRenderer>().sortingOrder;
                squadFrameUp?.Invoke(currentSquadID);
            }
        }

        void Update()
        {
            if (lockI) return;
            if (clickTransform = inputManager.GetSelectTransform())
            {
                if (clickTransform.tag == "Settlement" && clickTransform != settlementSurface)
                {
                    clickTransform.GetComponent<SettlementMovement>().FastTurning();
                }

                if (pointTransform != null && (pointTransform != clickTransform || isClick))
                {
                    pointTransform.localScale = Vector3.one;
                    pointTransform = null;
                }
                if (clickTransform.tag == "Settlement" && !isClick)
                {
                    pointTransform = clickTransform;
                    if (pointTransform.localScale == Vector3.one)
                        clickTransform.localScale = new Vector3(1.2f, 1.2f, 1.2f);
                }
                if (clickTransform.tag == "Profile" && !isClick)
                {
                    pointTransform = clickTransform;
                    if (pointTransform.localScale == Vector3.one)
                        clickTransform.localScale = new Vector3(1.2f, 1.2f, 1.2f);
                }

            }
        }
    }

}
