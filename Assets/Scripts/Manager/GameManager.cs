using System;
using Model;
using UnityEngine;

namespace Manager
{
    public class GameManager : MonoBehaviour
    {
        [field: SerializeField]
        private CharacterManager CharacterManager { get; set; }
        
        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Space))
                CreateCharacter();
        }

        private void CreateCharacter()
        {
            CharacterManager.CreateCharacter(CharacterId.JDante);
        }
    }
}