using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Battle
{
    public class PStruckState : PBaseState
    {
        float waitTime;
        PlayerAnim playerAnim;
        Vector3 vector3;
        public override void OnEnter(PlayerMovement playerMovement)
        {
            currentPlayer = playerMovement;
            playerAnim = currentPlayer.GetComponentInChildren<PlayerAnim>();
            playerAnim.Skin_F(1);
            vector3 = currentPlayer.transform.position - currentPlayer.GetComponent<Health>().damagePosition;
            if (vector3.x > 0)
            {
                playerAnim.transform.localScale = new Vector3(-1, 1, 1);
            }
            if (vector3.x < 0)
            {
                playerAnim.transform.localScale = new Vector3(1, 1, 1);
            }
            waitTime = currentPlayer.health.struckTime;
            currentPlayer.anim.SetTrigger("Struck");
            currentPlayer.actionEnd = -1;
            currentPlayer.attackOrder = 1;
            currentPlayer.staminaChange = 0;
        }

        public override void StateUpdate()
        {
            waitTime -= Time.deltaTime;
            currentPlayer.controller.SimpleMove(vector3.normalized * currentPlayer.dodgeSpeed * waitTime * waitTime * 6);
            if (waitTime <= 0)
            {
                currentPlayer.anim.SetTrigger("Idle");
                currentPlayer.SwitchState(PlayerState.Idle);
            }
        }
        public override void OnExit()
        {
            currentPlayer.actionEnd = 0;
        }
    }
}

