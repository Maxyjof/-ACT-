using System;
using System.Collections;
using UnityEngine;

namespace Game.Player
{
    public class PlayerStateBase
    {
        public PlayerStateMachineParameters Parameters;
        public PlayerStateMachine StateMachine => Parameters.StateMachine;
        public PlayerStateBase CurrentState => StateMachine.CurrentState;

        public PlayerController PlayerController => Parameters.PlayerController;
        public PlayerInputController InputController => Parameters.InputController;
        public PlayerHealthController HealthController => Parameters.HealthController;
        public PlayerMoveController MoveController => Parameters.MoveController;
        public PlayerAnimationController AniController => Parameters.AniController;

        protected void ChangeState(PlayerStateBase newState) { Parameters.StateMachine.ChangeState(newState); }
        protected void ApplyGravity() { MoveController.AddVelocityY(PlayerController.Gravity); }

        protected void FaceToMoveDirection()
        {
            if (Parameters.MoveDirection == 0) return;

            PlayerController.transform.localScale = new Vector3(Parameters.MoveDirection, 1f, 1f);
            HealthController.HealthBar.localScale = new Vector3(Parameters.MoveDirection, HealthController.HealthBar.localScale.y,
                HealthController.HealthBar.localScale.z);
        }

        public virtual void OnEnter()
        {
            InputController.OnPlayerIdle += OnIdle;
            InputController.OnPlayerMove += OnMove;
            InputController.OnPlayerUp += OnUp;
            InputController.OnPlayerUpCancel += OnUpCancel;
            InputController.OnPlayerDefense += OnDefense;
            InputController.OnPlayerDefenseCancel += OnDefenseCancel;
            InputController.OnMeleePlayerAttack += OnMeleeAttack;
            InputController.OnPlayerJump += OnJump;
            InputController.OnPlayerDash += OnDash;
            InputController.OnPlayerSkillAttack += OnSkillAttack;
            InputController.OnPlayerUltimate += OnUltimate;
        }

        public virtual void OnUpdate() { }

        public virtual void OnFixedUpdate() { }

        public virtual void OnExit()
        {
            InputController.OnPlayerIdle -= OnIdle;
            InputController.OnPlayerMove -= OnMove;
            InputController.OnPlayerUp -= OnUp;
            InputController.OnPlayerUpCancel -= OnUpCancel;
            InputController.OnPlayerDefense -= OnDefense;
            InputController.OnPlayerDefenseCancel -= OnDefenseCancel;
            InputController.OnMeleePlayerAttack -= OnMeleeAttack;
            InputController.OnPlayerJump -= OnJump;
            InputController.OnPlayerDash -= OnDash;
            InputController.OnPlayerSkillAttack -= OnSkillAttack;
            InputController.OnPlayerUltimate -= OnUltimate;
        }

        public void ResetState() { StateMachine.ResetState(); }

        protected virtual void OnIdle() { Parameters.MoveDirection = 0; }

        protected virtual void OnMove(int moveDir) { Parameters.MoveDirection = moveDir; }

        protected virtual void OnUp() { Parameters.IsUp = true; }

        protected virtual void OnUpCancel() { Parameters.IsUp = false; }

        protected virtual void OnDefense() { Parameters.IsDown = true; }

        protected virtual void OnDefenseCancel() { Parameters.IsDown = false; }

        protected virtual void OnMeleeAttack() { }

        protected virtual void OnJump()
        {
            Parameters.IsJumpPreInput = true;

            PlayerController.StopCoroutine(nameof(ClearJumpPreInputFlag));
            PlayerController.StartCoroutine(ClearJumpPreInputFlag());
        }

        protected virtual void OnDash() { }

        protected virtual void OnSkillAttack() { }

        protected virtual void OnUltimate() { }

        private IEnumerator ClearJumpPreInputFlag()
        {
            yield return new WaitForSeconds(0.2f);

            Parameters.IsJumpPreInput = false;
        }
    }
}