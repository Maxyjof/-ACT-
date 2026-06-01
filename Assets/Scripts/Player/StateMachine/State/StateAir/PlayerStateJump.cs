namespace Game.Player
{
    public class PlayerStateJump : PlayerStateAir
    {
        public override void OnEnter()
        {
            base.OnEnter();

            MoveController.SetVelocityY(PlayerController.JumpSpeed);
        }

        public override void OnFixedUpdate()
        {
            base.OnFixedUpdate();

            if (PlayerController.Velocity.y < 0)
            {
                ChangeState(StateMachine.StateFall);
            }
        }

        protected override void OnDash()
        {
            base.OnDash();

            if (Parameters.HasAlreadyAirDash) return;
            
            Parameters.HasAlreadyAirDash = true;
            ChangeState(StateMachine.StateDash);
        }
    }
}