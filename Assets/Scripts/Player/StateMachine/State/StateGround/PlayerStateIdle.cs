namespace Game.Player
{
    public class PlayerStateIdle : PlayerStateGround
    {
        public override void OnEnter()
        {
            base.OnEnter();

            AniController.PlayIdle();
            
            if (Parameters.MoveDirection != 0)
            {
                ChangeState(StateMachine.StateMove);
                return;
            }

            //MoveController.ZeroVelocityX();
        }
    }
}