namespace Battle
{
    public abstract class PBaseState
    {
        protected PlayerMovement currentPlayer;
        public abstract void OnEnter(PlayerMovement playerMovement);
        public abstract void StateUpdate();
        public abstract void OnExit();
    }
}