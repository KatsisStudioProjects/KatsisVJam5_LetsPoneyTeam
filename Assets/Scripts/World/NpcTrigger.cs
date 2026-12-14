using KatsisVJam.Player;

namespace KatsisVJam.World
{
    public class NpcTrigger : ALocationTrigger
    {
        private NpcController _npc;

        private void Awake()
        {
            _npc = GetComponent<NpcController>();
        }

        public override void EnterLocation()
        {
            _npc.Speak();
        }
    }
}
