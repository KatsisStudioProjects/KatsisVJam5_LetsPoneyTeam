using UnityEngine;

namespace KatsisVJam.World
{
    public class ForestLocationTrigger : MonoBehaviour
    {
        private void OnTriggerEnter2D(Collider2D collision)
        {
            Debug.Log("trigger");
            LocationManager.Instance.GoInForest();
        }
    }
}
