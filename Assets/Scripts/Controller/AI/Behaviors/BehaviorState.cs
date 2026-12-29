using System;
using Controller.StateMachine;

namespace Controller.AI.Behaviors
{
    public abstract class BehaviorState : IState
    {
        protected CharacterStateMachine StateMachine { get; private set; }
        protected Action OnBehaviorCompleted { get; private set; }
        protected BehaviorState(CharacterStateMachine stateMachine, Action onBehaviorCompleted)
        {
            GameplayController = null;
            StateMachine = stateMachine;
            OnBehaviorCompleted = onBehaviorCompleted;
        }

        public CharacterGameplayController GameplayController { get; }
        public abstract void OnEnter();
        public abstract void OnStay();
        public abstract void OnExit();
    }
}