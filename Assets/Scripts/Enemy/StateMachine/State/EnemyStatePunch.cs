namespace Game.Enemy
{
    public class EnemyStatePunch : EnemyStateBase
    {
        public override void OnEnter()
        {
            base.OnEnter();

            AniController.PlayPunch();
        }
    }
}