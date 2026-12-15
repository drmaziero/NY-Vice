using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Model;

namespace Tests
{
    public class AnimationTransitionTester : MonoBehaviour
    {
        private const float TransitionTimeout = 10f;
        
        [field: SerializeField]
        private GameObject CharacterPrefab { get; set; }

        [field: SerializeField] 
        private List<TransitionTester> Transitions { get; set; } = new();
        
        private void Start()
        {
            if (CharacterPrefab == null)
            {
                Debug.LogError("Character Prefab not selected.");
                return;
            }

            if (Transitions.Count == 0)
            {
                Debug.LogWarning("No transitions configured.");
                return;
            }

            var currentPrefab = Instantiate(CharacterPrefab, transform);
            var animator = currentPrefab.GetComponentInChildren<Animator>(true);

            if (animator == null)
            {
                Debug.LogError("Animator not found.");
                return;
            }

            StartCoroutine(PlayAnimations(animator));
        }

        private IEnumerator PlayAnimations(Animator animator)
        {
            if (Transitions.Count == 0)
                yield break;

            var firstTransition = Transitions[0];

            if (string.IsNullOrEmpty(firstTransition.CurrentAnimation))
            {
                Debug.LogError("Initial animation not selected.");
                yield break;
            }

            ApplyParameters(animator, firstTransition.InitialParameters);

            animator.Play(firstTransition.CurrentAnimation, -1, 0f);
            animator.Update(0f);

            for (var i = 0; i < Transitions.Count; i++)
            {
                var transition = Transitions[i];

                if (string.IsNullOrEmpty(transition.CurrentAnimation) || string.IsNullOrEmpty(transition.NextAnimation))
                {
                    Debug.LogError($"Transition {i + 1} is incomplete.");
                    yield break;
                }

                if (!IsPlayingState(animator, transition.CurrentAnimation))
                {
                    Debug.LogError($"Expected state: {transition.CurrentAnimation}");
                    yield break;
                }

                Debug.Log($"Transition {i + 1} started: " + $"{transition.CurrentAnimation} -> " + $"{transition.NextAnimation}");
                
                var elapsedTime = 0f;

                while (i < Transitions.Count && elapsedTime < Transitions[i].TimeToTransition)
                {
                    if (!IsPlayingState(animator, transition.CurrentAnimation))
                    {
                        Debug.LogError($"Unexpected exit from {transition.CurrentAnimation}");
                        yield break;
                    }

                    yield return null;

                    elapsedTime += Time.deltaTime;
                }


                if (i >= Transitions.Count)
                    yield break;

                transition = Transitions[i];

                if (!IsPlayingState(animator, transition.CurrentAnimation))
                {
                    Debug.LogError($"Unexpected exit from {transition.CurrentAnimation}");
                    yield break;
                }

                ApplyParameters(animator, transition.TransitionParameters);

                var transitionElapsedTime = 0f;

                yield return null;

                while (!IsPlayingState(animator, transition.NextAnimation))
                {
                    transitionElapsedTime += Time.unscaledDeltaTime;

                    if (transitionElapsedTime >= TransitionTimeout)
                    {
                        Debug.LogError($"Transition {i + 1} failed: " + $"{transition.CurrentAnimation} -> " + $"{transition.NextAnimation}");
                        yield break;
                    }

                    yield return null;
                }

                if (transition.NextAnimation.Contains(".CombatReactions.Hit.") &&
                    System.Array.Exists(animator.parameters, p => p.name == "IsHit" && p.type == AnimatorControllerParameterType.Bool))
                    animator.SetBool("IsHit", false);

                Debug.Log($"Transition {i + 1} completed: " + $"{transition.CurrentAnimation} -> " + $"{transition.NextAnimation}");
            }

            Debug.Log("Animation transition test completed successfully.");
        }

        private void ApplyParameters(Animator animator, List<AnimatorParameterTester> parameters)
        {
            foreach (var parameter in parameters)
            {
                if (parameter.ParameterType == AnimatorControllerParameterType.Int)
                    animator.SetInteger(parameter.ParameterName, parameter.ParameterName == nameof(GrabbedType)
                        ? (int)parameter.GrabbedTypeValue : (int)parameter.HitTypeValue);
                else if (parameter.ParameterType == AnimatorControllerParameterType.Bool)
                    animator.SetBool(parameter.ParameterName, parameter.ParameterValue);
            }
        }

        private bool IsPlayingState(Animator animator, string stateName)
        {
            return GetStateInfo(animator, stateName, out _);
        }
        
        private bool GetStateInfo(Animator animator, string stateName, out AnimatorStateInfo stateInfo)
        {
            var stateHash = Animator.StringToHash(stateName);

            for (var i = 0; i < animator.layerCount; i++)
            {
                if (animator.IsInTransition(i))
                    continue;

                var currentState =
                    animator.GetCurrentAnimatorStateInfo(i);

                if (currentState.fullPathHash != stateHash)
                    continue;

                stateInfo = currentState;

                return true;
            }

            stateInfo = default;
            return false;
        }
    }
}
