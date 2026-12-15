using Model;
using UnityEditor.Animations;
using System.Collections.Generic;
using System.Linq;
using Tests;
using UnityEditor;
using UnityEngine;

namespace Editor
{
    [CustomEditor(typeof(AnimationTransitionTester))]
    public class AnimationTransitionTesterEditor : UnityEditor.Editor
    {
        private static readonly Color RefreshButtonColor = new Color(0.55f, 0.70f, 0.95f);
        private static readonly Color AddButtonColor = new Color(0.45f, 0.85f, 0.45f);
        private static readonly Color RemoveButtonColor = new Color(0.95f, 0.40f, 0.40f);
        private static readonly Color InitialParametersColor = new Color(0.95f, 0.80f, 0.30f);
        private static readonly Color TransitionParametersColor = new Color(0.40f, 0.65f, 0.95f);
        private static readonly Color InvalidTransitionColor = new Color(0.95f, 0.30f, 0.30f);
        
        private const string PrefabFolderPath = "Assets/Art/Prefabs";
        
        private SerializedProperty _characterPrefab;
        private SerializedProperty _transitions;
        
        private List<GameObject> _availablePrefabs = new();
        private AnimatorTransitionResolver _transitionResolver;
        private string[] _prefabNames;
        private AnimatorController _cachedController;
        private readonly Dictionary<AnimatorState, Dictionary<string, int>> _initialCache = new();
        private readonly HashSet<AnimatorState> _invalidInitial = new();

        private void InvalidateResolver()
        {
            _transitionResolver = null;
            _cachedController = null;
            _initialCache.Clear();
            _invalidInitial.Clear();
        }

        private UndoPropertyModification[] OnAnimatorModified(UndoPropertyModification[] modifications)
        {
            foreach (var modification in modifications)
            {
                var target = modification.currentValue?.target;
                if (target is AnimatorController || target is AnimatorState ||
                    target is AnimatorStateMachine || target is AnimatorTransitionBase ||
                    target is AnimatorOverrideController || target is Animator)
                {
                    InvalidateResolver();
                    break;
                }
            }
            return modifications;
        }

        private void OnDisable()
        {
            EditorApplication.projectChanged -= InvalidateResolver;
            Undo.undoRedoPerformed -= InvalidateResolver;
            Undo.postprocessModifications -= OnAnimatorModified;
        }

        private void OnEnable()
        {
            FindProperties();
            RefreshPrefabs();
            EditorApplication.projectChanged += InvalidateResolver;
            Undo.undoRedoPerformed += InvalidateResolver;
            Undo.postprocessModifications += OnAnimatorModified;
        }

        private void FindProperties()
        {
            _characterPrefab = FindAutoProperty("CharacterPrefab");
            _transitions = FindAutoProperty("Transitions");
        }

        private SerializedProperty FindAutoProperty(string propertyName)
        {
            return serializedObject.FindProperty(
                $"<{propertyName}>k__BackingField");
        }
        
        private SerializedProperty FindRelativeAutoProperty(SerializedProperty property, string propertyName)
        {
            return property.FindPropertyRelative(
                $"<{propertyName}>k__BackingField");
        }
        
        private bool DrawColoredButton(string label, Color color)
        {
            var previousColor = GUI.backgroundColor;
            
            try
            {
                GUI.backgroundColor = color;

                return GUILayout.Button(label);
            }
            finally
            {
                GUI.backgroundColor = previousColor;
            }
        }
        
        private void RefreshPrefabs()
        {
            InvalidateResolver();
            _availablePrefabs.Clear();

            var guids = AssetDatabase.FindAssets("t:Prefab", new[] { PrefabFolderPath });

            foreach (var guid in guids)
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);

                if (prefab == null)
                    continue;

                if (prefab.GetComponentInChildren<Animator>(true) == null)
                    continue;

                _availablePrefabs.Add(prefab);
            }

            _availablePrefabs = _availablePrefabs
                .OrderBy(prefab => prefab.name)
                .ToList();

            _prefabNames = new[] { "None" }
                .Concat(_availablePrefabs.Select(prefab => prefab.name))
                .ToArray();
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            
            if (_characterPrefab == null || _transitions == null)
            {
                EditorGUILayout.HelpBox("Serialized properties not found.", MessageType.Error);
                return;
            }

