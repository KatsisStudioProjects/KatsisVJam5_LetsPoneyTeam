using Ink.UnityIntegration;
using KatsisVJam.Audio;
using KatsisVJam.Menu;
using KatsisVJam.Player;
using KatsisVJam.Quest;
using KatsisVJam.Story;
using Sketch.VN;
using Sketch.VN.InkleInk;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace KatsisVJam.World
{
    public class LocationManager : MonoBehaviour
    {
        public static LocationManager Instance { private set; get; }

        [SerializeField]
        private GameObject _forestContainer;

        [SerializeField]
        private InkFile _forestStory;

        [SerializeField]
        private Image _forestBackground;

        [SerializeField]
        private Sprite _meatBackground;

        [SerializeField]
        private Image _forestPony;

        [SerializeField]
        private Sprite[] _forestBellies;

        public APoneyController FollowingPoney { set; get; }

        private int _poneyCount = 0;

        private void Awake()
        {
            Instance = this;
            _forestContainer.SetActive(true);
        }

        private void Start()
        {
            VNManager.Instance.ShowStory(new InkStory(_forestStory, (state) =>
            {
                state["isIntro"] = true;
            }),
            onTags: (name, content) =>
            {
                if (name == "text")
                {
                    if (content == "narration") StoryManager.Instance.SetTextNarration();
                    else StoryManager.Instance.SetTextNormal();
                    return true;
                }
                return false;
            }, onDone: () =>
            {
                _forestContainer.SetActive(false);
                BgmManager.Instance.PlayVillage();
            });
        }

        public void GoInForest()
        {
            var isBringingPony = FollowingPoney != null;

            if (FollowingPoney != null)
            {
                _poneyCount++;
                PoneyManager.Instance.Unregister(FollowingPoney);
                Destroy(FollowingPoney);
                FollowingPoney = null;
            }

            _forestContainer.SetActive(true);
            BgmManager.Instance.PlayForest();
            VNManager.Instance.ShowStory(new InkStory(_forestStory, (state) =>
            {
                state["isIntro"] = false;
                state["day"] = DayManager.Instance.CurrentDay;
                state["has_poney"] = isBringingPony ? _poneyCount : 0;
            }),
            onTags: (name, content) =>
            {
                if (name == "text")
                {
                    if (content == "narration") StoryManager.Instance.SetTextNarration();
                    else StoryManager.Instance.SetTextNormal();
                    return true;
                }
                else if (name == "eat")
                {
                    if (content == "increase") _poneyCount++;
                    _forestPony.sprite = _forestBellies[_poneyCount];
                    return true;
                }
                else if (name == "game" && content == "end")
                {
                    MenuManager.HideEnd = true;
                    SceneManager.LoadScene("Menu");
                    return true;
                }
                return false;
            }, onDone: () =>
            {
                if (isBringingPony)
                {
                    DayManager.Instance.CurrentDay++;
                }
                _forestContainer.SetActive(false);
                BgmManager.Instance.PlayVillage();
            });
        }
    }
}
