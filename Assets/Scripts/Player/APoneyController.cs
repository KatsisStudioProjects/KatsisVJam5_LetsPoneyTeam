using UnityEngine;

namespace KatsisVJam.Player
{
    public abstract class APoneyController : MonoBehaviour
    {
        protected abstract SpriteRenderer[] Renderers { get; }

        protected virtual void Awake()
        {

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
