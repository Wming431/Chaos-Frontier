namespace Battle
{
    public abstract class BaseState
    {
        protected EnemyMovement currentEnemy;
        public abstract void OnEnter(EnemyMovement enemyMA);
        public abstract void StateUpdate();
        public abstract void OnExit();
    }
}

