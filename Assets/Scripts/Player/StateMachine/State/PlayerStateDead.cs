namespace Game.Player
{
    public class PlayerStateDead : PlayerStateBase
    {
        public override void OnEnter()
        {
            base.OnEnter();

            MoveController.ZeroVelocityX();
            AniController.PlayDie();
        }
    }
}