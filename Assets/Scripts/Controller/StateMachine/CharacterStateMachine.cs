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
        
        private void ChangeState(IState nextState)
        {
            if (CurrentState != null)
                CurrentState.OnExit();

            CurrentState = nextState;
            CurrentState.OnEnter();
        }
    }
}