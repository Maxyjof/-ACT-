namespace Game.Enemy
{
    public class EnemyStateDead : EnemyStateBase
    {
        public override void OnEnter()
        {
            base.OnEnter();
            
            AniController.PlayDead();
        }
    }
}