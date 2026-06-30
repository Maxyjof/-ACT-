using System;

namespace Game.Player
{
    [Serializable]
    public class StateTransitionRule
    {
        //预期输入
        public PlayerCommand Command;
        //转移到的目标状态
        public string TargetStateName;
        public StateTransitionCondition[] Conditions;
    }
}