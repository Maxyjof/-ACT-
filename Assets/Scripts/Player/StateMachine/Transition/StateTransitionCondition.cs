using System;

namespace Game.Player
{
    [Serializable]
    public class StateTransitionCondition
    {
        public StateTransitionConditionType ConditionType;

        public bool Check(PlayerStateMachineParameters parameters)
        {
            switch (ConditionType)
            {
                case StateTransitionConditionType.IsGrounded:
                    return parameters.IsGrounded;
                case StateTransitionConditionType.IsAirborne:
                    return parameters.IsAirborne;
            }

            return true;
        }
    }

    public enum StateTransitionConditionType
    {
        None,
        IsGrounded,
        IsAirborne,
    }
}