using System;
using UnityEngine;
using View;
using Random = UnityEngine.Random;

namespace Controller
{
    public class CharacterController : MonoBehaviour
    {
        [field: SerializeField]
        private CharacterView View { get; set; }
        [field: SerializeField]
        public Rigidbody2D Rigidbody { get; private set; }
        [field: SerializeField]
        private float MovementSpeed { get; set; }
        
        private bool IsMotion { get; set; }
        

        public void SetIdleCombat() => View.StartIdleCombat();
        public void ExitIdleCombat() => View.ExitIdleCombat();

        public void SetWalk() => View.StartWalk();

        public void ExitWalk()
        {
            View.ExitWalk();
            Rigidbody.velocity = Vector2.zero;
        }

        public void MoveCharacter(Vector2 direction)
        {
            Rigidbody.velocity = direction * MovementSpeed;
            View.SetFacingDirection(direction);
        }
        
    }
}