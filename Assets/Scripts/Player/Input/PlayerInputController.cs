using System;
using Game.Events;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Player
{
    [RequireComponent(typeof(PlayerController))]
    public class PlayerInputController : MonoBehaviour
    {
        [SerializeField] private InputActionAsset _inputActionAsset;

        private PlayerCommandBufferController _commandBuffer;

        private InputActionMap _playerActionMap;
        private InputAction _moveAction;
        private InputAction _upAction;
        private InputAction _downAction;
        private InputAction _meleeAttackAction;
        private InputAction _jumpAction;
        private InputAction _dashAction;
        private InputAction _skillAttackAction;
        private InputAction _ultimateAction;

        private void Awake()
        {
            _playerActionMap = _inputActionAsset.FindActionMap("Player");

            _commandBuffer = GetComponent<PlayerCommandBufferController>();

            _moveAction = _playerActionMap.FindAction("Move");

            _upAction = _playerActionMap.FindAction("Up");

            _downAction = _playerActionMap.FindAction("Defense");

            _meleeAttackAction = _playerActionMap.FindAction("MeleeAttack");

            _jumpAction = _playerActionMap.FindAction("Jump");

            _dashAction = _playerActionMap.FindAction("Dash");

            _skillAttackAction = _playerActionMap.FindAction("SkillAttack");

            _ultimateAction = _playerActionMap.FindAction("Ultimate");
        }

        private void OnEnable() { _playerActionMap.Enable(); }

        private void OnDisable() { _playerActionMap.Disable(); }

        private void OnDestroy() { _playerActionMap.Dispose(); }

        private void Update()
        {
            var currentFrameCommand = new PlayerCommand();

            currentFrameCommand.MoveDirection = GetMoveDireciont();
            currentFrameCommand.UpDownDirection = GetUpDownDirection();
            currentFrameCommand.CommandAction = GetCommandAction();

            if (!currentFrameCommand.IsEmpty())
            {
                _commandBuffer.PushCommand(currentFrameCommand);
            }
        }

        private MoveDirection GetMoveDireciont()
        {
            if (_moveAction.ReadValue<float>() > 0f) return MoveDirection.Right;
            if (_moveAction.ReadValue<float>() < 0f) return MoveDirection.Left;

            return MoveDirection.None;
        }

        private UpDownDiretcion GetUpDownDirection()
        {
            if (_downAction.ReadValue<float>() > 0f) return UpDownDiretcion.Down;
            if (_upAction.ReadValue<float>() > 0f) return UpDownDiretcion.Up;

            return UpDownDiretcion.None;
        }

        private CommandAction GetCommandAction()
        {
            if (_ultimateAction.ReadValue<float>() > 0f) return CommandAction.Ultimate;
            if (_meleeAttackAction.ReadValue<float>() > 0f) return CommandAction.MeleeAttack;
            if (_skillAttackAction.ReadValue<float>() > 0f) return CommandAction.SkillAttack;
            if (_jumpAction.ReadValue<float>() > 0f) return CommandAction.Jump;
            if (_dashAction.ReadValue<float>() > 0f) return CommandAction.Dash;

            return CommandAction.None;
        }
    }
}