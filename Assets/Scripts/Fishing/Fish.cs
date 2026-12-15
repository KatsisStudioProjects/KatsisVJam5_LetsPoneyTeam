using UnityEngine;

namespace KatsisVJam.Fishing
{
    public class Fish : MonoBehaviour
    {
        public Vector2 Dir { set; get; }
        public float FallSpeed { get; set; }

        private bool _isStuck;

        private Rigidbody2D _rb;
        private SpriteRenderer _sr;

        private void Awake()
        {
            Destroy(gameObject, 10f);
            _rb = GetComponent<Rigidbody2D>();
            _sr = GetComponent<SpriteRenderer>();
        }

        private void FixedUpdate()
        {
            _rb.linearVelocity = _isStuck ? Vector2.zero : Dir;
        }

        private void Update()
        {
            Dir = new(Dir.x, Dir.y - Time.deltaTime * 2f * FallSpeed);
        }

        public void Catch(Transform spear)
        {
            _isStuck = true;
            transform.parent = spear;
            _sr.sortingOrder = 10;
        }
    }
}
