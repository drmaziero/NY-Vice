using System;
using Controller.StateMachine;

namespace Controller.AI.Behaviors
{
    public class IdleBehaviorState : BehaviorState
    {
        public IdleBehaviorState(CharacterStateMachine stateMachine, Action onBehaviorCompleted) : base(stateMachine, onBehaviorCompleted)
        {
        }

        public override void OnEnter()
        {
            StateMachine.TryToIdleCombat();
        }

        public override void OnStay()
        {
        }

        public override void OnExit()
        {
        }
    }
}