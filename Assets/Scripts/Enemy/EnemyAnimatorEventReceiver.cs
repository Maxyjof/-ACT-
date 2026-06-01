

using UnityEngine;

namespace Game.Enemy
{
    public class EnemyAnimatorEventReceiver : MonoBehaviour
    {
        [SerializeField] private EnemyAnimationController _animationController;

        public void ResumeState()
        {
            _animationController.ResumeState();
        }

        public void OnIdleWindowOpen()
        {
            _animationController.OnIdleWindowOpen();
        }
    }
}