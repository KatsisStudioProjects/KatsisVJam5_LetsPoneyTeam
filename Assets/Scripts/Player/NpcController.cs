using KatsisVJam.Fishing;
using KatsisVJam.Poney;
using KatsisVJam.Quest;
using KatsisVJam.Story;
using KatsisVJam.World;
using Sketch.VN;
using Sketch.VN.InkleInk;
using UnityEngine;

namespace KatsisVJam.Player
{
    public class NpcController : APoneyController
    {
        [SerializeField]
        private PoneyInfo _info;
        public PoneyInfo Info => _info;

        [SerializeField]
        private SpriteRenderer _bodySprite, _eyesSprite, _legsFIdle, _legsFWalk1, _legsFWalk2, _legsBIdle, _legsBWalk1, _legsBWalk2, _front;

        [SerializeField]
        private BoxCollider2D _moveArea;

        [SerializeField]
        private bool _isMenu;

        private SpriteRenderer[] _renderers;
        protected override SpriteRenderer[] Renderers => _renderers;

        public int FilledIndex { private set; get; }

        public bool IsHypnotised => FilledIndex >= 3;
        public bool IsLastSexScene => FilledIndex == 2;

        protected override float Speed => 2f;

        public bool FirstMeet { private set; get; } = true;

        protected override void Awake()
        {
            base.Awake();

            _renderers = new SpriteRenderer[]
            {
                _bodySprite,
                _eyesSprite,
                _legsFIdle,
                _legsFWalk1,
                _legsFWalk2,
                _legsBIdle,
                _legsBWalk1,
                _legsBWalk2,
                _front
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

            if (!_isMenu) MoveRandomly();
        }

        protected override void Start()
        {
            if (_isMenu) return;

            base.Start();

            QuestManager.Instance.RegisterQuest(this);
            DayManager.Instance.OnDayChange.AddListener(CheckDay);
            CheckDay();

            if (_info.Quest == QuestType.Cigarette)
            {
                QuestManager.Instance.OnQuestProgression.AddListener(() =>
                {
                    if (IsLastSexScene && QuestManager.Instance.GetQuestProgress(_info.Quest) == _info.RequirementCount - 1)
                    {
                        FollowTarget(PlayerController.Instance.transform, () => { Speak(true); });
                    }
                });
            }
        }

        protected override void ReachTarget()
        {
            base.ReachTarget();

            MoveRandomly();
        }

        public void MoveRandomly()
        {
            var xHalf = _moveArea.size.x / 2f;
            var yHalf = _moveArea.size.y / 2f;

            var p = new Vector2(
                x: _moveArea.transform.position.x + _moveArea.offset.x + Random.Range(-xHalf, xHalf),
                y: _moveArea.transform.position.y + _moveArea.offset.y + Random.Range(-yHalf, yHalf)
            );
            GoTo(p, null);
        }

        private void CheckDay()
        {
            // Hardcoded, should be good enough for the jam
            var day = DayManager.Instance.CurrentDay;
            if (day % 2 == 0)
            {
                if (_info.Quest == QuestType.Stick) gameObject.SetActive(true);
                else if (_info.Quest == QuestType.Cigarette) gameObject.SetActive(false);
            }
            else
            {
                if (_info.Quest == QuestType.Stick) gameObject.SetActive(false);
                else if (_info.Quest == QuestType.Cigarette) gameObject.SetActive(true);
            }
        }

        public void CumInside()
        {
            FilledIndex = Mathf.Clamp(FilledIndex + 1, 0, _info.Bodies.Length - 1);
            _bodySprite.sprite = _info.Bodies[FilledIndex];
            _eyesSprite.sprite = _info.Eyes[FilledIndex];

            QuestManager.Instance.ResetQuestProgress(_info.Quest);

            if (IsHypnotised)
            {
                FollowTarget(PlayerController.Instance.transform, null);
                LocationManager.Instance.FollowingPoney = this;
            }
            else
            {
                DayManager.Instance.CurrentDay++;
            }
        }

        private void OnEnable()
        {
            if (!_isMenu) MoveRandomly();
        }

        public void Speak(bool hasReq = false)
        {
            var hasMinigameReq = _info.Quest != QuestType.None && QuestManager.Instance.GetQuestProgress(_info.Quest) >= _info.RequirementCount;
            VNManager.Instance.ShowStory(new InkStory(_info.Story, (state) =>
            {
                state["firstMeet"] = FirstMeet;
                state["beforeMinigame"] = true;
                state["haveMinigameReq"] = hasReq || hasMinigameReq;
                state["sexCount"] = FilledIndex;
            }),
            onTags: (name, content) =>
            {
                if (name == "cg") // Hardcoded for Puff,, Swift Shot use the one in FishingManager
                {
                    if (content == "show") StoryManager.Instance.ShowCG(Info.CG, null);
                    else if (content == "cum")
                    {
                        CumInside();
                    }
                    else if (content == "hide") StoryManager.Instance.HideCG();
                    return true;
                }
                else if (name == "text")
                {
                    if (content == "narration") StoryManager.Instance.SetTextNarration();
                    else StoryManager.Instance.SetTextNormal();
                    return true;
                }
                return false;
            }, onDone: () =>
            {
                FirstMeet = false;

                if (hasMinigameReq && _info.Quest == QuestType.Stick) FishingManager.Instance.StartMinigame(this);
                else MoveRandomly();
            });
        }
    }
}
