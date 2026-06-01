namespace Game.Player
{
    public class PlayerStateAirAttack : PlayerStateAir
    {
        public override void OnEnter()
        {
            base.OnEnter();

            AniController.PlayAirAttack();
        }

        protected override void OnDash()
        {
            base.OnDash();

            if (Parameters.HasAlreadyAirDash) return;

            Parameters.HasAlreadyAirDash = true;
            ChangeState(StateMachine.StateDash);
        }
    }
}