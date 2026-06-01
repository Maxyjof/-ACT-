using System.Collections;
using UnityEngine;

namespace Game.Player
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerMoveController : MonoBehaviour
    {
        public Vector2 Velocity => _body.velocity;

        public float Gravity;
        public float MoveSpeed;
        public float AirMoveSpeed;
        public float JumpSpeed;
        public float DashSpeed;

        private PlayerStateMachine _stateMachine => _player.StateMachine;

        private PlayerController _player;
        private Rigidbody2D _body;

        private void Awake()
        {
            _player = GetComponent<PlayerController>();
            _body = GetComponent<Rigidbody2D>();
        }

        public void SetVelocity(Vector2 velocity) { _body.velocity = velocity; }

        public void SetVelocity(float x, float y) { _body.velocity = new Vector2(x, y); }

        public void SetVelocityX(float x)
        {
            _body.velocity = new Vector2(x, _body.velocity.y);
        }

        public void AddVelocityX(float x) { _body.velocity += new Vector2(x, 0); }

        public void SetVelocityY(float y) { _body.velocity = new Vector2(_body.velocity.x, y); }

        public void AddVelocityY(float y) { _body.velocity += new Vector2(0, y); }

        public void ZeroVelocityX() { _body.velocity = new Vector2(0f, _body.velocity.y); }
    }
}