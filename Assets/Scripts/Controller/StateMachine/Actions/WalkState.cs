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
        
        public WalkState(CharacterGameplayController gameplayController, List<Vector2> path, Action<int> onWaypointReached) : base(gameplayController)
        {
            Path = path;
            PathIndex = 0;
            if (onWaypointReached != null)
                OnWayPointReached += onWaypointReached;
        }

        public override void OnEnter()
        {
           GameplayController.SetWalk();
        }

        public override void OnStay()
        {
            var offset = Path[PathIndex] - GameplayController.Rigidbody.position;
            if (offset.magnitude <= 0.05f)
            {
                OnWayPointReached?.Invoke(PathIndex);
                PathIndex++;
                if (PathIndex >= Path.Count)
                    PathIndex = 0;
            }
            else
                GameplayController.MoveCharacter(offset.normalized);
        }

        public override void OnExit()
        {
            GameplayController.ExitWalk();
        }
    }
}