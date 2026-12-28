using UnityEngine;
using View;


namespace Controller
{
    public class CharacterGameplayController : MonoBehaviour
    {
        [field: SerializeField]
        private CharacterView View { get; set; }
        [field: SerializeField]
        public Rigidbody2D Rigidbody { get; private set; }
        [field: SerializeField]
        private float MovementSpeed { get; set; }
        
        public void SetIdleCombat() => View.StartIdleCombat();
        public void ExitIdleCombat() => View.ExitIdleCombat();

        public void SetWalk() => View.StartWalk();

        public void ExitWalk()
        {
            View.ExitWalk();
            Rigidbody.velocity = Vector2.zero;
        }

        public void MoveCharacter(Vector2 direction)
        {
            Rigidbody.velocity = direction * MovementSpeed;
            View.SetFacingDirection(direction);
        }

        public void SetPreCombat() => View.StartPreCombat();
        public void ExitPreCombat() => View.ExitPreCombat();
        public void SetCombatEntry() => View.StartCombatEntry();
        public void ExitCombatEntry() => View.ExitCombatEntry();
        public bool IsCombatEntryCompleted() => View.IsCombatEntryCompleted();
        public void StartAttacking() => View.StartAttack();
        public void StopAttacking() => View.ExitAttack();
        public bool IsAttackCompleted(int attackIndex) => View.IsAttackCompleted(attackIndex);

    }
}