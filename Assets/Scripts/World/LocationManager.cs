using Ink.UnityIntegration;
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
            _forestContainer.SetActive(true);
            VNManager.Instance.ShowStory(new InkStory(_forestStory, (state) =>
            {
                state["isIntro"] = false;
                state["day"] = DayManager.Instance.CurrentDay;
                state["has_poney"] = 0; // TODO: change when someone is with the player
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
