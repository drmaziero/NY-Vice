using System.Collections.Generic;
using Controller.StateMachine;
using UnityEngine;
using System;

namespace Controller.AI.Behaviors
{
    public class PursuitBehaviorState : BehaviorState
    {
        private Rigidbody2D Target { get; set; }
        
        public PursuitBehaviorState(CharacterStateMachine stateMachine, Rigidbody2D target, Action onBehaviorCompleted) : base(stateMachine, onBehaviorCompleted)
        {
            Target = target;
        }

        public override void OnEnter()
        {
            StateMachine.TryToWalk(new List<Vector2>(){Target.position}, Target.GetComponent<BoxCollider2D>().size.x + 0.1f, WalkTargetReached);
        }

        public override void OnStay()
        {
            StateMachine.TryUpdatePathOnWalk(0, Target.position);
        }

        public override void OnExit()
        {
        }

        private void WalkTargetReached(int targetIndex)
        {
            StateMachine.TryToIdleCombat();
        }
    }
}