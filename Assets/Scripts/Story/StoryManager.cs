using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace KatsisVJam.Story
{
    public class StoryManager : MonoBehaviour
    {
        public static StoryManager Instance { set; get; }

        [SerializeField]
        private Image _cg, _cgTop;

        [SerializeField]
        private TMP_Text _vnText;

        private void Awake()
        {
            Instance = this;
            _cg.gameObject.SetActive(false);
            _cgTop.gameObject.SetActive(false);
        }

        public void ShowCG(Sprite sprite, Sprite top)
        {
            _cg.gameObject.SetActive(true);
            _cg.sprite = sprite;
            _cgTop.gameObject.SetActive(top != null);
            if (top != null) _cgTop.sprite = top;
        }

        public void HideCG()
        {
            _cg.gameObject.SetActive(false);
            _cgTop.gameObject.SetActive(false);
        }

        public void SetTextNarration()
        {
            _vnText.fontStyle = FontStyles.Italic;
            _vnText.color = new(.1f, .1f, .1f);
        }

        public void SetTextNormal()
        {
            _vnText.fontStyle = FontStyles.Normal;
            _vnText.color = Color.black;
        }
    }
}
