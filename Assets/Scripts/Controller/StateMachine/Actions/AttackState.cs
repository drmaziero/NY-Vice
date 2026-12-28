using System;
using UnityEngine;

namespace Controller.StateMachine.Actions
{
    public class AttackState : ActionState
    {
        private bool IsCompleted { get; set; }
        private Action OnCompleted { get; set; }
        private int AttackIndex { get; set; }
        
        public AttackState(CharacterGameplayController gameplayController, int attackIndex, Action onCompleted = null) : base(gameplayController)
        {
            OnCompleted = onCompleted;
            AttackIndex = attackIndex;
        }

        public override void OnEnter()
        {
            IsCompleted = false;
            GameplayController.StartAttacking();
        }

        public override void OnStay()
        {
            if (IsCompleted) return;
            if (!GameplayController.IsAttackCompleted(AttackIndex)) return;
            IsCompleted = true;
            OnCompleted?.Invoke();
        }

        public override void OnExit()
        {
            GameplayController.StopAttacking();
        }
    }
}