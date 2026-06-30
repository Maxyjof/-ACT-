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

        public PlayerStateBase StateDead => _stateDead;
        public PlayerStateBase StateGetHurt => _stateGetHurt;
        public PlayerStateBase StateIdle => _stateIdle;
        public PlayerStateBase StateMove => _stateMove;
        public PlayerStateBase StateDefense => _stateDefense;
        public PlayerStateBase StateJump => _stateJump;
        public PlayerStateBase StateDoubleJump => _stateDoubleJump;
        public PlayerStateBase StateFall => _stateFall;
        public PlayerStateBase StateDash => _stateDash;
        public PlayerStateBase StateMeleeAttack_1 => _stateMeleeAttack_1;
        public PlayerStateBase StateMeleeAttack_2 => _stateMeleeAttack_2;
        public PlayerStateBase StateMeleeAttack_3 => _stateMeleeAttack_3;
        public PlayerStateBase StateAirAttack => _stateAirAttack;
        public PlayerStateBase StateSkillAttack => _stateSkillAttack;

        [SerializeField] private string _currentStateName;
        [SerializeField] private PlayerStateMachineParameters _parameters;

        [SerializeField] private PlayerStateBase _stateDead;
        [SerializeField] private PlayerStateBase _stateGetHurt;
        [SerializeField] private PlayerStateBase _stateIdle;
        [SerializeField] private PlayerStateBase _stateMove;
        [SerializeField] private PlayerStateBase _stateDefense;
        [SerializeField] private PlayerStateBase _stateJump;
        [SerializeField] private PlayerStateBase _stateDoubleJump;
        [SerializeField] private PlayerStateBase _stateFall;
        [SerializeField] private PlayerStateBase _stateDash;
        [SerializeField] private PlayerStateBase _stateMeleeAttack_1;
        [SerializeField] private PlayerStateBase _stateMeleeAttack_2;
        [SerializeField] private PlayerStateBase _stateMeleeAttack_3;
        [SerializeField] private PlayerStateBase _stateAirAttack;
        [SerializeField] private PlayerStateBase _stateSkillAttack;

        private PlayerCommandBufferController _commandBuffer;

        public PlayerStateMachine(PlayerController playerController)
        {
            _commandBuffer = playerController.CommandBuffer;

            _parameters = new PlayerStateMachineParameters();
            _parameters.StateMachine = this;
            _parameters.PlayerController = playerController;
            _parameters.InputController = playerController.InputController;
            _parameters.HealthController = playerController.HealthController;
            _parameters.MoveController = playerController.MoveController;
            _parameters.AniController = playerController.AniController;
            _parameters.BodySpriteRenderer = playerController.AniController.BodySpriteRenderer;

            _stateDead = new PlayerStateDead() { Parameters = _parameters };
            _stateGetHurt = new PlayerStateGetHurt() { Parameters = _parameters };
            _stateIdle = new PlayerStateIdle() { Parameters = _parameters };
            _stateMove = new PlayerStateMove() { Parameters = _parameters };
            _stateDefense = new PlayerStateDefense() { Parameters = _parameters };
            _stateJump = new PlayerStateJump() { Parameters = _parameters };
            _stateDoubleJump = new PlayerStateDoubleJump() { Parameters = _parameters };
            _stateFall = new PlayerStateFall() { Parameters = _parameters };
            _stateDash = new PlayerStateDash() { Parameters = _parameters };
            _stateMeleeAttack_1 = new PlayerStateMeleeAttack_1() { Parameters = _parameters };
            _stateMeleeAttack_2 = new PlayerStateMeleeAttack_2() { Parameters = _parameters };
            _stateMeleeAttack_3 = new PlayerStateMeleeAttack_3() { Parameters = _parameters };
            _stateAirAttack = new PlayerStateAirAttack() { Parameters = _parameters };
            _stateSkillAttack = new PlayerStateSkillAttack() { Parameters = _parameters };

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

        public void OnUpdate()
        {
            //获取输入指令缓冲，然后根据状态切换表来决定是否切换状态
            var command = _commandBuffer.PopCommand();

            foreach (var rule in CurrentState.TransitionRules)
            {
                //预期输入符合
                if (rule.Command != command) break;

                //环境条件允许
                var conditionsValid = true;
                foreach (var condition in rule.Conditions)
                {
                    if (!condition.Check(_parameters)) conditionsValid = false;
                }

                if (!conditionsValid) break;

                //那就转移状态
                //TODO:还没写
            }

            CurrentState?.OnUpdate();
        }

        public void OnFixedUpdate() { CurrentState?.OnFixedUpdate(); }
    }
}