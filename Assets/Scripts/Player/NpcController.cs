using KatsisVJam.Poney;
using Sketch.VN;
using Sketch.VN.InkleInk;
using UnityEngine;

namespace KatsisVJam.Player
{
    public class NpcController : APoneyController
    {
        [SerializeField]
        private PoneyInfo _info;

        [SerializeField]
        private SpriteRenderer _bodySprite, _eyesSprite, _legsFIdle, _legsFWalk1, _legsFWalk2, _legsBIdle, _legsBWalk1, _legsBWalk2;

        private SpriteRenderer[] _renderers;
        protected override SpriteRenderer[] Renderers => _renderers;

        private int _filledIndex;

        public bool IsHypnotised => _filledIndex >= 4;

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
        }

        public void CumInside()
        {
            _filledIndex = Mathf.Clamp(_filledIndex + 1, 0, _info.Bodies.Length - 1);
            _bodySprite.sprite = _info.Bodies[_filledIndex];
            _eyesSprite.sprite = _info.Eyes[_filledIndex];
        }

        public void Speak()
        {
            VNManager.Instance.ShowStory(new InkStory(_info.Story, (state) =>
            {

            }), onTags: (name, content) =>
            {
                return false;
            });
        }
    }
}
