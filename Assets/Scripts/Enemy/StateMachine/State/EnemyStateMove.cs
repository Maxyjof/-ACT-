using UnityEngine;

namespace Game.Enemy
{
    public class EnemyStateMove : EnemyStateBase
    {
        public int Timer;
        
        public override void OnEnter()
        {
            base.OnEnter();

            FaceToPlayer();

            if (Parameters.IsReverseMove)
            {
                AniController.PlayReverseMove();
                ResumeState(2f);
            }
            else
            {
                Timer = 0;
                AniController.PlayMove();
            }
        }

        public override void OnFixedUpdate()
        {
            base.OnFixedUpdate();

            if (Parameters.IsReverseMove)
            {
                Timer++;

                if (Timer >= 100)
                {
                    ChangeState(StateMachine.StateIdle);
                }
            }
            
            if (!Parameters.IsReverseMove && GetDistanceOfPlayer() <= MoveController.StopChaseMinDistance)
            {
                ChangeState(StateMachine.StateIdle);
            }

            MoveController.SetVelocityX((Parameters.IsReverseMove ? -0.25f : 1f) * Parameters.FaceDirection * MoveController.MoveSpeed);
        }

        public override void OnExit()
        {
            base.OnExit();

            Parameters.IsReverseMove = false;
        }

        protected override void OnPunchTargetFound(Collider2D target)
        {
            base.OnPunchTargetFound(target);

            if (!Parameters.HasAlreadyPunched)
            {
                Parameters.HasAlreadyDoublePunched = false;
                Parameters.HasAlreadyPunched = true;
                ChangeState(StateMachine.StatePunch);
            }
            else
            {
                Parameters.HasAlreadyPunched = false;
                Parameters.HasAlreadyDoublePunched = true;
                ChangeState(StateMachine.StateDoublePunch);
            }
        }
    }
}