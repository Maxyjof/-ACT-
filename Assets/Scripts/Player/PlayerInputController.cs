using System;
using Game.Events;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Player
{
    [RequireComponent(typeof(PlayerController))]
    public class PlayerInputController : MonoBehaviour
    {
        public event Action OnPlayerIdle;
        public event Action<int> OnPlayerMove;
        public event Action OnPlayerUp;
        public event Action OnPlayerUpCancel;
        public event Action OnPlayerDefense;
        public event Action OnPlayerDefenseCancel;
        public event Action OnMeleePlayerAttack;
        public event Action OnPlayerJump;
        public event Action OnPlayerDash;
        public event Action OnPlayerSkillAttack;
        public event Action OnPlayerUltimate;

        [SerializeField] private InputActionAsset _inputActionAsset;

        private InputActionMap _playerActionMap;
        private InputAction _moveAction;
        private InputAction _upAction;
        private InputAction _defenseAction;
        private InputAction _meleeAttackAction;
        private InputAction _jumpAction;
        private InputAction _dashAction;
        private InputAction _skillAttackAction;
        private InputAction _ultimateAction;

        private void Awake()
        {
            _playerActionMap = _inputActionAsset.FindActionMap("Player");

            _moveAction = _playerActionMap.FindAction("Move");
            _moveAction.performed += OnMove;
            _moveAction.canceled += OnIdle;

            _upAction = _playerActionMap.FindAction("Up");
            _upAction.performed += OnUp;
            _upAction.canceled += OnUpCancel;

            _defenseAction = _playerActionMap.FindAction("Defense");
            _defenseAction.performed += OnDefense;
            _defenseAction.canceled += OnDefenseCancel;

            _meleeAttackAction = _playerActionMap.FindAction("MeleeAttack");
            _meleeAttackAction.performed += OnMeleeAttack;

            _jumpAction = _playerActionMap.FindAction("Jump");
            _jumpAction.performed += OnJump;
            
            _dashAction = _playerActionMap.FindAction("Dash");
            _dashAction.performed += OnDash;

            _skillAttackAction = _playerActionMap.FindAction("SkillAttack");
            _skillAttackAction.performed += OnSkillAttack;

            _ultimateAction = _playerActionMap.FindAction("Ultimate");
            _ultimateAction.performed += OnUltimate;
        }

        private void OnEnable() { _playerActionMap.Enable(); }

        private void OnDisable() { _playerActionMap.Disable(); }

        private void OnDestroy() { _playerActionMap.Dispose(); }

        private void OnIdle(InputAction.CallbackContext ctx)
        {
            OnPlayerIdle?.Invoke();
            EventBus.Publish(new OnPlayerMoveEvent(0));
        }

        private void OnMove(InputAction.CallbackContext ctx)
        {
            var value = ctx.ReadValue<float>();
            var intValue = value > 0f ? 1 : -1;

            OnPlayerMove?.Invoke(intValue);
            EventBus.Publish(new OnPlayerMoveEvent(intValue));
        }

        private void OnUp(InputAction.CallbackContext ctx)
        {
            OnPlayerUp?.Invoke();
            EventBus.Publish(new OnPlayerDefenseEvent());
        }

        private void OnUpCancel(InputAction.CallbackContext ctx)
        {
            OnPlayerUpCancel?.Invoke();
            EventBus.Publish(new OnPlayerDefenseCancelEvent());
        }

        private void OnDefense(InputAction.CallbackContext ctx)
        {
            OnPlayerDefense?.Invoke();
            EventBus.Publish(new OnPlayerDefenseEvent());
        }

        private void OnDefenseCancel(InputAction.CallbackContext ctx)
        {
            OnPlayerDefenseCancel?.Invoke();
            EventBus.Publish(new OnPlayerDefenseCancelEvent());
        }

        private void OnMeleeAttack(InputAction.CallbackContext ctx)
        {
            OnMeleePlayerAttack?.Invoke();
            EventBus.Publish(new OnPlayerMeleeAttackEvent());
        }

        private void OnJump(InputAction.CallbackContext ctx)
        {
            OnPlayerJump?.Invoke();
            EventBus.Publish(new OnPlayerJumpEvent());
        }

        private void OnDash(InputAction.CallbackContext ctx)
        {
            OnPlayerDash?.Invoke();
            EventBus.Publish(new OnPlayerDashEvent());
        }

        private void OnSkillAttack(InputAction.CallbackContext ctx)
        {
            OnPlayerSkillAttack?.Invoke();
            EventBus.Publish(new OnPlayerSkillAttackEvent());
        }

        private void OnUltimate(InputAction.CallbackContext ctx)
        {
            OnPlayerUltimate?.Invoke();
            EventBus.Publish(new OnPlayerUltimateEvent());
        }
    }
}