using KatsisVJam.World;
using System;
using UnityEngine;

namespace KatsisVJam.Player
{
    public abstract class APoneyController : MonoBehaviour
    {
        protected abstract SpriteRenderer[] Renderers { get; }

        protected abstract float Speed { get; }

        private Rigidbody2D _rb;
        private Animator _anim;
        private Vector2? _movTarget;

        private Transform _targetFollow;

        private Action _onTargetReached;

        private static readonly int IsWalkingHash = Animator.StringToHash("IsWalking");

        protected virtual void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _anim = GetComponent<Animator>();
        }

        protected virtual void Start()
        {
            PoneyManager.Instance.Register(this);
        }

        protected virtual void FixedUpdate()
        {
            if (_targetFollow)
            {
                if (Vector2.Distance(transform.position, _targetFollow.position) < 3f)
                {
                    _rb.linearVelocity = Vector2.zero;
                    _anim.SetBool(IsWalkingHash, false);

                    if (_onTargetReached != null)
                    {
                        _onTargetReached();
                        _onTargetReached = null;
                    }
                }
                else
                {
                    var dir = ((Vector2)_targetFollow.position - (Vector2)transform.position).normalized;
                    transform.localScale = new Vector3(dir.x > 0f ? -1f : 1f, 1f, 1f);
                    _rb.linearVelocity = dir * 5f;
                    _anim.SetBool(IsWalkingHash, true);
                }
            }
            else if (_movTarget is { } tar && Vector2.Distance(transform.position, tar) < .1f)
            {
                ReachTarget();
                _anim.SetBool(IsWalkingHash, false);
            }
            else
            {
                _anim.SetBool(IsWalkingHash, _movTarget.HasValue);
            }
        }

        public virtual void GoTo(Vector2 pos, ALocationTrigger location)
        {
            var dir = (pos - (Vector2)transform.position).normalized;
            _rb.linearVelocity = dir * Speed;
            transform.localScale = new Vector3(dir.x > 0f ? -1f : 1f, 1f, 1f);
            _movTarget = pos;
        }

        public void FollowTarget(Transform t, Action onTargetReached)
        {
            _targetFollow = t;
            _onTargetReached = onTargetReached;
        }

        public void Stop()
        {
            _rb.linearVelocity = Vector2.zero;
            _movTarget = null;
            _anim.SetBool(IsWalkingHash, false);
        }

        protected virtual void ReachTarget()
        {
            Stop();
        }

        public void ApplyLayer(int value)
        {
            foreach (var sr in Renderers)
            {
                sr.sortingLayerID = value;
            }
        }
    }
}
