using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tests
{
    [Serializable]
    public class TransitionTester
    {
        [field: SerializeField]
        public string CurrentAnimation { get; private set; }

        [field: SerializeField]
        public string NextAnimation { get; private set; }

        [field: SerializeField]
        public float TimeToTransition { get; private set; }

        [field: SerializeField]
        public List<AnimatorParameterTester> InitialParameters { get; private set; } = new();

        [field: SerializeField]
        public List<AnimatorParameterTester> TransitionParameters { get; private set; } = new();
    }
}