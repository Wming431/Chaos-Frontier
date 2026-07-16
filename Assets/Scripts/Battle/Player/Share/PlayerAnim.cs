using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Spine;
using Spine.Unity;

namespace Battle
{
    public class PlayerAnim : MonoBehaviour
    {
        private SkeletonMecanim skM;
        private PlayerMovement playerMovement;
        internal float moveStart;
        internal float dodgeStart;
        private void Awake()
        {
            skM = GetComponent<SkeletonMecanim>();
            playerMovement = GetComponentInParent<PlayerMovement>();
        }

        public void ActionEnd(int a)
        {
            playerMovement.ActionEnd(a);
        }
        public void AnimEnd(int a)
        {
            playerMovement.AnimEnd(a);
        }
        public void Skill0()
        {
            playerMovement.Skill0Action();
        }
        public void Skill1()
        {
            playerMovement.Skill1Action();
        }
        public void Skill2()
        {
            playerMovement.Skill2Action();
        }
        public void Attack(int a)
        {
            playerMovement.Attack(a);
        }

        public void DodgeStart(float a)
        {
            dodgeStart = a;
        }
        public void DodgeAble(float a)
        {
            playerMovement.actionEnd = -1;
        }
        public void MoveStart(float a)
        {
            playerMovement.MoveStart(a);
            moveStart = a;
        }
        public void MoveEnd(float a)
        {
            moveStart = a;
        }
        public void DodgeEnd(float a)
        {
            dodgeStart = a;
            playerMovement.GetComponent<CapsuleCollider>().enabled = true;
        }

        public void Skin_F(float a)
        {
            if (skM.skeleton.Skin.Name != "F")
            {
                skM.Skeleton.SetSkin("F");
                skM.Skeleton.SetSlotsToSetupPose();
            }
        }
        public void Skin_B(float a)
        {
            if (skM.skeleton.Skin.Name != "B")
            {
                skM.Skeleton.SetSkin("B");
                skM.Skeleton.SetSlotsToSetupPose();
            }
        }
    }
}

