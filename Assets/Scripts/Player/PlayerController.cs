using UnityEngine;

namespace KatsisVJam.Player
{
    public class PlayerController : MonoBehaviour
    {
        public static PlayerController Instance { private set; get; }

        [SerializeField]
        private float _speed;

        private Rigidbody2D _rb;
        private Animator _anim;
        private Vector2? _movTarget;

        private void Awake()
        {
            Instance = this;

            _rb = GetComponent<Rigidbody2D>();
            _anim = GetComponent<Animator>();
        }

        private void FixedUpdate()
        {
            if (_movTarget is { } tar && Vector2.Distance(transform.position, tar) < .1f)
            {
                _rb.linearVelocity = Vector2.zero;
                _movTarget = null;
            }
            _anim.SetBool("IsWalking", _movTarget.HasValue);
        }

        public void GoTo(Vector2 pos)
        {
            var dir = (pos - (Vector2)transform.position).normalized;
            _rb.linearVelocity = dir * _speed;
            transform.localScale = new Vector3(dir.x > 0f ? -1f : 1f, 1f, 1f);
            _movTarget = pos;
        }
    }
}
