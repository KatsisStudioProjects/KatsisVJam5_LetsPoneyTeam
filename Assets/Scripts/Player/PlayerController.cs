using KatsisVJam.World;
using UnityEngine;

namespace KatsisVJam.Player
{
    public class PlayerController : APoneyController
    {
        [SerializeField]
        private SpriteRenderer[] _bodySprite;
        protected override SpriteRenderer[] Renderers => _bodySprite;

        private static readonly int IsWalkingHash = Animator.StringToHash("IsWalking");

        public static PlayerController Instance { private set; get; }

        [SerializeField]
        private float _speed;

        private Rigidbody2D _rb;
        private Animator _anim;
        private Vector2? _movTarget;

        private ALocationTrigger _location;

        protected override void Awake()
        {
            base.Awake();
            Instance = this;

            _rb = GetComponent<Rigidbody2D>();
            _anim = GetComponent<Animator>();
        }

        private void FixedUpdate()
        {
            if (_movTarget is { } tar && Vector2.Distance(transform.position, tar) < .1f)
            {
                if (_location != null)
                {
                    _location.EnterLocation();
                }

                _rb.linearVelocity = Vector2.zero;
                _movTarget = null;
                _location = null;
            }
            _anim.SetBool(IsWalkingHash, _movTarget.HasValue);
        }

        public void GoTo(Vector2 pos, ALocationTrigger location)
        {
            var dir = (pos - (Vector2)transform.position).normalized;
            _rb.linearVelocity = dir * _speed;
            transform.localScale = new Vector3(dir.x > 0f ? -1f : 1f, 1f, 1f);
            _movTarget = pos;
            _location = location;
        }
    }
}
