using KatsisVJam.Poney;
using KatsisVJam.Quest;
using Sketch.VN;
using Sketch.VN.InkleInk;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace KatsisVJam.Player
{
    public class NpcController : APoneyController
    {
        [SerializeField]
        private PoneyInfo _info;

        [SerializeField]
        private SpriteRenderer _bodySprite, _eyesSprite, _legsFIdle, _legsFWalk1, _legsFWalk2, _legsBIdle, _legsBWalk1, _legsBWalk2, _front;

        private SpriteRenderer[] _renderers;
        protected override SpriteRenderer[] Renderers => _renderers;

        private int _filledIndex;

        public bool IsHypnotised => _filledIndex >= 4;

        private bool firstMeet = true;

        private void Awake()
        {
            _renderers = new SpriteRenderer[]
            {
                _bodySprite,
                _eyesSprite,
                _legsFIdle,
                _legsFWalk1,
                _legsFWalk2,
                _legsBIdle,
                _legsBWalk1,
                _legsBWalk2
            };

            _bodySprite.sprite = _info.Bodies[0];
            _eyesSprite.sprite = _info.Eyes[0];
            _legsFIdle.sprite = _info.FIdle;
            _legsFWalk1.sprite = _info.FWalk1;
            _legsFWalk2.sprite = _info.FWalk2;
            _legsBIdle.sprite = _info.BIdle;
            _legsBWalk1.sprite = _info.BWalk1;
            _legsBWalk2.sprite = _info.BWalk2;
            if (_info.BodyTop == null) _front.gameObject.SetActive(false);
            else _front.sprite = _info.BodyTop;
        }

        public void CumInside()
        {
            _filledIndex = Mathf.Clamp(_filledIndex + 1, 0, _info.Bodies.Length - 1);
            _bodySprite.sprite = _info.Bodies[_filledIndex];
            _eyesSprite.sprite = _info.Eyes[_filledIndex];
        }

        public void Speak()
        {
            var hasMinigameReq = QuestManager.Instance.GetQuestProgress(_info.Quest) > 0;
            VNManager.Instance.ShowStory(new InkStory(_info.Story, (state) =>
            {
                state["firstMeet"] = firstMeet;
                state["beforeMinigame"] = true;
                state["haveMinigameReq"] = hasMinigameReq;
                state["sexCount"] = _filledIndex;
            }), onDone: () =>
            {
                if (hasMinigameReq)
                {
                    VNManager.Instance.ShowStory(new InkStory(_info.Story, (state) => { state["firstMeet"] = false; state["beforeMinigame"] = false; }));
                }
                firstMeet = false;
            }, onTags: (name, content) =>
            {
                if (name == "minigame" && content == "start")
                {
                    SceneManager.LoadScene(_info.MinigameScene, LoadSceneMode.Additive);
                    return true;
                }
                return false;
            });
        }
    }
}
