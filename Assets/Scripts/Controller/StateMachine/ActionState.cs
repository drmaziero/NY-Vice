namespace Controller.StateMachine
{
    public abstract class ActionState : IState
    {
        public CharacterController Controller { get; private set; }

        protected ActionState(CharacterController controller)
        {
            Controller = controller;
        }

        public abstract void OnEnter();
        public abstract void OnStay();
        public abstract void OnExit();
    }
}