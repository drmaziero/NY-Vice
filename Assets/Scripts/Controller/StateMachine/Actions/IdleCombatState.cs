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
            throw new System.NotImplementedException();
        }

        public override void OnExit()
        {
            throw new System.NotImplementedException();
        }
    }
}