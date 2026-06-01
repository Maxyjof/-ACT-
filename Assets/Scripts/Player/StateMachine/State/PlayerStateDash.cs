namespace Game.Player
{
    public class PlayerStateDash : PlayerStateBase
    {
        public override void OnEnter()
        {
            base.OnEnter();

            Parameters.HasAlreadyAirDash = true;

            MoveController.SetVelocity(Parameters.FaceDirection * MoveController.DashSpeed, 0f);

            Parameters.IsInvincible = true;

            StateMachine.ResetState(this, 0.2f);
        }

        public override void OnExit()
        {
            base.OnExit();
            
            Parameters.IsInvincible = false;
            MoveController.ZeroVelocityX();
        }

        protected override void OnJump()
        {
            base.OnJump();

            if (Parameters.HasAlreadyDoubleJump) return;

            if (PlayerController.GroundDetection.Detect())
            {
                ChangeState(StateMachine.StateJump);
                return;
            }

            Parameters.HasAlreadyDoubleJump = true;
            ChangeState(StateMachine.StateDoubleJump);
        }
    }
}