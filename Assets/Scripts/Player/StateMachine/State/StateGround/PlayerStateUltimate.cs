namespace Game.Player
{
    public class PlayerStateUltimate : PlayerStateGround
    {
        public override void OnEnter()
        {
            base.OnEnter();

            MoveController.ZeroVelocityX();
        }
    }
}