using System;
using System.Collections.Generic;
using Controller.StateMachine.Actions;
using UnityEngine;

namespace Controller.StateMachine
{
    public class CharacterStateMachine : MonoBehaviour
    {
        [field:SerializeField]
        private CharacterController Controller { get; set; }
        
        public IState CurrentState { get; private set; } = null;

        public void TryToIdleCombat()
        {
            var idleCombatState = new IdleCombatState(Controller);
            ChangeState(idleCombatState);
        }
        
        public void TryToWalk(List<Vector2> path, Action<int> onWaypointReached = null)
        {
            var walkState = new WalkState(Controller, path, onWaypointReached);
            ChangeState(walkState);
        }
        
        private void ChangeState(IState nextState)
        {
            if (CurrentState != null)
                CurrentState.OnExit();

            CurrentState = nextState;
            CurrentState.OnEnter();
        }

        private void Update()
        {
            if (CurrentState != null)
                CurrentState.OnStay();
        }
    }
}