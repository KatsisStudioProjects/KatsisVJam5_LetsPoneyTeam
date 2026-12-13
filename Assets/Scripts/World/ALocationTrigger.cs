using UnityEngine;

namespace KatsisVJam.World
{
    public abstract class ALocationTrigger : MonoBehaviour
    {
        [SerializeField]
        private Transform _relatedPosition;
        public Transform RelatedPosition => _relatedPosition;

        public abstract void EnterLocation();
    }
}
