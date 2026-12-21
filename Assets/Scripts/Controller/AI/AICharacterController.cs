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

        public void StartCombat() => ChangeBehavior(new PatrolBehaviorState(StateMachine));
        public void StartPreCombat() => ChangeBehavior(new PreCombatBehavior(StateMachine, StartCombat));

        private void ChangeBehavior(BehaviorState nextState)
        {
            CurrentState?.OnExit();
            CurrentState = nextState;
            CurrentState.OnEnter();
        }

        private void Update()
        {
            CurrentState?.OnStay();
        }
    }
}