using System;
using System.Collections;
using UnityEngine;

namespace Game.Player
{
    public class PlayerHealthController : MonoBehaviour
    {
        public RectTransform HealthBar;

        public float MaxHealth;
        public float CurrentHealth;
        public float UpdateSpeed;

        private PlayerStateMachine _stateMachine;

        private void Start()
        {
            CurrentHealth = MaxHealth;

            _stateMachine = GetComponent<PlayerController>().StateMachine;
        }

        public void GetHurt(Transform target, float damage, float xPower = 0f, float yPower = 0f, float time = 0.2f)
        {
            if (_stateMachine.Parameters.IsDead) return;
            if (_stateMachine.Parameters.IsInvincible || _stateMachine.CurrentState is PlayerStateGetHurt) return;

            Debug.Log($"GetHurt From {target.name}");
            _stateMachine.Parameters.GetHurtTarget = target;
            _stateMachine.Parameters.GetHurtXPower = xPower;
            _stateMachine.Parameters.GetHurtYPower = yPower;
            _stateMachine.Parameters.GetHurtTime = time;

            _stateMachine.ChangeState(_stateMachine.StateGetHurt);

            CurrentHealth = Mathf.Clamp(CurrentHealth - damage, 0f, MaxHealth);

            StopCoroutine(nameof(UpdateHealthBar));
            StartCoroutine(UpdateHealthBar(CurrentHealth / MaxHealth * 3f - 3f));
        }

        public void GetHeal(float heal)
        {
            CurrentHealth = Mathf.Clamp(CurrentHealth + heal, 0f, MaxHealth);

            StopCoroutine(nameof(UpdateHealthBar));
            StartCoroutine(UpdateHealthBar(CurrentHealth / MaxHealth * 3f - 3f));
        }

        public void Die() { _stateMachine.ChangeState(_stateMachine.StateDead); }

        private IEnumerator UpdateHealthBar(float targetPos)
        {
            while (true)
            {
                HealthBar.anchoredPosition = Vector2.Lerp(HealthBar.anchoredPosition, new Vector2(targetPos, 0f), UpdateSpeed);
                yield return new WaitForEndOfFrame();

                if (Mathf.Abs(HealthBar.anchoredPosition.x - targetPos) < 0.1f)
                {
                    HealthBar.anchoredPosition = new Vector2(targetPos, 0f);
                    yield break;
                }
            }
        }
    }
}