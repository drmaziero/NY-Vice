using System.Collections.Generic;
using Controller.StateMachine;
using UnityEngine;

namespace Controller.AI.Behaviors
{
    public class InGameBehaviorState : BehaviorState
    {
        private float IdleTimer { get; set; }
        private float WalkTimer { get; set; }
        private int LoopCount { get; set; }   //Provisorio
        private bool InIdleState { get; set; }
        
        public InGameBehaviorState(CharacterStateMachine stateMachine) : base(stateMachine)
        {
        }
        
        public override void OnEnter()
        {
            LoopCount = Random.Range(2, 6);
            LoopCount--;
            RandomTimers();
            StateMachine.TryToIdleCombat();
            InIdleState = true;
        }

        private void RandomTimers()
        {
            IdleTimer = Random.Range(0.1f, 3.0f);
            WalkTimer = Random.Range(0.1f, 3.0f);
        }

        public override void OnStay()
        {
            if (LoopCount < 0) return;
            if (InIdleState)
            {
                IdleTimer -= Time.deltaTime;
                if (!(IdleTimer <= 0.0f)) return;
                InIdleState = false;
                StateMachine.TryToWalk(new List<Vector2>() { new Vector2(-3.0f, -1.5f), new Vector2(3.0f, -1.5f) });
            }
            else
            {
                WalkTimer -= Time.deltaTime;
                if (!(WalkTimer <= 0.0f)) return;
                LoopCount--;
                RandomTimers();
                InIdleState = true;
                StateMachine.TryToIdleCombat();
            }
        }

        public override void OnExit()
        {
            throw new System.NotImplementedException();
        }
    }
}