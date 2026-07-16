using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Battle
{
    public class PDodgeState : PBaseState
    {
        PlayerAnim playerAnim;
        Vector3 move_Vector3;
        float shadowTime;
        bool strengthen;
        public override void OnEnter(PlayerMovement playerMovement)
        {
            currentPlayer = playerMovement;
            playerAnim = currentPlayer.GetComponentInChildren<PlayerAnim>();
            currentPlayer.MouseDirection();
            move_Vector3 = currentPlayer.move_Vector3;
            if (currentPlayer.stamina >= currentPlayer.maxStamina / 2)
            {
                if (currentPlayer.mouseFace.x > 0)
                {
                    playerAnim.transform.localScale = new Vector3(1, 1, 1);
                }
                if (currentPlayer.mouseFace.x < 0)
                {
                    playerAnim.transform.localScale = new Vector3(-1, 1, 1);
                }
                if (move_Vector3.x * currentPlayer.mouseMove_Vector3.x > 0)
                {
                    currentPlayer.anim.SetFloat("Direction", 1);
                }
                if (move_Vector3.x * currentPlayer.mouseMove_Vector3.x < 0)
                {
                    currentPlayer.anim.SetFloat("Direction", 0);
                }
                if (move_Vector3.x * currentPlayer.mouseMove_Vector3.x == 0)
                {
                    if (currentPlayer.mouseMove_Vector3.z * move_Vector3.z > 0)
                    {
                        currentPlayer.anim.SetFloat("Direction", 1);
                    }
                    else
                    {
                        currentPlayer.anim.SetFloat("Direction", 0);
                    }
                }
                if (currentPlayer.mouseMove_Vector3.x * move_Vector3.x * move_Vector3.z > 0)
                {
                    playerAnim.Skin_B(1);
                }
                else
                {
                    if (move_Vector3.x == 0)
                    {
                        if (currentPlayer.mouseMove_Vector3.z > 0)
                        {
                            playerAnim.Skin_B(1);
                        }
                        else
                        {
                            playerAnim.Skin_F(1);
                        }
                    }
                    else
                    {
                        playerAnim.Skin_F(1);
                    }
                }
                currentPlayer.anim.SetTrigger("Dodge");
                strengthen = true;
                currentPlayer.staminaChange = -4f;
            }//闪避初始方向与状态
            else
            {
                if (move_Vector3.x > 0)
                {
                    playerAnim.transform.localScale = new Vector3(1, 1, 1);
                }
                if (move_Vector3.x < 0)
                {
                    playerAnim.transform.localScale = new Vector3(-1, 1, 1);
                }
                if (move_Vector3.z > 0)
                {
                    playerAnim.Skin_B(1);
                }
                else
                {
                    playerAnim.Skin_F(1);
                }
                currentPlayer.anim.SetTrigger("Roll");
                strengthen = false;
                currentPlayer.staminaChange = -2f;
                currentPlayer.speed = currentPlayer.maxSpeed;
            }//翻滚初始方向与状态
        }

        public override void StateUpdate()
        {
            shadowTime -= Time.deltaTime;
            if (playerAnim.dodgeStart != 0)
            {
                currentPlayer.controller.SimpleMove(move_Vector3 * currentPlayer.dodgeSpeed * playerAnim.dodgeStart * 5);
                if (strengthen)
                {
                    currentPlayer.GetComponent<CapsuleCollider>().enabled = false;
                    if (shadowTime < 0)
                    {
                        currentPlayer.CreateShadow();
                        shadowTime = 0.05f;
                    }
                }
            }

        }
        public override void OnExit()
        {
            currentPlayer.staminaChange = 0;
        }
    }
}
