namespace Game.Player
{
    public class PlayerStateGround : PlayerStateBase
    {
        override public void OnEnter()
        {
            base.OnEnter();

            Parameters.HasAlreadyAirAttack = false;
            Parameters.HasAlreadyDoubleJump = false;
            Parameters.HasAlreadyAirDash = false;

            if (Parameters.MoveDirection != 0 && CurrentState is not PlayerStateDefense)
            {
                ChangeState(StateMachine.StateMove);
            }

            //跳跃预输入
            if (Parameters.IsJumpPreInput)
            {
                Parameters.IsJumpPreInput = false;

                ChangeState(StateMachine.StateJump);
            }
        }

        public override void OnFixedUpdate()
        {
            base.OnFixedUpdate();

            if (Parameters.PlayerController.Velocity.y < 0)
            {
                ChangeState(StateMachine.StateFall);
                return;
            }

            FaceToMoveDirection();
            ApplyGravity();
        }

        protected override void OnIdle()
        {
            base.OnIdle();

            if (CurrentState is PlayerStateDefense) return;

            ChangeState(StateMachine.StateIdle);
        }

        protected override void OnMove(int moveDir)
        {
            base.OnMove(moveDir);

            if (CurrentState is PlayerStateDefense) return;

            ChangeState(StateMachine.StateMove);
        }

        protected override void OnDefense()
        {
            base.OnDefense();
            ChangeState(StateMachine.StateDefense);
        }

        protected override void OnDefenseCancel()
        {
            base.OnDefenseCancel();
            ChangeState(StateMachine.StateIdle);
        }

        protected override void OnMeleeAttack()
        {
            base.OnMeleeAttack();
            ChangeState(StateMachine.StateMeleeAttack_1);
        }

        protected override void OnJump()
        {
            base.OnJump();

            if (CurrentState is PlayerStateDefense) return;

            ChangeState(StateMachine.StateJump);
        }

        protected override void OnDash()
        {
            base.OnDash();

            ChangeState(StateMachine.StateDash);
        }

        protected override void OnSkillAttack()
        {
            base.OnSkillAttack();

            ChangeState(StateMachine.StateSkillAttack);
        }

        protected override void OnUltimate() { base.OnUltimate(); }
    }
}