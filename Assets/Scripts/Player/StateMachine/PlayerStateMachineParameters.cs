using System;
using Game.Tool;
using UnityEngine;

namespace Game.Player
{
    [Serializable]
    public class PlayerStateMachineParameters
    {
        [NonSerialized] public PlayerStateMachine StateMachine;
        [NonSerialized] public PlayerController PlayerController;
        [NonSerialized] public PlayerInputController InputController;
        [NonSerialized] public PlayerHealthController HealthController;
        [NonSerialized] public PlayerMoveController MoveController;
        [NonSerialized] public PlayerAnimationController AniController;

        [NonSerialized] public SpriteRenderer BodySpriteRenderer;

        public Transform GetHurtTarget;
        public float GetHurtXPower;
        public float GetHurtYPower;
        public float GetHurtTime;

        public bool IsDead;
        public bool IsInvincible;
        public int MoveDirection;
        public int FaceDirection => (int)PlayerController.transform.localScale.x;
        public bool HasAlreadyAirAttack;
        public bool HasAlreadyDoubleJump;
        public bool HasAlreadyAirDash;

        public bool IsUp;
        public bool IsDown;
        public bool IsJumpPreInput;
        
        //环境参数
        public bool IsGrounded;
        public bool IsAirborne;
    }
}