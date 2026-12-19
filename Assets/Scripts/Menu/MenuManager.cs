using UnityEngine;
using UnityEngine.SceneManagement;

namespace KatsisVJam.Menu
{
    public class MenuManager : MonoBehaviour
    {
        [SerializeField]
        private GameObject[] _toHide;

        public static bool HideEnd { set; get; } = false;

        private void Awake()
        {
            if (HideEnd)
            {
                foreach (var go in _toHide)
                {
                    go.SetActive(false);
                }
            }
        }

        public void PlayGame()
        {
            SceneManager.LoadScene("Main");
        }
    }
}
