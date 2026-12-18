using UnityEngine;
using UnityEngine.SceneManagement;

namespace KatsisVJam.Menu
{
    public class MenuManager : MonoBehaviour
    {
        public void PlayGame()
        {
            SceneManager.LoadScene("Main");
        }
    }
}
