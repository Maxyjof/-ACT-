namespace Game.Enemy
{
    public class EnemyStateGetHurt : EnemyStateBase
    {
        public override void OnEnter()
        {
            base.OnEnter();

            //看向目标
            // var direction = Parameters.GetHurtTarget.position.x < EnemyController.transform.position.x ? -1 : 1;
            // EnemyController.transform.localScale = new Vector3(direction, 1f, 1f);

            AniController.PlayGetHurt();
            ResumeState(Parameters.GetHurtTime);
        }
    }
}