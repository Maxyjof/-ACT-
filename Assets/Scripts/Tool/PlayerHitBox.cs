using Game.Enemy;
using UnityEngine;

namespace Game.Tool
{
    public class PlayerHitBox : MonoBehaviour
    {
        public float Damage;
        public float HurtTime;

        private void OnTriggerStay2D(Collider2D other)
        {
            if (!other.CompareTag("Enemy")) return;

            other.GetComponent<EnemyHealthController>().GetHurt(transform.parent.parent, Damage, HurtTime);
        }
    }
}