using Model;

using System.Collections.Generic;
using System.Linq;
using UnityEditor.Animations;
using UnityEngine;

namespace Editor
{
    public class AnimatorTransitionResolver
    {
        public class ResolvedTransition
        {
            public string DestinationPath { get; set; }

            public AnimatorState DestinationState { get; set; }

            public Dictionary<string, int> Parameters { get; set; }

            public bool HasExitTime { get; set; }

            public float ExitTime { get; set; }
        }

        private readonly AnimatorController _controller;
        private readonly Dictionary<string, Dictionary<string, ResolvedTransition>> _resolved = new();
        private readonly Dictionary<AnimatorState, AnimatorStateTransition[]> _outgoing = new();
        private readonly Dictionary<AnimatorTransitionBase, AnimatorCondition[]> _conditions = new();
        private readonly Dictionary<AnimatorStateMachine, AnimatorTransition[]> _entries = new();
        private readonly Dictionary<AnimatorStateMachine, AnimatorTransition[]> _exits = new();
        private readonly Dictionary<AnimatorState, AnimatorStateTransition[]> _decisions = new();
        private Dictionary<string, AnimatorState> _visibleStates;

        private readonly Dictionary<string, AnimatorState> _states = new();

        private readonly Dictionary<AnimatorState, string> _statePaths = new();

        private readonly Dictionary<AnimatorState, AnimatorStateMachine> _stateOwners = new();

        private readonly Dictionary<AnimatorStateMachine, AnimatorStateMachine> _machineParents = new();

        private readonly Dictionary<string, int> _defaultParameters = new();

        public AnimatorTransitionResolver(AnimatorController controller)
        {
            _controller = controller;
            BuildIndex();
        }

        public Dictionary<string, AnimatorState> GetStates()
        {
            return _visibleStates ??= _states.Where(pair => pair.Value.name != "HitTypeDecision").ToDictionary(pair => pair.Key, pair => pair.Value);
        }

        private void BuildIndex()
        {
            foreach (var parameter in _controller.parameters)
            {
                if (parameter.type == AnimatorControllerParameterType.Bool)
                    _defaultParameters[parameter.name] = parameter.defaultBool ? 1 : 0;
                else if (parameter.type == AnimatorControllerParameterType.Int && (parameter.name == nameof(HitType) || parameter.name == nameof(GrabbedType)))
                    _defaultParameters[parameter.name] = parameter.defaultInt;
            }

            foreach (var layer in _controller.layers)
                CollectStates(layer.stateMachine, null, layer.name);
        }

        public Dictionary<string, int> GetDefaultParameters() => new Dictionary<string, int>(_defaultParameters);

        public IEnumerable<int> GetParameterValues(string name)
        {
            if (name == nameof(GrabbedType))
                return System.Enum.GetValues(typeof(GrabbedType)).Cast<GrabbedType>().Select(v => (int)v);
            return name == nameof(HitType)
                ? System.Enum.GetValues(typeof(HitType)).Cast<HitType>().Select(v => (int)v)
                : new[] { 0, 1 };
        }

        private void CollectStates(AnimatorStateMachine machine, AnimatorStateMachine parent, string path)
        {
            _machineParents[machine] = parent;

            foreach (var child in machine.states)
            {
                var state = child.state;
                var statePath = $"{path}.{state.name}";

                _states[statePath] = state;
                _statePaths[state] = statePath;
                _stateOwners[state] = machine;
            }

            foreach (var child in machine.stateMachines)
                CollectStates(child.stateMachine, machine, $"{path}.{child.stateMachine.name}");
        }

        public Dictionary<string, ResolvedTransition> GetValidTransitions(string currentAnimation)
        {
            if (_resolved.TryGetValue(currentAnimation, out var cached)) return cached;
            var result = new Dictionary<string, ResolvedTransition>();

            if (!_states.TryGetValue(currentAnimation, out var currentState))
                return result;

            var relevantParameters = new HashSet<string>();
            var visitedMachines = new HashSet<AnimatorStateMachine>();

            foreach (var transition in GetOutgoingTransitions(currentState))
                CollectRelevantParameters(transition, _stateOwners[currentState], relevantParameters, visitedMachines);

            if (_defaultParameters.ContainsKey("IsGrounded"))
                relevantParameters.Add("IsGrounded");

            if (_defaultParameters.ContainsKey(nameof(HitType)))
                relevantParameters.Add(nameof(HitType));

            if (_defaultParameters.ContainsKey(nameof(GrabbedType)))
                relevantParameters.Add(nameof(GrabbedType));

            var values = new Dictionary<string, int>(_defaultParameters);

            FindTransitions(
                currentState,
                relevantParameters.OrderBy(name => name).ToArray(),
                values,
                0,
                result);

            _resolved[currentAnimation] = result;
            return result;
        }

