namespace Controller.StateMachine
{
    public abstract class ActionState : IState
    {
        public CharacterGameplayController GameplayController { get; private set; }

        protected ActionState(CharacterGameplayController gameplayController)
        {
            GameplayController = gameplayController;
        }

        public abstract void OnEnter();
        public abstract void OnStay();
        public abstract void OnExit();
    }
}