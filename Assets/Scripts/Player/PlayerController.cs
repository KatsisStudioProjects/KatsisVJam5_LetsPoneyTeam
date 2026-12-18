using KatsisVJam.World;
using Sketch.VN;
using UnityEngine;

namespace KatsisVJam.Player
{
    public class PlayerController : APoneyController
    {
        [SerializeField]
        private SpriteRenderer[] _bodySprite;
        protected override SpriteRenderer[] Renderers => _bodySprite;

        public static PlayerController Instance { private set; get; }

        protected override float Speed => 5f;

        [SerializeField]
        private TextDisplay _quickInfo;

        private ALocationTrigger _location;

        protected override void Awake()
        {
            base.Awake();

            Instance = this;

            _quickInfo.ToDisplay = string.Empty;
        }

        protected override void ReachTarget()
        {
            base.ReachTarget();

            if (_location != null)
            {
                _location.EnterLocation();
            }
            _location = null;
        }

        public override void GoTo(Vector2 pos, ALocationTrigger location)
        {
            base.GoTo(pos, location);

            _location = location;
            _quickInfo.ToDisplay = string.Empty;

            if (location != null && location.CompareTag("NPC"))
            {
                location.GetComponent<NpcController>().Stop();
            }
        }

        public void ShowQuickInfo(string text)
        {
            _quickInfo.ToDisplay = text;
        }
    }
}
