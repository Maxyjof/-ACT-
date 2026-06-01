using UnityEngine;

namespace Game.Enemy
{
    public class EnemyStateIdle : EnemyStateBase
    {
        public bool CanBeChangeState;

        public override void OnEnter()
        {
            base.OnEnter();

            CanBeChangeState = false;
            FaceToPlayer();
            MoveController.ZeroVelocityX();
            AniController.PlayIdle();

            if (GetDistanceOfPlayer() < MoveController.StopChaseMinDistance) //贴脸了
            {
                if (StateMachine.StateMove.Timer == 0) //如果之前没远离，就远离
                {
                    Parameters.IsReverseMove = true;
                    ChangeState(StateMachine.StateMove);
                }
                else //如果刚刚之前尝试远离了，但玩家还在靠近，那就主动攻击
                {
                    StateMachine.StateMove.Timer = 0;

                    TryToRandomAttack();
                }
            }
            else if (GetDistanceOfPlayer() > MoveController.StopChaseMinDistance) //远了就靠近
            {
                ChangeState(StateMachine.StateMove, Random.Range(1f, 2f));
            }
        }

        public override void OnFixedUpdate()
        {
            base.OnFixedUpdate();

            if (!CanBeChangeState) return;

            TryToRandomAttack();
        }
    }
}