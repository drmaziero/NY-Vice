using Controller.StateMachine;

namespace Controller.AI.Behaviors
{
    public abstract class BehaviorState : IState
    {
        public CharacterStateMachine StateMachine { get; private set; }
        protected BehaviorState(CharacterStateMachine stateMachine)
        {
            Controller = null;
            StateMachine = stateMachine;
        }

        public CharacterController Controller { get; }
        public abstract void OnEnter();
        public abstract void OnStay();
        public abstract void OnExit();
    }
}