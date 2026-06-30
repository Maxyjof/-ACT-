using System;
using Game.Tool;
using UnityEngine;

namespace Game.Player
{
    public class PlayerController : MonoBehaviour
    {
        public PlayerStateMachine StateMachine { get; private set; }
        public PlayerInputController InputController { get; private set; }
        public PlayerCommandBufferController CommandBuffer { get; private set; }
        public PlayerHealthController HealthController { get; private set; }
        public PlayerMoveController MoveController { get; private set; }
        public PlayerAnimationController AniController { get; private set; }
        public BoxColliderDetection2D GroundDetection => _groundDetection;
        public Vector2 Velocity => MoveController.Velocity;
        public float Gravity => MoveController.Gravity;
        public float MoveSpeed => MoveController.MoveSpeed;
        public float AirMoveSpeed => MoveController.AirMoveSpeed;
        public float JumpSpeed => MoveController.JumpSpeed;
        public float MaxHealth => HealthController.MaxHealth;
        public float CurrentHealth => HealthController.CurrentHealth;

        [SerializeField] private BoxColliderDetection2D _groundDetection;

        private void Start()
        {
            InputController = GetComponent<PlayerInputController>();
            CommandBuffer = GetComponent<PlayerCommandBufferController>();
            HealthController = GetComponent<PlayerHealthController>();
            MoveController = GetComponent<PlayerMoveController>();
            AniController = GetComponent<PlayerAnimationController>();

            StateMachine = new PlayerStateMachine(this);
        }

        private void Update() { StateMachine.OnUpdate(); }

        private void FixedUpdate() { StateMachine.OnFixedUpdate(); }
    }
}