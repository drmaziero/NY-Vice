using System;
using System.Collections.Generic;
using Controller.StateMachine;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Controller.AI.Behaviors
{
    public class PatrolBehaviorState : BehaviorState
    {
        private float IdleTimer { get; set; }
        private int LoopCount { get; set; }   //Provisorio
        private bool InIdleState { get; set; }
        private List<Vector2> Path { get; set; }
        private int PathIndex { get; set; }
        
        public PatrolBehaviorState(CharacterStateMachine stateMachine) : base(stateMachine)
        {
            Path = new List<Vector2>() { new Vector2(-3.0f, -1.5f), new Vector2(3.0f, -1.5f) };
            PathIndex = 0;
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
        }

        public override void OnStay()
        {
            if (LoopCount < 0) return;
            if (!InIdleState) return;
            IdleTimer -= Time.deltaTime;
            if (!(IdleTimer <= 0.0f)) return;
            InIdleState = false;
            StateMachine.TryToWalk(new List<Vector2>() { Path[PathIndex] }, WalkTargetReached);
        }

        public override void OnExit()
        {
            throw new System.NotImplementedException();
        }

        private void WalkTargetReached(int targetIndex)
        {
            PathIndex++;
            if (PathIndex >= Path.Count)
                PathIndex = 0;
            
            LoopCount--;
            RandomTimers();
            InIdleState = true;
            StateMachine.TryToIdleCombat();
        }
    }
}