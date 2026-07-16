using Spine;
using Spine.Unity;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Battle
{
    public class EnemyAnim : MonoBehaviour
    {
        private EnemyMovement enemyMA;
        private void Awake()
        {
            enemyMA = GetComponentInParent<EnemyMovement>();
        }
        public void MoveStart(float a)
        {
            enemyMA.MoveStart(a);
        }
        public void MoveEnd(float a)
        {
            enemyMA.MoveEnd(a);
        }
        public void Attack(int a)
        {
            enemyMA.Attack(a);
        }
        public void AnimEnd(float a)
        {
            enemyMA.AnimEnd(a);
        }
        public void Skill(int a)
        {
            enemyMA.Skill(a);
        }
    }
}