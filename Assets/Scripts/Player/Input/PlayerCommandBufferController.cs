using UnityEngine;

namespace Game.Player
{
    public class PlayerCommandBufferController : MonoBehaviour
    {
        [SerializeField] private PlayerCommand[] _buffer = new PlayerCommand[10];
        private int _insertIndex;

        public void PushCommand(PlayerCommand command)
        {
            _buffer[_insertIndex] = command;

            _insertIndex = (_insertIndex + 1) % 10;
        }

        public PlayerCommand PopCommand()
        {
            var command = _buffer[_insertIndex];

            _insertIndex = (_insertIndex - 1 < 0) ? (_insertIndex + 9) : (_insertIndex - 1);
            
            return command;
        }
    }
}