using UnityEngine;

namespace Game.Player
{
    public class PlayerStateAttack : PlayerStateBase
    {
        public bool IsMeleeComboWindowOpen;
        public bool IsSkillComboWindowOpen;

        public override void OnEnter()
        {
            base.OnEnter();

            IsMeleeComboWindowOpen = false;
            IsSkillComboWindowOpen = false;

            MoveController.ZeroVelocityX();
        }

        protected virtual void StartNextMeleeCombo() { }

        protected virtual void StartNextSkillCombo() { }

        protected override void OnMeleeAttack()
        {
            base.OnMeleeAttack();

            //判断当前是否是近战连段窗口期，是就连段
            if (IsMeleeComboWindowOpen)
            {
                StartNextMeleeCombo();
            }
        }

        protected override void OnSkillAttack()
        {
            base.OnSkillAttack();

            //判断当前是否是技能连段窗口期，是就连段
            if (IsSkillComboWindowOpen)
            {
                StartNextSkillCombo();
            }
        }
    }
}