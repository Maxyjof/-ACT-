using System;

namespace Game.Player
{
    [Serializable]
    public struct PlayerCommand
    {
        public MoveDirection MoveDirection;
        public UpDownDiretcion UpDownDirection;

        public CommandAction CommandAction;

        public bool IsEmpty()
        {
            return MoveDirection == MoveDirection.None
                   && UpDownDirection == UpDownDiretcion.None
                   && CommandAction == CommandAction.None;
        }

        public bool Equals(PlayerCommand other)
        {
            return MoveDirection == other.MoveDirection
                   && UpDownDirection == other.UpDownDirection
                   && CommandAction == other.CommandAction;
        }

        public static bool operator ==(PlayerCommand a, PlayerCommand b) { return a.Equals(b); }

        public static bool operator !=(PlayerCommand a, PlayerCommand b) { return !a.Equals(b); }
    }

    public enum MoveDirection
    {
        None,
        Left,
        Right
    }

    public enum UpDownDiretcion
    {
        None,
        Up,
        Down
    }

    public enum CommandAction
    {
        None,
        MeleeAttack,
        Jump,
        Dash,
        SkillAttack,
        Ultimate
    }
}