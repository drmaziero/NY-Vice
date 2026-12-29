using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Model.ScriptableObjects
{
    [CreateAssetMenu(fileName = "AICharacterProfile", menuName = "AI/Character Profile")]
    public class AICharacterProfileSO : ScriptableObject
    {
        [field: Header("Character")]
        [field: SerializeField]
        public CharacterId Id { get; set; }
        [field: SerializeField]
        public GameObject Prefab { get; set; }
        
        [field: Header("PreCombat")]
        [field: SerializeField]
        public bool IsPreCombat { get; set; }

        [field: Header("Decision Percent")]
        [field: SerializeField, Range(0, 100)]
        public int MeleeProbability { get; set; } = 40;

        [field: SerializeField, Range(0, 100)] 
        public int DistanceProbability { get; set; } = 30;

        [field: SerializeField, Range(0, 100)] 
        public int GrappleProbability { get; set; } = 20;

        [field: SerializeField, Range(0, 100)] 
        public int RetreatProbability { get; set; } = 10;

        [field: SerializeField, HideInInspector] 
        private int[] PreviousValues { get; set; } = { 40, 30, 20, 10 };
        
        [field: SerializeField, HideInInspector]
        private List<int> EditHistory { get; set; } = new List<int>();

        private void OnValidate()
        {
            int[] values =
            {
                MeleeProbability,
                DistanceProbability,
                GrappleProbability,
                RetreatProbability
            };

            EditHistory ??= new List<int>();

            EditHistory.RemoveAll(i => i < 0 || i >= values.Length);

            var changedIndex = -1;
            var total = 0;

            for (var i = 0; i < values.Length; i++)
            {
                values[i] = Mathf.Clamp(values[i], 0, 100);
                total += values[i];

                if (PreviousValues == null ||
                    PreviousValues.Length != values.Length)
                    continue;

                if (changedIndex == -1 &&
                    values[i] != PreviousValues[i])
                {
                    changedIndex = i;
                }
            }

            if (changedIndex == -1 && total != 100)
                changedIndex = 0;

            if (changedIndex != -1)
            {
                NormalizeProbabilities(values, changedIndex);
            }

            MeleeProbability = values[0];
            DistanceProbability = values[1];
            GrappleProbability = values[2];
            RetreatProbability = values[3];

            PreviousValues = values;
        }
        
        private void NormalizeProbabilities(int[] values, int changedIndex)
        {
            EditHistory.Remove(changedIndex);

            var available = new List<int>();
            var total = 0;

            for (var i = 0; i < values.Length; i++)
            {
                total += values[i];

                if (i != changedIndex && !EditHistory.Contains(i))
                    available.Add(i);
            }

            var difference = 100 - total;
            
            if (available.Count == 0)
            {
                available.Add(EditHistory[0]);
                EditHistory.RemoveAt(0);
            }
            
            var availableTotal = available.Sum(index => values[index]);

            while (difference < 0 && availableTotal < -difference && EditHistory.Count > 0)
            {
                var index = EditHistory[0];

                EditHistory.RemoveAt(0);
                available.Add(index);

                availableTotal += values[index];
            }

            RedistributeProbabilities(values, available, difference);
            
            EditHistory.Add(changedIndex);
        }
        
        private void RedistributeProbabilities(int[] values, List<int> available, int difference)
        {
            if (difference == 0 || available.Count == 0)
                return;

            var availableTotal = available.Sum(index => values[index]);

            var amount = Mathf.Abs(difference);
            var direction = difference > 0 ? 1 : -1;

            var fractions = new int[available.Count];
            var distributed = 0;

            for (var i = 0; i < available.Count; i++)
            {
                var index = available[i];

                var numerator = availableTotal > 0
                    ? values[index] * amount
                    : amount;

                var denominator = availableTotal > 0
                    ? availableTotal
                    : available.Count;

                var adjustment = numerator / denominator;

                fractions[i] = numerator % denominator;
                values[index] += adjustment * direction;
                distributed += adjustment;
            }

            var remaining = amount - distributed;

            while (remaining > 0)
            {
                var bestIndex = 0;

                for (var i = 1; i < fractions.Length; i++)
                {
                    if (fractions[i] > fractions[bestIndex])
                        bestIndex = i;
                }

                values[available[bestIndex]] += direction;
                fractions[bestIndex] = -1;
                remaining--;
            }
        }
    }
}