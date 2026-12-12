using UnityEngine;

namespace KatsisVJam.World
{
    public class ForestLocationTrigger : MonoBehaviour
    {
        private void OnTriggerEnter2D(Collider2D collision)
        {
            LocationManager.Instance.GoInForest();
        }
    }
}
