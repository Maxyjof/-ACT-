namespace Game.Enemy
{
    public class EnemyStateDash : EnemyStateBase
    {
        public override void OnEnter()
        {
            base.OnEnter();

            FaceToPlayer();
            MoveController.SetVelocityX(Parameters.MoveDirection * MoveController.DashSpeed);
            AniController.PlayDash();
        }
    }
}