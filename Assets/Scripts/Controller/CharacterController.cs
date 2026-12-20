using UnityEngine;
using View;

namespace Controller
{
    public class CharacterController : MonoBehaviour
    {
        [field: SerializeField]
        private CharacterView View { get; set; }

        public void SetIdleCombat() => View.SetIdleCombat();
    }
}