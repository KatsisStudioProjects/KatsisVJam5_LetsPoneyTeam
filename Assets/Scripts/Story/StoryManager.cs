using UnityEngine;
using UnityEngine.UI;

namespace KatsisVJam.Story
{
    public class StoryManager : MonoBehaviour
    {
        public static StoryManager Instance { set; get; }

        [SerializeField]
        private Image _cg;

        private void Awake()
        {
            _cg.gameObject.SetActive(false);
        }

        public void ShowCG(Sprite sprite)
        {
            _cg.gameObject.SetActive(true);
            _cg.sprite = sprite;
        }

        public void HideCG()
        {
            _cg.gameObject.SetActive(false);
        }
    }
}
