namespace Game.Player
{
    public class PlayerStateFall : PlayerStateAir
    {
        public override void OnEnter()
        {
            base.OnEnter();

            AniController.PlayFall();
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