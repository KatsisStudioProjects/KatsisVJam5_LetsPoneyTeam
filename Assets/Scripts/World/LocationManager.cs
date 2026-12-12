using UnityEngine;

namespace KatsisVJam.World
{
    public class LocationManager : MonoBehaviour
    {
        public static LocationManager Instance { private set; get; }

        [SerializeField]
        private GameObject _forestContainer;

        private void Awake()
        {
            Instance = this;
            _forestContainer.SetActive(false);
        }

        public void GoInForest()
        {
            _forestContainer.SetActive(true);
        }
    }
}
