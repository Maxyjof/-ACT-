using UnityEngine;

namespace Game.Player
{
    public class PlayerAnimationController : MonoBehaviour
    {
        public SpriteRenderer BodySpriteRenderer => _bodySpriteRenderer;
        public SpriteRenderer WeaponSpriteRenderer => _weaponSpriteRenderer;

        [SerializeField] private Animator _animator;
        [SerializeField] private SpriteRenderer _bodySpriteRenderer;
        [SerializeField] private SpriteRenderer _weaponSpriteRenderer;
        private PlayerStateMachine _stateMachine;

        private Color _bodyColor;

        public void Start() { _stateMachine = GetComponent<PlayerController>().StateMachine; }

        public void PlayDie()
        {
            _stateMachine.Parameters.IsDead = true;
            _animator.CrossFade("Dead", 0.1f);
        }

        public void PlayGetHurt() { _animator.CrossFade("GetHurt", 0.1f); }

        public void PlayIdle() { _animator.CrossFade("Idle", 0.1f); }

        public void PlayDefense() { _animator.CrossFade("Defense", 0.1f); }

        public void PlayMove() { _animator.CrossFade("Move", 0.1f); }

        public void PlayMeleeAttack(int number) { _animator.CrossFade($"MeleeAttack_{number}", 0.1f); }

        public void PlayJump() { _animator.CrossFade("Jump", 0.1f); }

        public void PlayFall() { _animator.CrossFade("Fall", 0.1f); }
        public void PlayAirAttack() { _animator.CrossFade("AirAttack", 0.1f); }
        public void PlaySkillAttack() { _animator.CrossFade("SkillAttack", 0.1f); }

        public void OnAttackEnd()
        {
            if (_stateMachine.CurrentState is PlayerStateAttack or PlayerStateAirAttack)
                _stateMachine.ResetState();
            else
            {
                Debug.LogError(_stateMachine.CurrentState);
            }
        }

        public void OnMeleeComboWindowOpen()
        {
            if (_stateMachine.CurrentState is PlayerStateAttack stateAttack)
            {
                stateAttack.IsMeleeComboWindowOpen = true;
            }
            else
            {
                Debug.LogError(_stateMachine.CurrentState);
            }
        }

        public void OnSkillComboWindowOpen()
        {
            if (_stateMachine.CurrentState is PlayerStateAttack stateAttack)
            {
                stateAttack.IsSkillComboWindowOpen = true;
            }
            else
            {
                Debug.LogError(_stateMachine.CurrentState);
            }
        }

        public void OnStartStateAttack_3() { _stateMachine.Parameters.MoveController.SetVelocity(_stateMachine.Parameters.FaceDirection * _stateMachine.Parameters.MoveController.DashSpeed, 0f); }
    }
}