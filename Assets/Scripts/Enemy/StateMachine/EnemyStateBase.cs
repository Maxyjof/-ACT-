using System.Collections;
using Game.Player;
using UnityEngine;

namespace Game.Enemy
{
    public class EnemyStateBase
    {
        public EnemyStateMachineParameters Parameters;
        public EnemyStateMachine StateMachine => Parameters.StateMachine;
        public EnemyStateBase CurrentState => StateMachine.CurrentState;

        public EnemyController EnemyController => Parameters.EnemyController;
        public EnemyHealthController HealthController => Parameters.HealthController;
        public EnemyAnimationController AniController => Parameters.AniController;
        public EnemyMoveController MoveController => Parameters.MoveController;
        public PlayerController Player => Parameters.Player;

        protected void ChangeState(EnemyStateBase newState)
        {
            EnemyController.StopCoroutine(nameof(ChangeStateCoroutine));

            Parameters.StateMachine.ChangeState(newState);
        }

        protected void ChangeState(EnemyStateBase newState, float delayTime)
        {
            EnemyController.StopCoroutine(nameof(ChangeStateCoroutine));

            EnemyController.StartCoroutine(ChangeStateCoroutine(newState, delayTime));
        }

        protected IEnumerator ChangeStateCoroutine(EnemyStateBase newState, float delayTime)
        {
            yield return new WaitForSeconds(delayTime);

            ChangeState(newState);
        }

        protected void TryToRandomAttack()
        {
            if (Random.Range(0f, 100f) >= 70)
            {
                if (!Parameters.PunchTargetFound) return;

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
            else
            {
                if (Parameters.DashTargetFound && !Parameters.DashWallFound) return;

                ChangeState(StateMachine.StateDash);
            }
        }

        protected float GetDistanceOfPlayer(bool withSymbol = false)
        {
            if (withSymbol)
            {
                return EnemyController.transform.position.x - Player.transform.position.x;
            }
            else
            {
                return Mathf.Abs((Player.transform.position.x - EnemyController.transform.position.x));
            }
        }

        protected void FaceToMoveDirection()
        {
            if (Parameters.MoveDirection == 0) return;

            EnemyController.transform.localScale = new Vector3(Parameters.MoveDirection, 1f, 1f);
            HealthController.HealthBar.localScale = new Vector3(Parameters.MoveDirection, HealthController.HealthBar.localScale.y, HealthController.HealthBar.localScale.z);
        }

        protected void FaceToPlayer()
        {
            if (Player != null)
            {
                Parameters.MoveDirection = Player.transform.position.x < EnemyController.transform.position.x ? -1 : 1;
                FaceToMoveDirection();
            }
        }

        protected void ResumeState(float delayTime) { EnemyController.StartCoroutine(ResumeStateCoroutine(delayTime)); }

        protected IEnumerator ResumeStateCoroutine(float time)
        {
            yield return new WaitForSeconds(time);

            ResumeState();
        }

        protected void ResumeState() { StateMachine.ResumeState(); }

        protected void ApplyGravity() { MoveController.ApplyGravity(); }

        public virtual void OnEnter()
        {
            EnemyController.PunchTargetDetection.OnTouched += OnPunchTargetFound;
            EnemyController.PunchTargetDetection.OnLeave += OnPunchTargetLeave;

            EnemyController.DashTargetDetection.OnTouched += OnDashTargetFound;
            EnemyController.DashTargetDetection.OnLeave += OnDashTargetLeave;

            EnemyController.DashWallDetection.OnTouched += OnDashWallFound;
            EnemyController.DashWallDetection.OnLeave += OnDashWallLeave;
        }

        public virtual void OnUpdate() { }

        public virtual void OnFixedUpdate() { ApplyGravity(); }

        public virtual void OnExit()
        {
            EnemyController.PunchTargetDetection.OnTouched -= OnPunchTargetFound;
            EnemyController.PunchTargetDetection.OnLeave -= OnPunchTargetLeave;

            EnemyController.DashTargetDetection.OnTouched -= OnDashTargetFound;
            EnemyController.DashTargetDetection.OnLeave -= OnDashTargetLeave;

            EnemyController.DashWallDetection.OnTouched -= OnDashWallFound;
            EnemyController.DashWallDetection.OnLeave -= OnDashWallLeave;
        }

        protected virtual void OnPunchTargetFound(Collider2D target) { Parameters.PunchTargetFound = true; }

        protected virtual void OnPunchTargetLeave(Collider2D target) { Parameters.PunchTargetFound = false; }

        protected void OnDashTargetFound(Collider2D target) { Parameters.DashTargetFound = true; }

        protected void OnDashTargetLeave(Collider2D target) { Parameters.DashTargetFound = false; }

        protected virtual void OnDashWallFound(Collider2D target) { Parameters.DashWallFound = true; }

        protected virtual void OnDashWallLeave(Collider2D target) { Parameters.DashWallFound = false; }
    }
}