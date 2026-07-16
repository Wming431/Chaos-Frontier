using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Battle
{
    public class PBattleState : PBaseState
    {
        Animator anim;
        PlayerAnim playerAnim;
        public override void OnEnter(PlayerMovement playerMovement)
        {
            currentPlayer = playerMovement;
            anim = currentPlayer.GetComponentInChildren<Animator>();
            playerAnim = currentPlayer.GetComponentInChildren<PlayerAnim>();
            anim.SetInteger("Attack", currentPlayer.attackOrder);
            anim.SetTrigger("IsAttack");
            if (currentPlayer.attackOrder != 3)
            {
                currentPlayer.attackOrder += 1;
            }
            else
            {
                currentPlayer.attackOrder = 1;
            }
            if (currentPlayer.mouseFace.x > 0)
            {
                playerAnim.transform.localScale = new Vector3(1, 1, 1);
            }
            if (currentPlayer.mouseFace.x < 0)
            {
                playerAnim.transform.localScale = new Vector3(-1, 1, 1);
            }
            currentPlayer.staminaChange = -10f;
            currentPlayer.speed = 0;
        }

        public override void StateUpdate()
        {

            if (playerAnim.moveStart != 0)
            {
                currentPlayer.MouseDirection();
                currentPlayer.controller.SimpleMove(currentPlayer.mouseMove_Vector3.normalized * currentPlayer.dodgeSpeed * playerAnim.moveStart * 1.5f * anim.speed);
                currentPlayer.staminaChange = -3f;
            }
            else
            {
                currentPlayer.staminaChange = 0f;
            }
        }
        public override void OnExit()
        {
            currentPlayer.staminaChange = 0f;
        }
    }
}