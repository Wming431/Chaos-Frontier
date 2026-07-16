using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Battle
{
    public class PIdleState : PBaseState
    {
        PlayerAnim playerAnim;
        Animator anim;
        Vector3 vector3;
        float waitTime;
        public override void OnEnter(PlayerMovement playerMovement)
        {
            currentPlayer = playerMovement;
            playerAnim = currentPlayer.GetComponentInChildren<PlayerAnim>();
            anim = currentPlayer.GetComponentInChildren<Animator>();
            anim.SetTrigger("Idle");
            playerAnim.moveStart = 0;
            currentPlayer.actionEnd = 1;
            waitTime = 0.3f;//重置普攻段数等待时间
        }

        public override void StateUpdate()
        {

            if (waitTime <= 0)
            {
                currentPlayer.attackOrder = 1;
            }
            else
            {
                waitTime -= Time.deltaTime;
            }
            vector3 = new Vector3(currentPlayer.p_Vector2.x, 0, currentPlayer.p_Vector2.y);
            if (currentPlayer.p_Vector2 != new Vector2(0, 0))
            {
                if (currentPlayer.isShift == 1 && currentPlayer.stamina > currentPlayer.maxStamina / 4)
                {
                    currentPlayer.speed = Mathf.MoveTowards(currentPlayer.speed, currentPlayer.maxSpeed, currentPlayer.acSpeed * Time.deltaTime);
                    currentPlayer.staminaChange = -12f;
                }
                else
                {
                    currentPlayer.speed = Mathf.MoveTowards(currentPlayer.speed, currentPlayer.minSpeed, currentPlayer.acSpeed * Time.deltaTime);
                    currentPlayer.staminaChange = -2f;
                }
            }
            else
            {
                currentPlayer.speed = Mathf.MoveTowards(currentPlayer.speed, 0, currentPlayer.acSpeed * Time.deltaTime);
                currentPlayer.staminaChange = 0;
            }
            currentPlayer.controller.SimpleMove(vector3 * currentPlayer.speed);
            anim.SetFloat("MoveSpeed", currentPlayer.speed);

            if (vector3.z > 0)
            {
                playerAnim.Skin_B(1);
            }
            if (vector3.z < 0)
            {
                playerAnim.Skin_F(1);
            }
            if (vector3.x > 0)
            {
                playerAnim.transform.localScale = new Vector3(1, 1, 1);
            }
            if (vector3.x < 0)
            {
                playerAnim.transform.localScale = new Vector3(-1, 1, 1);
            }
        }
        public override void OnExit()
        {
            currentPlayer.staminaChange = 0;
        }
    }
}

