using System;
using Controller.StateMachine;
using UnityEngine;

namespace Controller.AI.Behaviors
{
    public class PreCombatBehaviorState : BehaviorState
    {
        private Action OnCompleted { get; }
        
        private float TimeToEntryCombat { get; set; } = 5.0f;
        private bool IsCombatEntry { get; set; } = false;
        
        public PreCombatBehaviorState(CharacterStateMachine stateMachine, Action onCompleted = null) : base(stateMachine)
        {
            OnCompleted = onCompleted;
        }

        public override void OnEnter()
        {
            StateMachine.TryToPreCombat();
        }

        public override void OnStay()
        {
            if (IsCombatEntry) return;
            TimeToEntryCombat -= Time.deltaTime;
            if (TimeToEntryCombat > 0.0f) return;
            StateMachine.TryToCombatEntry(OnCompleted);
            IsCombatEntry = true;
        }

        public override void OnExit()
        {
        }
    }
}