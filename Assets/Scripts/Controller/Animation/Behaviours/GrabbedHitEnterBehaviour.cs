using UnityEngine;

namespace Controller.Animation.Behaviours
{
    public class GrabbedHitEnterBehaviour : StateMachineBehaviour
    {
        private static readonly int IsGrabbedHit =
            Animator.StringToHash("IsGrabbedHit");

        public override void OnStateEnter(
            Animator animator,
            AnimatorStateInfo stateInfo,
            int layerIndex)
        {
            animator.SetBool(IsGrabbedHit, false);
        }
    }
}