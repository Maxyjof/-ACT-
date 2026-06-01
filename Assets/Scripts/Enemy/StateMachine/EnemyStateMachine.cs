using System;
using System.Collections;
using Game.Player;
using UnityEngine;

namespace Game.Enemy
{
    [Serializable]
    public class EnemyStateMachine
    {
        public EnemyStateBase CurrentState { get; private set; }
        public EnemyStateMachineParameters Parameters => _parameters;
        public EnemyController Enemy => _parameters.EnemyController;

        public EnemyStateBase StateDead { get; private set; }
        public EnemyStateBase StateGetHurt { get; private set; }
        public EnemyStateBase StateIdle { get; private set; }
        public EnemyStateMove StateMove { get; private set; }
        public EnemyStateBase StateDash { get; private set; }
        public EnemyStateBase StatePunch { get; private set; }
        public EnemyStateBase StateDoublePunch { get; private set; }

        [SerializeField] private string _currentStateName;
        [SerializeField] private EnemyStateMachineParameters _parameters;

        public EnemyStateMachine(EnemyController enemyController)
        {
            _parameters = new EnemyStateMachineParameters();
            _parameters.StateMachine = this;
            _parameters.EnemyController = enemyController;
            _parameters.HealthController = enemyController.HealthController;
            _parameters.AniController = enemyController.AniController;
            _parameters.MoveController = enemyController.MoveController;
            _parameters.Player = GameObject.FindWithTag("Player").GetComponent<PlayerController>();

            StateDead = new EnemyStateDead() { Parameters = _parameters };
            StateGetHurt = new EnemyStateGetHurt() { Parameters = _parameters };
            StateIdle = new EnemyStateIdle() { Parameters = _parameters };
            StateMove = new EnemyStateMove() { Parameters = _parameters };
            StateDash = new EnemyStateDash() { Parameters = _parameters };
            StatePunch = new EnemyStatePunch() { Parameters = _parameters };
            StateDoublePunch = new EnemyStateDoublePunch() { Parameters = _parameters };

            ChangeState(StateIdle);
        }

        public void ChangeState(EnemyStateBase state)
        {
            if (CurrentState == state && CurrentState is not EnemyStateGetHurt) return;

            Debug.LogWarning($"EnemyStateMachine: {CurrentState} -> {state}");
            CurrentState?.OnExit();
            CurrentState = state;
            CurrentState?.OnEnter();
            _currentStateName = CurrentState?.ToString();
        }

        public void ResumeState()
        {
            if (_parameters.HealthController.CurrentHealth <= 0f)
            {
                ChangeState(StateDead);
            }
            else
            {
                ChangeState(StateIdle);
            }
        }

        public void OnUpdate() { CurrentState?.OnUpdate(); }

        public void OnFixedUpdate() { CurrentState?.OnFixedUpdate(); }
    }
}