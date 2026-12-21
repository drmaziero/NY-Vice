namespace Controller.StateMachine.Actions
{
    public class IdleCombatState : ActionState
    {
        public IdleCombatState(CharacterGameplayController gameplayController) : base(gameplayController)
        {
        }

        public override void OnEnter()
        {
            GameplayController.SetIdleCombat();
        }

        public override void OnStay()
        {
        }

        public override void OnExit()
        {
            GameplayController.ExitIdleCombat();
        }
    }
}