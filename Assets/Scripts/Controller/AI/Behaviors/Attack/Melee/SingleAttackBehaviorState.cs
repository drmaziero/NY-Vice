using System;
using Controller.StateMachine;

namespace Controller.AI.Behaviors.Attack.Melee
{
    public class SingleAttackBehaviorState : BehaviorState
    {
        private Action OnCompleted { get; set; }
        
        public SingleAttackBehaviorState(CharacterStateMachine stateMachine, Action onCompleted = null) : base(stateMachine)
        {
            OnCompleted = onCompleted;
        }

        public override void OnEnter()
        {
           StateMachine.TryToAttack(OnCompleted);
        }

        public override void OnStay()
        {
        }

        public override void OnExit()
        {
        }
    }
}