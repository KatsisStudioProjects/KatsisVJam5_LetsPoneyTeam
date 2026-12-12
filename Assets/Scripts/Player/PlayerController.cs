using UnityEngine;

namespace KatsisVJam.Player
{
    public class PlayerController : MonoBehaviour
    {
        public static PlayerController Instance { private set; get; }

        [SerializeField]
        private float _speed;

        private Rigidbody2D _rb;
        private Vector2? _movTarget;

        private void Awake()
        {
            Instance = this;

            _rb = GetComponent<Rigidbody2D>();
        }

        private void FixedUpdate()
        {
            if (_movTarget is { } tar && Vector2.Distance(transform.position, tar) < .1f)
            {
                _rb.linearVelocity = Vector2.zero;
                _movTarget = null;
            }
        }

        public void GoTo(Vector2 pos)
        {
            _rb.linearVelocity = (pos - (Vector2)transform.position).normalized * _speed;
            _movTarget = pos;
        }
    }
}
