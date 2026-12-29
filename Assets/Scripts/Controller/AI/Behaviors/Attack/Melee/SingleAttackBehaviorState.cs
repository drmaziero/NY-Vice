using System;
using Controller.StateMachine;

namespace Controller.AI.Behaviors.Attack.Melee
{
    public class SingleAttackBehaviorState : BehaviorState
    {
        private int AttackIndex { get; set; }
        
        public SingleAttackBehaviorState(CharacterStateMachine stateMachine, int attackIndex, Action onBehaviorCompleted) : base(stateMachine, onBehaviorCompleted)
        {
            AttackIndex = attackIndex;
        }

        public override void OnEnter()
        {
           StateMachine.TryToAttack(AttackIndex, OnBehaviorCompleted);
        }

        public override void OnStay()
        {
        }

        public override void OnExit()
        {
        }
    }
}