using UnityEngine;

namespace Game.Enemy
{
    public class EnemyAnimationController : MonoBehaviour
    {
        [SerializeField] private Animator _animator;
        private EnemyController _enemyController;
        private EnemyStateMachine _stateMachine => _enemyController.StateMachine;

        public void Awake() { _enemyController = GetComponent<EnemyController>(); }

        public void ResumeState() { _stateMachine.ResumeState(); }

        public void OnIdleWindowOpen()
        {
            if (_stateMachine.CurrentState is EnemyStateIdle state)
            {
                state.CanBeChangeState = true;
            }
        }

        public void PlayDead() { _animator.CrossFade("Dead", 01f); }

        public void PlayGetHurt() { _animator.CrossFade("GetHurt", 0.1f); }

        public void PlayIdle() { _animator.CrossFade("Idle", 0.1f); }

        public void PlayMove() { _animator.CrossFade("Move", 0.1f); }

        public void PlayReverseMove() { _animator.CrossFade("ReverseMove", 0.1f); }

        public void PlayPunch() { _animator.CrossFade("Punch", 0.1f); }

        public void PlayDoublePunch() { _animator.CrossFade("DoublePunch", 0.1f); }

        public void PlayDash() { _animator.CrossFade("Dash", 0.1f); }
    }
}