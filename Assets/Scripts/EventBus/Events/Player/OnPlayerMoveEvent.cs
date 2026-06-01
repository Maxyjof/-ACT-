namespace Game.Events
{
    public struct OnPlayerMoveEvent
    {
        public int MoveDir;

        public OnPlayerMoveEvent(int moveDir) { MoveDir = moveDir; }
    }
}