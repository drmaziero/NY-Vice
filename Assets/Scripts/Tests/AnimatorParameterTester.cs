using System;
using UnityEngine;
using Model;

namespace Tests
{
    [Serializable]
    public class AnimatorParameterTester
    {
        [field: SerializeField]
        public string ParameterName { get; private set; }

        [field: SerializeField]
        public bool ParameterValue { get; private set; }
        
        [field: SerializeField]
        public AnimatorControllerParameterType ParameterType { get; private set; } = AnimatorControllerParameterType.Bool;

        [field: SerializeField]
        public HitType HitTypeValue { get; private set; } = HitType.None;

        [field: SerializeField]
        public GrabbedType GrabbedTypeValue { get; private set; } = GrabbedType.None;
    }
}