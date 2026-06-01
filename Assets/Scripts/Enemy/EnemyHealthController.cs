using System.Collections;
using UnityEngine;

namespace Game.Enemy
{
    public class EnemyHealthController : MonoBehaviour
    {
        public RectTransform HealthBar;

        public float MaxHealth;
        public float CurrentHealth;
        public float UpdateSpeed;

        private EnemyStateMachine _stateMachine;

        private void Start()
        {
            CurrentHealth = MaxHealth;

            _stateMachine = GetComponent<EnemyController>().StateMachine;
        }

        public void GetHurt(Transform target, float damage, float time = 0.2f)
        {
            if (_stateMachine.CurrentState is EnemyStateGetHurt) return;

            Debug.Log($"Enemy: GetHurt From {target.name}");
            _stateMachine.Parameters.GetHurtTarget = target;
            _stateMachine.Parameters.GetHurtTime = time;

            _stateMachine.ChangeState(_stateMachine.StateGetHurt);

            CurrentHealth = Mathf.Clamp(CurrentHealth - damage, 0f, MaxHealth);

            StopCoroutine(nameof(UpdateHealthBar));
            StartCoroutine(UpdateHealthBar(CurrentHealth / MaxHealth * 5f - 5f));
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