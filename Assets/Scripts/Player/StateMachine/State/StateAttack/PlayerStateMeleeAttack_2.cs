namespace Game.Player
{
    public class PlayerStateMeleeAttack_2 : PlayerStateAttack
    {
        public override void OnEnter()
        {
            base.OnEnter();
            
            AniController.PlayMeleeAttack(2);
        }

        protected override void StartNextMeleeCombo()
        {
            base.StartNextMeleeCombo();
            
            ChangeState(StateMachine.StateMeleeAttack_3);
        }
    }
}