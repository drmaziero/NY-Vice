using UnityEngine;

namespace View
{
    public class CharacterView : MonoBehaviour
    {
        [field: SerializeField]
        private Animator Animator { get; set; }

        private static readonly int IsPreCombatHash = Animator.StringToHash("IsPreCombat");
        private static readonly int IsInGameHash = Animator.StringToHash("IsInGame");
        private static readonly int IsCombatEntryHash = Animator.StringToHash("IsCombatEntry");
        private static readonly int IsMovingHash = Animator.StringToHash("IsMoving");
        private static readonly int IsAttackingHash = Animator.StringToHash("IsAttacking");
        private static readonly int IsDodgingHash = Animator.StringToHash("IsDodging");
        private static readonly int IsCounterAttackingHash = Animator.StringToHash("IsCounterAttacking");
        private static readonly int IsJumpingHash = Animator.StringToHash("IsJumping");
        private static readonly int IsGroundedHash = Animator.StringToHash("IsGrounded");
        private static readonly int IsHitHash = Animator.StringToHash("IsHit");
        private static readonly int IsHitTypeHash = Animator.StringToHash("IsHitType");
        private static readonly int IsGettingUpHash = Animator.StringToHash("IsGettingUp");
        private static readonly int IsStunnedHash = Animator.StringToHash("IsStunned");
        private static readonly int IsStartGrabHash = Animator.StringToHash("IsStartGrab");
        private static readonly int IsGrabbedHash = Animator.StringToHash("IsGrabbed");
        private static readonly int IsGrabbedTypeHash = Animator.StringToHash("IsGrabbedType");
        private static readonly int IsGrabbedHitHash = Animator.StringToHash("IsGrabbedHit");
        private static readonly int IsDefeatHash = Animator.StringToHash("IsDefeat");

        public void SetIdleCombat()
        {
        }
    }
}