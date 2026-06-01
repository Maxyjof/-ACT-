using System.Collections;
using UnityEngine;

namespace Game.Player
{
    public class PlayerStateGetHurt : PlayerStateBase
    {
        public override void OnEnter()
        {
            base.OnEnter();

            var direction = Parameters.GetHurtTarget.position.x < PlayerController.transform.position.x ? -1 : 1;
            PlayerController.transform.localScale = new Vector3(direction, 1f, 1f);
            HealthController.HealthBar.localScale = new Vector3(direction, HealthController.HealthBar.localScale.y, HealthController.HealthBar.localScale.z);
            MoveController.SetVelocity(-direction * Parameters.GetHurtXPower, Parameters.GetHurtYPower);

            AniController.PlayGetHurt();
            PlayerController.StartCoroutine(ResumeState());

            if (Parameters.IsDead)
            {
                PlayerController.StopCoroutine(nameof(ResumeState));
            }
        }

        public override void OnFixedUpdate()
        {
            base.OnFixedUpdate();

            if (MoveController.Velocity == Vector2.zero && Parameters.IsDead)
            {
                ChangeState(StateMachine.StateDead);
            }

            ApplyGravity();
        }

        private IEnumerator ResumeState()
        {
            yield return new WaitForSeconds(Parameters.GetHurtTime);

            if (HealthController.CurrentHealth <= 0f)
            {
                ChangeState(StateMachine.StateDead);
            }
            else
            {
                ResetState();
            }
        }
    }
}