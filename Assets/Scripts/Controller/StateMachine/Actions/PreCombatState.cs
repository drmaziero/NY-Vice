namespace Controller.StateMachine.Actions
{
    public class PreCombatState : ActionState
    {
        public PreCombatState(CharacterGameplayController gameplayController) : base(gameplayController)
        {
        }

        public override void OnEnter()
        {
            GameplayController.SetPreCombat();
        }

        public override void OnStay()
        {
        }

        public override void OnExit()
        {
           GameplayController.ExitPreCombat();
        }
    }
}