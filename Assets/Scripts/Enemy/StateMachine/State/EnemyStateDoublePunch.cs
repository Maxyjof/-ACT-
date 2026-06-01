namespace Game.Enemy
{
    public class EnemyStateDoublePunch : EnemyStateBase
    {
        public override void OnEnter()
        {
            base.OnEnter();
            
            AniController.PlayDoublePunch();
        }
    }
}