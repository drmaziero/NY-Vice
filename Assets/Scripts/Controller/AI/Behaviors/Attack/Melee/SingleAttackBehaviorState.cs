using System;
using Controller.StateMachine;

namespace Controller.AI.Behaviors.Attack.Melee
{
    public class SingleAttackBehaviorState : BehaviorState
    {
        private Action OnCompleted { get; set; }
        private int AttackIndex { get; set; }
        
        public SingleAttackBehaviorState(CharacterStateMachine stateMachine, int attackIndex, Action onCompleted = null) : base(stateMachine)
        {
            OnCompleted = onCompleted;
            AttackIndex = attackIndex;
        }

        public override void OnEnter()
        {
           StateMachine.TryToAttack(AttackIndex, OnCompleted);
        }

        public override void OnStay()
        {
        }

        public override void OnExit()
        {
        }
    }
}