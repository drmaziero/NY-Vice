using System.Collections.Generic;
using UnityEngine;

namespace Controller.StateMachine.Actions
{
    public class WalkState : ActionState
    {
        private List<Vector2> Path { get; set; }
        private int PathIndex { get; set; }
        
        public WalkState(CharacterController controller, List<Vector2> path) : base(controller)
        {
            Path = path;
            PathIndex = 0;
        }

        public override void OnEnter()
        {
           Controller.SetWalk();
        }

        public override void OnStay()
        {
            var offset = Path[PathIndex] - Controller.Rigidbody.position;
            if (offset.magnitude <= 0.05f)
            {
                PathIndex++;
                if (PathIndex >= Path.Count)
                    PathIndex = 0;
                
                offset = Path[PathIndex] - Controller.Rigidbody.position;
            }
            
            Controller.MoveCharacter(offset.normalized);
        }

        public override void OnExit()
        {
            Controller.ExitWalk();
        }
    }
}