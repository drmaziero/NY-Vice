using System;
using System.Collections.Generic;
using System.Linq;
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
            Characters.Add(newCharacter.GetComponent<CharacterStateMachine>());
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