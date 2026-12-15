using UnityEngine;

namespace Controller.Animation.Behaviours
{
    public class GrabbedEnterBehaviour : StateMachineBehaviour
    {
        private static readonly int IsStartGrab =
            Animator.StringToHash("IsStartGrab");

        private static readonly int IsGrabbed =
            Animator.StringToHash("IsGrabbed");

        public override void OnStateEnter(
            Animator animator,
            AnimatorStateInfo stateInfo,
            int layerIndex)
        {
            animator.SetBool(IsStartGrab, false);
            animator.SetBool(IsGrabbed, true);
        }
    }
}