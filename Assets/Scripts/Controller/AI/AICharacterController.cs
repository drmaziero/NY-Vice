using System;
using System.Collections;
using Controller.AI.Behaviors;
using Controller.StateMachine;
using UnityEngine;

namespace Controller.AI
{
    public class AICharacterController : MonoBehaviour
    {
        private CharacterStateMachine StateMachine { get; set; }
        private BehaviorState CurrentState { get; set; }

        public void SetStateMachine(CharacterStateMachine stateMachine)
        {
            StateMachine = stateMachine;
        }

        public void StartCombat()
        {
            CurrentState = new PatrolBehaviorState(StateMachine);
            CurrentState.OnEnter();
        }

        private void Update()
        {
            CurrentState?.OnStay();
        }
    }
}