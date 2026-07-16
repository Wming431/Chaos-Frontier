using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Battle
{
    public class PSkillState : PBaseState
    {
        PlayerAnim playerAnim;
        Animator anim;
        public override void OnEnter(PlayerMovement playerMovement)
        {
            currentPlayer = playerMovement;
            currentPlayer.anim.SetTrigger("SkillAction");
            anim = currentPlayer.GetComponentInChildren<Animator>();
            playerAnim = currentPlayer.GetComponentInChildren<PlayerAnim>();

        }
        public override void StateUpdate()
        {
            if (playerAnim.moveStart != 0)
            {
                currentPlayer.controller.SimpleMove(Vector3.right * playerAnim.transform.localScale.x * currentPlayer.dodgeSpeed * playerAnim.moveStart * 1.5f * anim.speed);
                currentPlayer.staminaChange = -3f;
            }
            else
            {
                currentPlayer.staminaChange = 0f;
            }
        }
        public override void OnExit()
        {
            currentPlayer.strengthen = false;
            currentPlayer.staminaChange = 0f;
        }
    }
}

