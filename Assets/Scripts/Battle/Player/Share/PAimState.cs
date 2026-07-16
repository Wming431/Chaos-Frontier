using CameraBehavior;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Battle
{
    public class PAimState : PBaseState//非标准状态机
    {
        PlayerAnim playerAnim;
        AimBarStrengthen aimBar;
        Animator anim;
        CameraFollow cameraFollow;
        float waitTime;
        float waitTime2;
        float fullTime;
        public override void OnEnter(PlayerMovement playerMovement)
        {
            currentPlayer = playerMovement;
            playerAnim = currentPlayer.GetComponentInChildren<PlayerAnim>();
            aimBar = currentPlayer.transform.GetChild(1)?.GetComponent<AimBarStrengthen>();
            anim = currentPlayer.GetComponentInChildren<Animator>();
            cameraFollow = currentPlayer.GetComponentInChildren<CameraFollow>();
            playerAnim.Skin_F(1);
            currentPlayer.anim.SetInteger("SkillType", (int)currentPlayer.input.Player.Skill.ReadValue<float>() - 1);
            currentPlayer.anim.SetTrigger("Skill");
            waitTime = 0;
            waitTime2 = 0;
            fullTime = currentPlayer.skillAimTime[(int)currentPlayer.input.Player.Skill.ReadValue<float>() - 1];
            playerAnim.transform.localScale = aimBar.transform.localScale = new Vector3(1, 1, 1);
            if (currentPlayer.mouseFace.x < 0 && currentPlayer.input.Player.Skill.ReadValue<float>() != 1)
            {
                playerAnim.transform.localScale = aimBar.transform.localScale = new Vector3(-1, 1, 1);
            }
            aimBar.transform.localRotation = Quaternion.Euler(0, 0, 0);
            aimBar.gameObject.SetActive(true);
            cameraFollow.SetHeight(80);
        }

        public override void StateUpdate()
        {
            waitTime += Time.deltaTime;
            if (playerAnim.moveStart != 0)
            {
                currentPlayer.controller.SimpleMove(Vector3.right * playerAnim.transform.localScale.x * currentPlayer.dodgeSpeed * playerAnim.moveStart * 1.5f * anim.speed);
                currentPlayer.staminaChange = -5f;
            }
            else
            {
                currentPlayer.staminaChange = -2f;
            }
            if (currentPlayer.input.Player.Skill.ReadValue<float>() == 1)
            {
                float angle = Vector2.SignedAngle(Vector2.right, currentPlayer.mouseFace);
                aimBar.transform.localRotation = Quaternion.Euler(0, -angle, 0);
            }
            else
            {
                if (currentPlayer.mouseFace.x > 0)
                {
                    aimBar.transform.localScale = new Vector3(1, 1, 1);
                }
                if (currentPlayer.mouseFace.x < 0)
                {
                    aimBar.transform.localScale = new Vector3(-1, 1, 1);
                }
            }
            if (currentPlayer.mouseFace.x > 0)
            {
                playerAnim.transform.localScale = new Vector3(1, 1, 1);
            }
            if (currentPlayer.mouseFace.x < 0)
            {
                playerAnim.transform.localScale = new Vector3(-1, 1, 1);
            }
            if (currentPlayer.input.Player.Skill.ReadValue<float>() == 0)
            {

                if (waitTime > fullTime)
                {
                    if (waitTime2 > fullTime && currentPlayer.fireElement >= 1)
                    {
                        currentPlayer.strengthen = true;
                    }
                    currentPlayer.SwitchState(PlayerState.Skill);
                }
                else
                {
                    currentPlayer.SwitchState(PlayerState.Idle);
                }
            }
            aimBar.ChangeAimBar(waitTime / fullTime);
            if (currentPlayer.fireElement >= 1 && waitTime > fullTime)
            {
                waitTime2 += Time.deltaTime;
                aimBar.ChangeStrengthenAimBar((waitTime2 - 0.3f) / (fullTime - 0.3f));
            }
        }
        public override void OnExit()
        {
            aimBar.gameObject.SetActive(false);
            currentPlayer.staminaChange = 0f;
            cameraFollow.SetHeight(0);
        }
    }
}

