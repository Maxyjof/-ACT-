using Game.Tool;
using UnityEngine;

namespace Game.Enemy
{
    public class EnemyController : MonoBehaviour
    {
        public EnemyStateMachine StateMachine => _stateMachine;
        public EnemyHealthController HealthController { get; private set; }
        public EnemyAnimationController AniController { get; private set; }
        public EnemyMoveController MoveController { get; private set; }

        public BoxColliderDetection2D PunchTargetDetection => _punchTargetDetection;
        public BoxColliderDetection2D DashTargetDetection => _dashTargetDetection;
        public BoxColliderDetection2D DashWallDetection => _dashWallDetection;

        public float MaxHealth => HealthController.MaxHealth;
        public float CurrentHealth => HealthController.CurrentHealth;
        public float Gravity => MoveController.Gravity;

        [SerializeField] private BoxColliderDetection2D _punchTargetDetection;
        [SerializeField] private BoxColliderDetection2D _dashTargetDetection;
        [SerializeField] private BoxColliderDetection2D _dashWallDetection;
        [SerializeField] private EnemyStateMachine _stateMachine;

        private void Start()
        {
            HealthController = GetComponent<EnemyHealthController>();
            AniController = GetComponent<EnemyAnimationController>();
            MoveController = GetComponent<EnemyMoveController>();

            _stateMachine = new EnemyStateMachine(this);
        }

        private void Update() { _stateMachine.OnUpdate(); }

        private void FixedUpdate() { _stateMachine.OnFixedUpdate(); }
    }
}