using UnityEngine;

namespace KatsisVJam.World
{
    public class ForestLocationTrigger : ALocationTrigger
    {
        public override void EnterLocation()
        {
            LocationManager.Instance.GoInForest();
        }
    }
}
