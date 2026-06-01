using UnityEngine;

namespace Game.Player
{
    public class PlayerAnimatorEventReceiver : MonoBehaviour
    {
        [SerializeField] private PlayerAnimationController _animationController;

        public void OnAttackEnd() { _animationController.OnAttackEnd(); }

        public void OnMeleeComboWindowOpen() { _animationController.OnMeleeComboWindowOpen(); }

        public void OnSkillComboWindowOpen() { _animationController.OnSkillComboWindowOpen(); }

        public void OnStartStateAttack_3() { _animationController.OnStartStateAttack_3(); }
    }
}