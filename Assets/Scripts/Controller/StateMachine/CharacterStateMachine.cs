using System;
using System.Collections.Generic;
using Controller.StateMachine.Actions;
using UnityEngine;

namespace Controller.StateMachine
{
    public class CharacterStateMachine : MonoBehaviour
    {
        [field:SerializeField]
        private CharacterGameplayController GameplayController { get; set; }
        
        public IState CurrentState { get; private set; } = null;

        public void TryToIdleCombat()
        {
            var idleCombatState = new IdleCombatState(GameplayController);
            ChangeState(idleCombatState);
        }
        
        public void TryToWalk(List<Vector2> path, float offset, Action<int> onWaypointReached = null)
        {
            var walkState = new WalkState(GameplayController, path, offset, onWaypointReached);
            ChangeState(walkState);
        }

        public void TryUpdatePathOnWalk(int index, Vector2 newPos)
        {
            if (CurrentState is WalkState state)
                state.UpdatePath(index, newPos);
        }

        public void TryToPreCombat()
        {
            var preCombat = new PreCombatState(GameplayController);
            ChangeState(preCombat);
        }

        public void TryToCombatEntry(Action onCompleted = null)
        {
            var combatEntry = new CombatEntryState(GameplayController, onCompleted);
            ChangeState(combatEntry);
        }

        public void TryToAttack(int attackIndex, Action onCompleted = null)
        {
            var attack = new AttackState(GameplayController, attackIndex, onCompleted);
            ChangeState(attack);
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