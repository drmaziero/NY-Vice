using System;
using Controller.StateMachine;
using UnityEngine;

namespace Controller.AI.Behaviors
{
    public class PreCombatBehaviorState : BehaviorState
    {
        private float TimeToEntryCombat { get; set; } = 5.0f;
        private bool IsCombatEntry { get; set; } = false;
        
        public PreCombatBehaviorState(CharacterStateMachine stateMachine, Action onBehaviorCompleted) : base(stateMachine, onBehaviorCompleted)
        {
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
            StateMachine.TryToCombatEntry(OnBehaviorCompleted);
            IsCombatEntry = true;
        }

        public override void OnExit()
        {
        }
    }
}