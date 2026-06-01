namespace Game.Player
{
    public class PlayerStateMeleeAttack_3 : PlayerStateAttack
    {
        public override void OnEnter()
        {
            base.OnEnter();
            
            AniController.PlayMeleeAttack(3);
        }

        public override void OnExit()
        {
            base.OnExit();
            
            MoveController.ZeroVelocityX();
        }
    }
}