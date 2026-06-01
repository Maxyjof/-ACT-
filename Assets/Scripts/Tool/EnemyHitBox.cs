using Game.Player;
using UnityEngine;

namespace Game.Tool
{
    public class EnemyHitBox : MonoBehaviour
    {
        public float Damage;
        public float XPower;
        public float YPower;
        public float HurtTime;
        
        private void OnTriggerStay2D(Collider2D other)
        {
            if (!other.CompareTag("Player")) return;

            other.GetComponent<PlayerHealthController>().GetHurt(transform.parent.parent, Damage, XPower, YPower, HurtTime);
        }
    }
}