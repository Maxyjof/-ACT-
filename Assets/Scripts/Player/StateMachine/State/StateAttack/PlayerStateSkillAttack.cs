namespace Game.Player
{
    public class PlayerStateSkillAttack : PlayerStateAttack
    {
        public override void OnEnter()
        {
            base.OnEnter();

            AniController.PlaySkillAttack();
        }

        protected override void StartNextMeleeCombo()
        {
            base.StartNextMeleeCombo();
            
            //技能攻击后衔接第三段普攻
            ChangeState(StateMachine.StateMeleeAttack_3);
        }
    }
}