        private void CollectRelevantParameters(AnimatorTransitionBase transition, AnimatorStateMachine owner, HashSet<string> parameters, HashSet<AnimatorStateMachine> visited)
        {
            foreach (var condition in GetConditions(transition))
            {
                if (_defaultParameters.ContainsKey(condition.parameter))
                    parameters.Add(condition.parameter);
            }

            if (transition.isExit)
            {
                CollectExitParameters(owner, parameters, visited);
            }
            else if (transition.destinationStateMachine != null)
            {
                CollectEntryParameters(transition.destinationStateMachine, parameters, visited);
            }
            else if (transition.destinationState != null && transition.destinationState.name == "HitTypeDecision")
            {
                foreach (var decision in transition.destinationState.transitions)
                {
                    foreach (var condition in decision.conditions)
                    {
                        if (_defaultParameters.ContainsKey(condition.parameter))
                            parameters.Add(condition.parameter);
                    }
                }
            }
        }

        private void CollectEntryParameters(AnimatorStateMachine machine, HashSet<string> parameters, HashSet<AnimatorStateMachine> visited)
        {
            if (!visited.Add(machine))
                return;

            if (machine.defaultState != null && machine.defaultState.name == "HitTypeDecision")
                foreach (var decision in machine.defaultState.transitions)
                    foreach (var condition in decision.conditions)
                        if (_defaultParameters.ContainsKey(condition.parameter)) parameters.Add(condition.parameter);

            foreach (var transition in machine.entryTransitions)
            {
                CollectRelevantParameters(
                    transition,
                    machine,
                    parameters,
                    visited);
            }

            visited.Remove(machine);
        }

        private void CollectExitParameters(AnimatorStateMachine machine, HashSet<string> parameters, HashSet<AnimatorStateMachine> visited)
        {
            if (!_machineParents.TryGetValue(machine, out var parent))
                return;

            if (parent == null || !visited.Add(machine))
                return;

            foreach (var transition in parent.GetStateMachineTransitions(machine))
                CollectRelevantParameters(transition, parent, parameters, visited);

            visited.Remove(machine);
        }

        private void FindTransitions(
            AnimatorState currentState,
            string[] parameterNames,
            Dictionary<string, int> values,
            int index,
            Dictionary<string, ResolvedTransition> result)
        {
            if (index >= parameterNames.Length)
            {
                EvaluateTransitions(currentState, values, result);
                return;
            }

            var parameterName = parameterNames[index];
            var originalValue = values[parameterName];

            foreach (var value in GetParameterValues(parameterName).OrderBy(v => v == originalValue ? 0 : 1))
            {
                values[parameterName] = value;
                FindTransitions(currentState, parameterNames, values, index + 1, result);
            }

            values[parameterName] = originalValue;
        }

        private void EvaluateTransitions(AnimatorState currentState, Dictionary<string, int> values, Dictionary<string, ResolvedTransition> result)
        {
            foreach (var transition in GetOutgoingTransitions(currentState))
            {
                if (!ConditionsMet(transition, values))
                    continue;

                var destination = ResolveDestination(
                    transition,
                    _stateOwners[currentState],
                    values,
                    new HashSet<AnimatorTransitionBase>());

                if (destination == null)
                    break;
                
                if (destination.name == "HitAir" && values.TryGetValue("IsGrounded", out var grounded) && grounded != 0)
                    continue;

                if (destination == currentState)
                    continue;

                if (destination.name == "GrabbedFront" && values.TryGetValue(nameof(GrabbedType), out var grabType) && grabType != (int)GrabbedType.Front)
                    continue;
                if (destination.name == "GrabbedBack" && values.TryGetValue(nameof(GrabbedType), out var backType) && backType != (int)GrabbedType.Back)
                    continue;

                if (!_statePaths.TryGetValue(destination, out var path))
                    break;

                if (destination.name == "GrabbedFrontHold" && values.TryGetValue(nameof(GrabbedType), out var holdType) && holdType != (int)GrabbedType.Front)
                    continue;
                if (destination.name == "GrabbedBackHold" && values.TryGetValue(nameof(GrabbedType), out var backHoldType) && backHoldType != (int)GrabbedType.Back)
                    continue;

                if (!result.ContainsKey(path))
                {
                    result.Add(path, new ResolvedTransition
                    {
                        DestinationPath = path,
                        DestinationState = destination,
                        Parameters = new Dictionary<string, int>(values),

                        HasExitTime = transition.hasExitTime,
                        ExitTime = transition.exitTime
                    });
                }

                break;
            }
        }

        private AnimatorState ResolveDestination(
            AnimatorTransitionBase transition,
            AnimatorStateMachine owner,
            Dictionary<string, int> values,
            HashSet<AnimatorTransitionBase> visited)
        {
            if (!visited.Add(transition))
                return null;

            if (transition.isExit)
                return ResolveExit(owner, values, visited);

            if (transition.destinationState != null)
                return ResolveDecision(transition.destinationState, values, visited);

            if (transition.destinationStateMachine != null)
                return ResolveEntry(transition.destinationStateMachine, values, visited);

            return null;
        }

