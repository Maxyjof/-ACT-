using UnityEngine;

namespace Game.Player
{
    public class PlayerStateMove : PlayerStateGround
    {
        public override void OnEnter()
        {
            base.OnEnter();

            AniController.PlayMove();
        }

        public override void OnFixedUpdate()
        {
            base.OnFixedUpdate();

            MoveController.SetVelocityX(Parameters.MoveDirection * PlayerController.MoveSpeed);
        }
    }
}