            DrawCharacterSetup();

            if (_characterPrefab.objectReferenceValue != null)
            {
                EditorGUILayout.Space(10);
                DrawTransitions();
            }

            serializedObject.ApplyModifiedProperties();
        }

        private void DrawCharacterSetup()
        {
            EditorGUILayout.LabelField("Character Setup", EditorStyles.boldLabel);

            var currentPrefab = _characterPrefab.objectReferenceValue as GameObject;
            var currentIndex = currentPrefab != null
                ? _availablePrefabs.IndexOf(currentPrefab) + 1
                : 0;

            EditorGUI.BeginChangeCheck();

            var selectedIndex = EditorGUILayout.Popup("Character Prefab", currentIndex, _prefabNames);

            if (EditorGUI.EndChangeCheck())
            {
                _characterPrefab.objectReferenceValue =
                    selectedIndex > 0 &&
                    selectedIndex <= _availablePrefabs.Count
                        ? _availablePrefabs[selectedIndex - 1]
                        : null;
                
                if (currentPrefab != _characterPrefab.objectReferenceValue)
                    _transitions.ClearArray();
            }

            if (DrawColoredButton("Refresh Prefabs", RefreshButtonColor))
                RefreshPrefabs();
        }
        
        private AnimatorController GetAnimatorController()
        {
            var prefab = _characterPrefab.objectReferenceValue as GameObject;

            if (prefab == null)
                return null;

            var animator = prefab.GetComponentInChildren<Animator>(true);

            if (animator == null)
                return null;

            var controller = animator.runtimeAnimatorController;

            while (controller is AnimatorOverrideController overrideController)
                controller = overrideController.runtimeAnimatorController;

            return controller as AnimatorController;
        }

        private void DrawTransitions()
        {
            var controller = GetAnimatorController();

            if (controller == null)
            {
                EditorGUILayout.HelpBox("Animator Controller not found.", MessageType.Warning);
                return;
            }

            EditorGUILayout.LabelField($"Transitions ({_transitions.arraySize})", EditorStyles.boldLabel);
            
            if (DrawColoredButton("Refresh Transitions", RefreshButtonColor))
                InvalidateResolver();

            if (_transitionResolver == null || _cachedController != controller)
            {
                InvalidateResolver();
                _cachedController = controller;
                _transitionResolver = new AnimatorTransitionResolver(controller);
            }

            var states = _transitionResolver.GetStates();

            for (var i = 0; i < _transitions.arraySize; i++)
            {
                EditorGUILayout.Space(5);
                var transition = _transitions.GetArrayElementAtIndex(i);
                DrawTransition(transition, i, controller, states);
            }
            
            DrawTransitionButtons();
        }

        private void DrawTransitionButtons()
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                using (new EditorGUI.DisabledScope(!CanAddTransition()))
                {
                    if (DrawColoredButton("Add Transition", AddButtonColor))
                        AddTransition();
                }

                using (new EditorGUI.DisabledScope(_transitions.arraySize == 0))
                {
                    if (DrawColoredButton("Remove Transition", RemoveButtonColor))
                        _transitions.DeleteArrayElementAtIndex(_transitions.arraySize - 1);
                }
            }
        }
        
        private bool CanAddTransition()
        {
            for (var i = 0; i < _transitions.arraySize; i++)
            {
                var transition = _transitions.GetArrayElementAtIndex(i);

                var currentAnimation = FindRelativeAutoProperty(transition, "CurrentAnimation").stringValue;
                var nextAnimation = FindRelativeAutoProperty(transition, "NextAnimation").stringValue;

                if (string.IsNullOrEmpty(currentAnimation) || string.IsNullOrEmpty(nextAnimation))
                    return false;
            }

            return true;
        }

        private void AddTransition()
        {
            var index = _transitions.arraySize;
            var currentAnimation = string.Empty;

            if (index > 0)
            {
                var previousTransition = _transitions.GetArrayElementAtIndex(index - 1);
                currentAnimation = FindRelativeAutoProperty(previousTransition, "NextAnimation").stringValue;
            }

            _transitions.InsertArrayElementAtIndex(index);

            var transition = _transitions.GetArrayElementAtIndex(index);
            FindRelativeAutoProperty(transition, "CurrentAnimation").stringValue = currentAnimation;
            FindRelativeAutoProperty(transition, "NextAnimation").stringValue = "";
            FindRelativeAutoProperty(transition, "TimeToTransition").floatValue = 1f;
            FindRelativeAutoProperty(transition, "InitialParameters").ClearArray();
            FindRelativeAutoProperty(transition, "TransitionParameters").ClearArray();
        }

        private void DrawTransition(SerializedProperty transition, int index, AnimatorController controller, Dictionary<string, AnimatorState> states)
        {
            var currentAnimation = FindRelativeAutoProperty(transition, "CurrentAnimation");
            var nextAnimation = FindRelativeAutoProperty(transition, "NextAnimation");
            var timeToTransition = FindRelativeAutoProperty(transition, "TimeToTransition");
            var initialParameters = FindRelativeAutoProperty(transition, "InitialParameters");
            var transitionParameters = FindRelativeAutoProperty(transition, "TransitionParameters");

            var sourceAnimation = currentAnimation.stringValue;

            if (index > 0)
            {
                var previousTransition =
                    _transitions.GetArrayElementAtIndex(index - 1);

                sourceAnimation = FindRelativeAutoProperty(
                    previousTransition, "NextAnimation").stringValue;
            }

            var isValid =
                states.ContainsKey(sourceAnimation) &&
                _transitionResolver
                    .GetValidTransitions(sourceAnimation)
                    .ContainsKey(nextAnimation.stringValue);

            if (isValid && index == 0)
            {
                isValid = GetInitialParameters(
                    controller,
                    states[sourceAnimation],
                    out _);
            }

            var previousColor = GUI.backgroundColor;

            if (!isValid)
                GUI.backgroundColor = InvalidTransitionColor;
            
            using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
            {
                GUI.backgroundColor = previousColor;
                
                EditorGUILayout.LabelField($"Transition {index + 1}", EditorStyles.boldLabel);
                EditorGUILayout.Space(3);

                var previousAnimation = currentAnimation.stringValue;

                if (index > 0)
                {
                    var previousTransition = _transitions.GetArrayElementAtIndex(index - 1);
                    currentAnimation.stringValue = FindRelativeAutoProperty(previousTransition, "NextAnimation").stringValue;
                }

                using (new EditorGUI.DisabledScope(index > 0))
                    DrawStringPopup("Current Animation", currentAnimation, states.Keys.ToArray());

                if (previousAnimation != currentAnimation.stringValue)
                {
                    nextAnimation.stringValue = "";
                    initialParameters.ClearArray();
                }

                var validTransitions = _transitionResolver.GetValidTransitions(currentAnimation.stringValue);

                using (new EditorGUI.DisabledScope(validTransitions.Count == 0))
                    DrawStringPopup("Next Animation", nextAnimation, validTransitions.Keys.ToArray());

                if (validTransitions.TryGetValue(nextAnimation.stringValue, out var selectedTransition) &&
                    states.TryGetValue(currentAnimation.stringValue, out var currentState) &&
                    currentState.motion != null &&
                    (!selectedTransition.HasExitTime ||
                     currentState.name == "HitAirHold" ||
                     (selectedTransition.Parameters.TryGetValue("IsStartGrab", out var startGrab) &&
                      startGrab == 1 &&
                      selectedTransition.DestinationState != null &&
                      (selectedTransition.DestinationState.name == "GrabbedFront" ||
                       selectedTransition.DestinationState.name == "GrabbedBack"))))
                {
                    timeToTransition.floatValue = Mathf.Max(0f, EditorGUILayout.FloatField("Time To Transition", timeToTransition.floatValue));
                }
                else
                {
                    timeToTransition.floatValue = 0f;
                }

                EditorGUILayout.Space(5);

                if (index == 0)
                    DrawInitialParameters(initialParameters, controller, currentAnimation.stringValue, states);

                EditorGUILayout.Space(5);

                DrawTransitionParameters(nextAnimation, transitionParameters, validTransitions);
            }
        }

        private void DrawParameterList(string label, SerializedProperty parameters, bool editable, Color backgroundColor)
        {
            var previousColor = GUI.backgroundColor;
            GUI.backgroundColor = backgroundColor;
            
            using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
            {
                GUI.backgroundColor = previousColor;
                EditorGUILayout.LabelField($"{label} ({parameters.arraySize})", EditorStyles.boldLabel);

                using (new EditorGUI.DisabledScope(!editable))
                {
                    for (var i = 0; i < parameters.arraySize; i++)
                    {
                        var parameter = parameters.GetArrayElementAtIndex(i);
                        var parameterName = FindRelativeAutoProperty(parameter, "ParameterName");
                        var parameterValue = FindRelativeAutoProperty(parameter, "ParameterValue");
                        
                        if (parameterName.stringValue == nameof(HitType))
                        {
                            var hit = FindRelativeAutoProperty(parameter, "HitTypeValue");
                            hit.intValue = (int)(HitType)EditorGUILayout.EnumPopup(parameterName.stringValue, (HitType)hit.intValue);
                        }
                        else if (parameterName.stringValue == nameof(GrabbedType))
                        {
                            var grab = FindRelativeAutoProperty(parameter, "GrabbedTypeValue");
                            grab.intValue = (int)(GrabbedType)EditorGUILayout.EnumPopup(parameterName.stringValue, (GrabbedType)grab.intValue);
                        }
                        else
                            parameterValue.boolValue = EditorGUILayout.Toggle(parameterName.stringValue, parameterValue.boolValue);
                    }
                }
            }
        }
        
        private void DrawInitialParameters(SerializedProperty parameters, AnimatorController controller, string currentAnimation, Dictionary<string, AnimatorState> states)
        {
            if (!states.TryGetValue(currentAnimation, out var currentState))
            {
                parameters.ClearArray();
                return;
            }

            if (!GetInitialParameters(controller, currentState, out var initialValues))
            {
                parameters.ClearArray();
                return;
            }

            if (parameters.arraySize != initialValues.Count)
                parameters.arraySize = initialValues.Count;
            var index = 0;

            foreach (var initialValue in initialValues)
            {
                var parameter = parameters.GetArrayElementAtIndex(index);

                WriteParameter(parameter, initialValue.Key, initialValue.Value);
                index++;
            }

            DrawParameterList("Initial Parameters", parameters, false, InitialParametersColor);
        }
        
        private void WriteParameter(SerializedProperty parameter, string name, int value)
        {
            var isHitType = name == nameof(HitType);
            var isGrabbedType = name == nameof(GrabbedType);
            if (FindRelativeAutoProperty(parameter, "ParameterName").stringValue != (name))
                FindRelativeAutoProperty(parameter, "ParameterName").stringValue = name;
            if (FindRelativeAutoProperty(parameter, "ParameterType").intValue != ((int)((isHitType || isGrabbedType) ? AnimatorControllerParameterType.Int : AnimatorControllerParameterType.Bool)))
                FindRelativeAutoProperty(parameter, "ParameterType").intValue = (int)((isHitType || isGrabbedType) ? AnimatorControllerParameterType.Int : AnimatorControllerParameterType.Bool);
            if (FindRelativeAutoProperty(parameter, "ParameterValue").boolValue != (!isHitType && !isGrabbedType && value != 0))
                FindRelativeAutoProperty(parameter, "ParameterValue").boolValue = !isHitType && !isGrabbedType && value != 0;
            if (FindRelativeAutoProperty(parameter, "HitTypeValue").intValue != (isHitType ? value : 0))
                FindRelativeAutoProperty(parameter, "HitTypeValue").intValue = isHitType ? value : 0;
            if (FindRelativeAutoProperty(parameter, "GrabbedTypeValue").intValue != (isGrabbedType ? value : 0))
                FindRelativeAutoProperty(parameter, "GrabbedTypeValue").intValue = isGrabbedType ? value : 0;
        }

        private bool GetInitialParameters(AnimatorController controller, AnimatorState currentState, out Dictionary<string, int> initialValues)
        {
            if (_initialCache.TryGetValue(currentState, out initialValues)) return true;
            if (_invalidInitial.Contains(currentState)) return false;
            initialValues = _transitionResolver.GetDefaultParameters();
            if (currentState.name == "HitAir" || currentState.name == "HitAirHold")
            {
                if (initialValues.ContainsKey("IsGrounded")) initialValues["IsGrounded"] = 0;
                if (initialValues.ContainsKey(nameof(HitType))) initialValues[nameof(HitType)] = (int)HitType.Air;
            }
            if (currentState.name == "GrabbedFront" || currentState.name == "GrabbedFrontHold" ||
                currentState.name == "GrabbedBack" || currentState.name == "GrabbedBackHold")
            {
                if (initialValues.ContainsKey("IsStartGrab")) initialValues["IsStartGrab"] = 0;
                if (initialValues.ContainsKey("IsGrabbed")) initialValues["IsGrabbed"] = 1;
                if (initialValues.ContainsKey(nameof(GrabbedType)))
                    initialValues[nameof(GrabbedType)] = currentState.name.StartsWith("GrabbedBack") ? (int)GrabbedType.Back : (int)GrabbedType.Front;
            }
            var transitions = _transitionResolver.GetOutgoingTransitions(currentState).Where(t => !t.hasExitTime).ToArray();
            var values = initialValues;
            var names = transitions.SelectMany(t => t.conditions).Select(c => c.parameter).Distinct().Where(values.ContainsKey).ToArray();
            if (!FindValidInitialValues(names, transitions, values, 0))
            {
                _invalidInitial.Add(currentState);
                return false;
            }
            _initialCache[currentState] = initialValues;
            return true;
        }

        private bool FindValidInitialValues(string[] names, AnimatorStateTransition[] transitions, Dictionary<string, int> values, int index)
        {
            if (index == names.Length)
                return !transitions.Any(t => _transitionResolver.ConditionsMet(t, values));
            var name = names[index];
            var original = values[name];
            foreach (var value in _transitionResolver.GetParameterValues(name).OrderBy(v => v == original ? 0 : 1))
            {
                values[name] = value;
                if (FindValidInitialValues(names, transitions, values, index + 1)) return true;
            }
            values[name] = original;
            return false;
        }

        private void DrawTransitionParameters(SerializedProperty nextAnimation, SerializedProperty parameters, Dictionary<string, AnimatorTransitionResolver.ResolvedTransition> validTransitions)
        {
            if (!validTransitions.TryGetValue(nextAnimation.stringValue, out var transition))
            {
                parameters.ClearArray();
                return;
            }

            if (parameters.arraySize != transition.Parameters.Count)
                parameters.arraySize = transition.Parameters.Count;

            var index = 0;

            foreach (var value in transition.Parameters)
            {
                var parameter = parameters.GetArrayElementAtIndex(index);

                WriteParameter(parameter, value.Key, value.Value);
                index++;
            }

            DrawParameterList("Transition Parameters", parameters, false, TransitionParametersColor);
        }

        
       
        private void DrawStringPopup(string label, SerializedProperty property, string[] values)
        {
            const string prefix = "Base Layer.";

            var currentValue = property.stringValue;

            var displayValue = string.IsNullOrEmpty(currentValue)
                ? "None"
                : currentValue.Split('.').Last();

            var rect = EditorGUILayout.GetControlRect();

            rect = EditorGUI.PrefixLabel(rect, new GUIContent(label));

            if (!EditorGUI.DropdownButton(rect, new GUIContent(displayValue), FocusType.Keyboard))
                return;

            var menu = new GenericMenu();
            var propertyPath = property.propertyPath;
            var targetObject = serializedObject.targetObject;

            menu.AddItem(
                new GUIContent("None"), 
                string.IsNullOrEmpty(currentValue),
                () => SetPopupValue(
                    targetObject, propertyPath, string.Empty));

            menu.AddSeparator("");

            foreach (var value in values)
            {
                var selectedValue = value;

                var menuPath = value.StartsWith(prefix)
                    ? value.Substring(prefix.Length)
                    : value;

                menuPath = menuPath.Replace('.', '/');

                menu.AddItem(
                    new GUIContent(menuPath),
                    currentValue == selectedValue,
                    () => SetPopupValue(
                        targetObject,
                        propertyPath,
                        selectedValue));
            }

            menu.DropDown(rect);
        }
        
        
        private void SetPopupValue(UnityEngine.Object targetObject, string propertyPath, string value)
        {
            if (targetObject == null)
                return;

            var serializedTarget = new SerializedObject(targetObject);
            serializedTarget.Update();
            var property = serializedTarget.FindProperty(propertyPath);

            if (property == null)
                return;

            property.stringValue = value;

            serializedTarget.ApplyModifiedProperties();
            Repaint();
        }
    }
}
