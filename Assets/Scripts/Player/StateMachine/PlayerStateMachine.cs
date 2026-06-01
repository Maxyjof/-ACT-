using System;
using System.Collections;
using Unity.Collections;
using UnityEngine;

namespace Game.Player
{
    [Serializable]
    public class PlayerStateMachine
    {
        public PlayerStateBase CurrentState { get; private set; }
        public PlayerStateMachineParameters Parameters => _parameters;
        public PlayerController Player => _parameters.PlayerController;

        public PlayerStateBase StateDead { get; private set; }
        public PlayerStateBase StateGetHurt { get; private set; }
        public PlayerStateBase StateIdle { get; private set; }
        public PlayerStateBase StateMove { get; private set; }
        public PlayerStateBase StateDefense { get; private set; }
        public PlayerStateBase StateJump { get; private set; }
        public PlayerStateBase StateDoubleJump { get; private set; }
        public PlayerStateBase StateFall { get; private set; }
        public PlayerStateBase StateDash { get; private set; }
        public PlayerStateBase StateMeleeAttack_1 { get; private set; }
        public PlayerStateBase StateMeleeAttack_2 { get; private set; }
        public PlayerStateBase StateMeleeAttack_3 { get; private set; }
        public PlayerStateBase StateAirAttack { get; private set; }
        public PlayerStateBase StateSkillAttack { get; private set; }

        [SerializeField] private string _currentStateName;
        [SerializeField] private PlayerStateMachineParameters _parameters;

        public PlayerStateMachine(PlayerController playerController)
        {
            _parameters = new PlayerStateMachineParameters();
            _parameters.StateMachine = this;
            _parameters.PlayerController = playerController;
            _parameters.InputController = playerController.InputController;
            _parameters.HealthController = playerController.HealthController;
            _parameters.MoveController = playerController.MoveController;
            _parameters.AniController = playerController.AniController;
            _parameters.BodySpriteRenderer = playerController.AniController.BodySpriteRenderer;

            StateDead = new PlayerStateDead() { Parameters = _parameters };
            StateGetHurt = new PlayerStateGetHurt() { Parameters = _parameters };
            StateIdle = new PlayerStateIdle() { Parameters = _parameters };
            StateMove = new PlayerStateMove() { Parameters = _parameters };
            StateDefense = new PlayerStateDefense() { Parameters = _parameters };
            StateJump = new PlayerStateJump() { Parameters = _parameters };
            StateDoubleJump = new PlayerStateDoubleJump() { Parameters = _parameters };
            StateFall = new PlayerStateFall() { Parameters = _parameters };
            StateDash = new PlayerStateDash() { Parameters = _parameters };
            StateMeleeAttack_1 = new PlayerStateMeleeAttack_1() { Parameters = _parameters };
            StateMeleeAttack_2 = new PlayerStateMeleeAttack_2() { Parameters = _parameters };
            StateMeleeAttack_3 = new PlayerStateMeleeAttack_3() { Parameters = _parameters };
            StateAirAttack = new PlayerStateAirAttack() { Parameters = _parameters };
            StateSkillAttack = new PlayerStateSkillAttack() { Parameters = _parameters };

            ChangeState(StateIdle);
        }

        public void ChangeState(PlayerStateBase state)
        {
            if (CurrentState == state && CurrentState is not PlayerStateGetHurt) return;

            Debug.Log($"StateMachine: {CurrentState} -> {state}");
            CurrentState?.OnExit();
            CurrentState = state;
            CurrentState?.OnEnter();
            _currentStateName = CurrentState?.ToString();
        }

        public void ResetState(PlayerStateBase oldState, float time) { _parameters.PlayerController.StartCoroutine(ResetStateCroutine(oldState, time)); }
        public void ResetToStateFall(PlayerStateBase oldState, float time) { _parameters.PlayerController.StartCoroutine(ResetToStateFallCroutine(oldState, time)); }

        private IEnumerator ResetStateCroutine(PlayerStateBase oldState, float time)
        {
            yield return new WaitForSeconds(time);

            if (oldState == CurrentState)
            {
                ResetState();
            }
        }

        private IEnumerator ResetToStateFallCroutine(PlayerStateBase oldState, float time)
        {
            yield return new WaitForSeconds(time);

            if (oldState == CurrentState)
            {
                ChangeState(StateFall);
            }
        }

        public void ResetState()
        {
            if (_parameters.MoveController.Velocity.y < 0 || !Player.GroundDetection.Detect())
            {
                ChangeState(StateFall);
            }
            else if (_parameters.MoveDirection != 0)
            {
                ChangeState(StateMove);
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