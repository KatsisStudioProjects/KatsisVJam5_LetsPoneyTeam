using UnityEngine;

namespace KatsisVJam.Utils
{
    public class FollowOnX : MonoBehaviour
    {
        [SerializeField]
        private Transform _target;

        private void LateUpdate()
        {
            transform.position = new(
                _target.position.x,
                _target.position.y,
                transform.position.z
            );
        }
    }
}
