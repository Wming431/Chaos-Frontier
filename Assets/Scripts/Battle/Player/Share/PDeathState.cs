using Spine.Unity;
using Spine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Battle
{
    public class PDeathState : PBaseState
    {
        float waitTime;
        PlayerAnim playerAnim;
        Skeleton skeleton;
        Vector3 vector3;
        public override void OnEnter(PlayerMovement playerMovement)
        {
            currentPlayer = playerMovement;
            playerAnim = currentPlayer.GetComponentInChildren<PlayerAnim>();
            playerAnim.Skin_F(1);
            skeleton = currentPlayer.gameObject.GetComponentInChildren<SkeletonRenderer>().Skeleton;
            vector3 = currentPlayer.transform.position - currentPlayer.gameObject.GetComponentInChildren<Health>().damagePosition;
            if (vector3.x > 0)
            {
                playerAnim.transform.localScale = new Vector3(-1, 1, 1);
            }
            if (vector3.x < 0)
            {
                playerAnim.transform.localScale = new Vector3(1, 1, 1);
            }
            waitTime = 2f;
            currentPlayer.anim.SetTrigger("Death");
            currentPlayer.actionEnd = -1;
            currentPlayer.GetComponent<Collider>().enabled = false;
        }

        public override void StateUpdate()
        {
            waitTime -= Time.deltaTime;
            if (waitTime < 1)
            {
                skeleton.A = waitTime;
            }
            if (waitTime <= 0)
            {
                currentPlayer.Death();
            }
        }
        public override void OnExit()
        {
            currentPlayer.actionEnd = 0;
        }
    }
}

