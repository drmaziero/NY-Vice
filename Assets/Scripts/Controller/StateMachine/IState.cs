namespace Controller.StateMachine
{
    public interface IState
    {
        CharacterController Controller { get; }
        void OnEnter();
        void OnStay();
        void OnExit();
    }
}