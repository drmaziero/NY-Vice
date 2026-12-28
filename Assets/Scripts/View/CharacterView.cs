using System.Collections.Generic;
using UnityEngine;

namespace View
{
    public class CharacterView : MonoBehaviour
    {
        [field: SerializeField]
        private Animator Animator { get; set; }
        
        [field: SerializeField]
        private SpriteRenderer SpriteRenderer { get; set; }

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

        private static readonly int CombatEntryStateHash = Animator.StringToHash("CombatEntry");

        private static readonly List<int> AttackStateHash = new List<int>()
        {
            Animator.StringToHash("Jab"),
            Animator.StringToHash("Punch"),
            Animator.StringToHash("SecondJab"),
            Animator.StringToHash("Uppercut")
        };

        public void StartIdleCombat()
        {
            Animator.SetBool(IsPreCombatHash, false);
            Animator.SetBool(IsInGameHash, true);
            Animator.SetBool(IsCombatEntryHash, false);
            Animator.SetBool(IsMovingHash, false);
            Animator.SetBool(IsAttackingHash, false);
            Animator.SetBool(IsDodgingHash, false);
            Animator.SetBool(IsCounterAttackingHash, false);
            Animator.SetBool(IsJumpingHash, false);
            Animator.SetBool(IsGettingUpHash, false);
            Animator.SetBool(IsStunnedHash, false);
            Animator.SetBool(IsStartGrabHash, false);
        }

        public void ExitIdleCombat()
        {
        }

        public void StartWalk() => Animator.SetBool(IsMovingHash, true);
        public void ExitWalk() => Animator.SetBool(IsMovingHash, false);
        public void StartPreCombat() => Animator.SetBool(IsPreCombatHash, true);
        public void ExitPreCombat() => Animator.SetBool(IsPreCombatHash, false);
        public void StartCombatEntry() => Animator.SetBool(IsCombatEntryHash, true);
        public void ExitCombatEntry() => Animator.SetBool(IsCombatEntryHash, false);
        public void StartAttack() => Animator.SetBool(IsAttackingHash, true);
        public void ExitAttack() => Animator.SetBool(IsAttackingHash, false);
        

        public void SetFacingDirection(Vector2 direction)
        {
            if (Mathf.Abs(direction.x) < 0.01f)
                return;

            SpriteRenderer.flipX = direction.x < 0f;
        }

        public bool IsCombatEntryCompleted() => IsAnimationCompleted(CombatEntryStateHash, 0.99f);
        public bool IsAttackCompleted() => IsAnimationCompletedOnList(AttackStateHash, 0.95f);

        private bool IsAnimationCompletedOnList(List<int> stateHashList, float targetTime)
        {
            var result = false;
            foreach (var stateHash in stateHashList)
                result = result || IsAnimationCompleted(stateHash, targetTime);

            return result;
        }
        
        private bool IsAnimationCompleted(int stateHash, float targetTime)
        {
            var stateInfo = Animator.GetCurrentAnimatorStateInfo(0);
            return stateInfo.shortNameHash == stateHash && stateInfo.normalizedTime >= targetTime;
        }
        
    }
}