

using System;
using Game.Player;
using UnityEngine;

namespace Game.Enemy
{
    [Serializable]
    public class EnemyStateMachineParameters
    {
        [NonSerialized] public EnemyStateMachine StateMachine;
        [NonSerialized] public EnemyController EnemyController;
        [NonSerialized] public EnemyHealthController HealthController;
        [NonSerialized] public EnemyAnimationController AniController;
        [NonSerialized]public EnemyMoveController MoveController;

        public PlayerController Player;
        public bool PunchTargetFound;
        public bool DashTargetFound;
        public bool DashWallFound;

        public bool HasAlreadyPunched;
        public bool HasAlreadyDoublePunched;
        public bool HasAlreadyDashed;
        
        public Transform GetHurtTarget;
        public float GetHurtTime;

        public bool IsDead;
        public bool IsReverseMove;
        public int MoveDirection;
        public int FaceDirection => (int)EnemyController.transform.localScale.x;
    }
}