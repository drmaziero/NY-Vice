namespace Controller.StateMachine
{
    public interface IState
    {
        CharacterGameplayController GameplayController { get; }
        void OnEnter();
        void OnStay();
        void OnExit();
    }
}