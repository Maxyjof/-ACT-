using Game.Events;
using UnityEngine;

namespace Game.Player
{
    public class PlayerStateAir : PlayerStateBase
    {
        public override void OnEnter()
        {
            base.OnEnter();

            MoveController.SetVelocityX(Parameters.MoveDirection * PlayerController.AirMoveSpeed);
            ApplyGravity();
        }

        public override void OnFixedUpdate()
        {
            base.OnFixedUpdate();

            //落地变闲置
            if (PlayerController.Velocity.y == 0 && CurrentState is PlayerStateFall && PlayerController.GroundDetection.Detect())
            {
                ChangeState(StateMachine.StateIdle);
            }

            FaceToMoveDirection();
            ApplyGravity();
        }

        protected override void OnIdle()
        {
            base.OnIdle();

            MoveController.ZeroVelocityX();
        }

        protected override void OnMove(int moveDir)
        {
            base.OnMove(moveDir);

            MoveController.SetVelocityX(moveDir * PlayerController.AirMoveSpeed);
        }

        protected override void OnJump()
        {
            base.OnJump();

            if (Parameters.HasAlreadyDoubleJump) return;

            if (CurrentState is PlayerStateAirAttack) return;

            Parameters.HasAlreadyDoubleJump = true;
            ChangeState(StateMachine.StateDoubleJump);
        }

        protected override void OnMeleeAttack()
        {
            base.OnMeleeAttack();

            if (Parameters.HasAlreadyAirAttack) return;

            if (CurrentState is PlayerStateAirAttack) return;

            Parameters.HasAlreadyAirAttack = true;
            ChangeState(StateMachine.StateAirAttack);
        }
    }
}