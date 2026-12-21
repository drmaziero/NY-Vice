using System;
using System.Collections.Generic;
using UnityEngine;

namespace Controller.StateMachine.Actions
{
    public class WalkState : ActionState
    {
        public event Action<int> OnWayPointReached;
        private List<Vector2> Path { get; set; }
        private int PathIndex { get; set; }
        
        public WalkState(CharacterController controller, List<Vector2> path, Action<int> onWaypointReached) : base(controller)
        {
            Path = path;
            PathIndex = 0;
            if (onWaypointReached != null)
                OnWayPointReached += onWaypointReached;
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
                OnWayPointReached?.Invoke(PathIndex);
                PathIndex++;
                if (PathIndex >= Path.Count)
                    PathIndex = 0;
            }
            else
                Controller.MoveCharacter(offset.normalized);
        }

        public override void OnExit()
        {
            Controller.ExitWalk();
        }
    }
}