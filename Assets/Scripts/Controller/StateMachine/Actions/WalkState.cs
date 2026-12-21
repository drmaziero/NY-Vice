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
        private float OffsetToFinish { get; set; }
        
        public WalkState(CharacterGameplayController gameplayController, List<Vector2> path, float offset, Action<int> onWaypointReached) : base(gameplayController)
        {
            Path = path;
            PathIndex = 0;
            OffsetToFinish = offset;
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
            if (offset.magnitude <= OffsetToFinish)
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

        public void UpdatePath(int index, Vector2 newPos)
        {
            Path[index] = newPos;
        }
    }
}