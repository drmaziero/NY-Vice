using Controller.AI.Behaviors;
using Controller.AI.Behaviors.Attack.Melee;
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
        public void StartPreCombat() => ChangeBehavior(new PreCombatBehaviorState(StateMachine, StartCombat));
        public void StartPursuit(Rigidbody2D target) => ChangeBehavior(new PursuitBehaviorState(StateMachine, target));
        public void SingleAttack() => ChangeBehavior(new SingleAttackBehaviorState(StateMachine, StartCombat));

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