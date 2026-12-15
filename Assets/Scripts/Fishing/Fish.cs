using UnityEngine;

namespace KatsisVJam.Fishing
{
    public class Fish : MonoBehaviour
    {
        public Vector2 Dir { set; get; }
        public float FallSpeed { get; set; }

        private Rigidbody2D _rb;

        private void Awake()
        {
            Destroy(gameObject, 10f);
            _rb = GetComponent<Rigidbody2D>();
        }

        private void FixedUpdate()
        {
            _rb.linearVelocity = Dir;
        }

        private void Update()
        {
            Dir = new(Dir.x, Dir.y - Time.deltaTime * 2f * FallSpeed);
        }
    }
}
