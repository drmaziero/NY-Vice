namespace Controller.StateMachine.Actions
{
    public class IdleCombatState : ActionState
    {
        public IdleCombatState(CharacterController controller) : base(controller)
        {
        }

        public override void OnEnter()
        {
            Controller.SetIdleCombat();
        }

        public override void OnStay()
        {
        }

        public override void OnExit()
        {
            Controller.ExitIdleCombat();
        }
    }
}