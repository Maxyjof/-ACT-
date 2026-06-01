using System;
using UnityEngine;

namespace Game.Enemy
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class EnemyMoveController : MonoBehaviour
    {
        public Rigidbody2D Body => _body;

        public float Gravity;
        public float MoveSpeed;
        public float DashSpeed;

        public float StopChaseMinDistance;

        private Rigidbody2D _body;

        private void Awake() { _body = GetComponent<Rigidbody2D>(); }

        public void ApplyGravity() { _body.velocity += new Vector2(0, Gravity); }

        public void SetVelocityX(float x) { _body.velocity = new Vector2(x, _body.velocity.y); }

        public void SetVelocityY(float y) { _body.velocity = new Vector2(_body.velocity.x, y); }

        public void SetVelocity(float x, float y) { _body.velocity = new Vector2(x, y); }

        public void ZeroVelocityX() { _body.velocity = new Vector2(0, _body.velocity.y); }
    }
}