        private AnimatorState ResolveDecision(AnimatorState state, Dictionary<string, int> values, HashSet<AnimatorTransitionBase> visited)
        {
            if (state == null || state.name != "HitTypeDecision") return state;
            foreach (var transition in GetDecisionTransitions(state))
                if (!transition.hasExitTime && ConditionsMet(transition, values))
                    return ResolveDestination(transition, _stateOwners[state], values, visited);
            return null;
        }

        private AnimatorState ResolveEntry(
            AnimatorStateMachine machine,
            Dictionary<string, int> values,
            HashSet<AnimatorTransitionBase> visited)
        {
            foreach (var transition in GetEntryTransitions(machine))
            {
                if (!ConditionsMet(transition, values))
                    continue;

                return ResolveDestination(
                    transition, machine, values, visited);
            }

            var defaultState = machine.defaultState;

            if (defaultState == null)
                return null;

            if (_stateOwners.TryGetValue(defaultState, out var owner) &&
                owner != machine)
            {
                var childMachine = owner;

                while (_machineParents.TryGetValue(childMachine, out var parent))
                {
                    if (parent == machine)
                        return ResolveEntry(childMachine, values, visited);

                    if (parent == null)
                        break;

                    childMachine = parent;
                }
            }

            return ResolveDecision(defaultState, values, visited);
        }

        private AnimatorState ResolveExit(AnimatorStateMachine machine, Dictionary<string, int> values, HashSet<AnimatorTransitionBase> visited)
        {
            if (!_machineParents.TryGetValue(machine, out var parent))
                return null;

            if (parent == null)
                return null;

            foreach (var transition in GetExitTransitions(machine, parent))
            {
                if (!ConditionsMet(transition, values))
                    continue;

                return ResolveDestination(transition, parent, values, visited);
            }

            return null;
        }

        public bool ConditionsMet(AnimatorTransitionBase transition, Dictionary<string, int> values)
        {
            foreach (var condition in GetConditions(transition))
            {
                if (!values.TryGetValue(condition.parameter, out var value))
                    return false;

                switch (condition.mode)
                {
                    case AnimatorConditionMode.If:

                        if (value != 1)
                            return false;

                        break;

                    case AnimatorConditionMode.IfNot:

                        if (value != 0)
                            return false;

                        break;

                    case AnimatorConditionMode.Equals:
                        if (value != condition.threshold) return false;
                        break;
                    case AnimatorConditionMode.NotEqual:
                        if (value == condition.threshold) return false;
                        break;
                    
                    case AnimatorConditionMode.Greater:
                        if (value <= condition.threshold)
                            return false;
                        break;

                    case AnimatorConditionMode.Less:
                        if (value >= condition.threshold)
                            return false;
                        break;
                    default:
                        return false;
                }
            }

            return true;
        }

        private IEnumerable<T> GetActiveTransitions<T>(IEnumerable<T> transitions) where T : AnimatorTransitionBase
        {
            var active = transitions
                .Where(transition => !transition.mute)
                .ToArray();

            var hasSolo = active.Any(transition => transition.solo);

            return hasSolo
                ? active.Where(transition => transition.solo)
                : active;
        }

        private AnimatorCondition[] GetConditions(AnimatorTransitionBase transition)
        {
            if (!_conditions.TryGetValue(transition, out var conditions))
                _conditions[transition] = conditions = transition.conditions;
            return conditions;
        }

        private AnimatorTransition[] GetEntryTransitions(AnimatorStateMachine machine)
        {
            if (!_entries.TryGetValue(machine, out var transitions))
                _entries[machine] = transitions = GetActiveTransitions(machine.entryTransitions).ToArray();
            return transitions;
        }

        private AnimatorTransition[] GetExitTransitions(AnimatorStateMachine machine, AnimatorStateMachine parent)
        {
            if (!_exits.TryGetValue(machine, out var transitions))
                _exits[machine] = transitions = GetActiveTransitions(parent.GetStateMachineTransitions(machine)).ToArray();
            return transitions;
        }

        private AnimatorStateTransition[] GetDecisionTransitions(AnimatorState state)
        {
            if (!_decisions.TryGetValue(state, out var transitions))
                _decisions[state] = transitions = GetActiveTransitions(state.transitions).ToArray();
            return transitions;
        }

        public IEnumerable<AnimatorStateTransition> GetOutgoingTransitions(AnimatorState currentState)
        {
            if (!_outgoing.TryGetValue(currentState, out var transitions))
                _outgoing[currentState] = transitions = CollectOutgoingTransitions(currentState).ToArray();
            return transitions;
        }

        private IEnumerable<AnimatorStateTransition> CollectOutgoingTransitions(AnimatorState currentState)
        {
            var rootMachine = _stateOwners[currentState];

            while (_machineParents.TryGetValue(rootMachine, out var parent) &&
                   parent != null)
            {
                rootMachine = parent;
            }

            foreach (var transition in GetActiveTransitions(rootMachine.anyStateTransitions))
            {
                if (!transition.canTransitionToSelf &&
                    transition.destinationState == currentState)
                {
                    continue;
                }

                yield return transition;
            }

            foreach (var transition in GetActiveTransitions(currentState.transitions))
                yield return transition;
        }

    }
}
