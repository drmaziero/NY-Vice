using System;
using Controller.StateMachine;

namespace Controller.AI.Behaviors
{
    public abstract class BehaviorState : IState
    {
        protected CharacterStateMachine StateMachine { get; private set; }
        protected BehaviorState(CharacterStateMachine stateMachine)
        {
            GameplayController = null;
            StateMachine = stateMachine;
        }

        public CharacterGameplayController GameplayController { get; }
        public abstract void OnEnter();
        public abstract void OnStay();
        public abstract void OnExit();
    }
}