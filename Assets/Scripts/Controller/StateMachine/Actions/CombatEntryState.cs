using System;

namespace Controller.StateMachine.Actions
{
    public class CombatEntryState : ActionState
    {
        private event Action OnCompleted;
        private bool IsCompleted { get; set; }
        
        public CombatEntryState(CharacterGameplayController gameplayController, Action onCompleted = null) : base(gameplayController)
        {
            OnCompleted = onCompleted;
        }

        public override void OnEnter()
        { 
            IsCompleted = false;
            GameplayController.SetCombatEntry();
        }

        public override void OnStay()
        {
            if (IsCompleted) return;
            if (!GameplayController.IsCombatEntryCompleted()) return;
            
            IsCompleted = true;
            OnCompleted?.Invoke();
        }

        public override void OnExit()
        {
            GameplayController.ExitCombatEntry();
        }
    }
}