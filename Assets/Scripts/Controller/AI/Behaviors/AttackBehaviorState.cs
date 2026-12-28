using System;
using System.Collections.Generic;
using System.Linq;
using Controller.StateMachine;
using UnityEngine;

namespace Controller.AI.Behaviors
{
    public class AttackBehaviorState : BehaviorState
    {
        private float Aggressiveness { get; set; }
        private float ComboProbability { get; set; }
        private float DodgeProbability { get; set; }
        private float CounterAttackProbability { get; set; }
       
        
        private int MeleeAttackProbability { get; set; }
        private int GrapplerAttackProbability { get; set; }
        private int DistanceAttackProbability { get; set; }
        private int RetreatProbability { get; set; }
        
        private int MinComboLength { get; set; }
        private int MaxComboLength { get; set; }
        
        private float MinAttackInterval { get; set; }
        private float MaxAttackInterval { get; set; }
        
        private float PreferredDistance { get; set; }
        private float ReactionTime { get; set; }
        private float RetreatTime { get; set; }
        private float VelocityToDecision { get; set; }

        private Dictionary<CombatDecision, int> MainProbabilities { get; set; }
        
        private bool IsAttacking { get; set; }
        
        public AttackBehaviorState(CharacterStateMachine stateMachine) : base(stateMachine)
        {
            IsAttacking = false;
            
            //Provisorio
            MeleeAttackProbability = 70;
            DistanceAttackProbability = 10;
            GrapplerAttackProbability = 10;
            RetreatProbability = 10;
            
            MainProbabilities = new Dictionary<CombatDecision, int>
            {
                { CombatDecision.Melee, MeleeAttackProbability },
                { CombatDecision.DistanceAttack, DistanceAttackProbability },
                { CombatDecision.Grapple, GrapplerAttackProbability },
                { CombatDecision.Retreat, RetreatProbability }
            };
        }

        private void MakeDecision()
        {
            var mainAction = GetRandomDecision(MainProbabilities);
            Debug.LogWarning($"Action: {mainAction}");
            IsAttacking = mainAction != CombatDecision.Retreat;
        }
        
        private CombatDecision GetRandomDecision(Dictionary<CombatDecision, int> probabilities)
        {
            var total = probabilities.Values.Sum();
            var random = UnityEngine.Random.Range(0, total);

            foreach (var probability in probabilities)
            {
                if (random < probability.Value)
                    return probability.Key;

                random -= probability.Value;
            }

            throw new InvalidOperationException("Invalid combat probabilities.");
        }

        public override void OnEnter()
        {
            MakeDecision();
        }

        public override void OnStay()
        {
            if (IsAttacking)
                MakeDecision();
            else
                StateMachine.TryToIdleCombat();
        }

        public override void OnExit()
        {
        }
    }
}