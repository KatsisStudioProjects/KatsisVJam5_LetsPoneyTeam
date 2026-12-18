using Ink.UnityIntegration;
using KatsisVJam.Player;
using KatsisVJam.Quest;
using KatsisVJam.Story;
using Sketch.VN;
using Sketch.VN.InkleInk;
using UnityEngine;

namespace KatsisVJam.World
{
    public class LocationManager : MonoBehaviour
    {
        public static LocationManager Instance { private set; get; }

        [SerializeField]
        private GameObject _forestContainer;

        [SerializeField]
        private InkFile _forestStory;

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
                return false;
            }, onDone: () =>
            {
                _forestContainer.SetActive(false);
            });
        }
    }
}
