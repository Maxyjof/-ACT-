namespace Game.Player
{
    public class PlayerStateMeleeAttack_1 : PlayerStateAttack
    {
        public override void OnEnter()
        {
            base.OnEnter();
            
            AniController.PlayMeleeAttack(1);
        }

        protected override void StartNextMeleeCombo()
        {
            base.StartNextMeleeCombo();
            
            ChangeState(StateMachine.StateMeleeAttack_2);
        }
    }
}