using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Controller.AI;
using Controller.StateMachine;
using Model;
using UnityEngine;

namespace Manager
{
    public class CharacterManager : MonoBehaviour
    {
        [field: SerializeField]
        private List<CharacterPrefab> CharacterPrefabs { get; set; }

        private Dictionary<CharacterId, GameObject> CharacterPrefabDictionary { get; set; }
        private List<CharacterStateMachine> Characters { get; set; }

        private void Awake()
        {
            CharacterPrefabDictionary = CharacterPrefabs.ToDictionary(x => x.Id, x => x.Prefab);
            Characters = new List<CharacterStateMachine>();
        }

        public void CreateCharacter(CharacterId characterIdId)
        {
            var newCharacter = Instantiate(CharacterPrefabDictionary[characterIdId]);
            var stateMachine = newCharacter.GetComponent<CharacterStateMachine>();
            newCharacter.AddComponent<AICharacterController>().SetStateMachine(stateMachine);
            var aiController = newCharacter.GetComponent<AICharacterController>();
            var target = GameObject.FindGameObjectWithTag("Player");
            //aiController.StartPursuit(target.GetComponent<Rigidbody2D>());
            //aiController.StartPreCombat();
            //aiController.SingleAttack();
            aiController.ComboAttack(3);
            
            Characters.Add(stateMachine);
        }
    }


    [Serializable]
    public struct CharacterPrefab
    {
        [field: SerializeField]
        public CharacterId Id { get; set; }
        [field: SerializeField]
        public GameObject Prefab { get; set; }
    }
}