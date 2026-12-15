using KatsisVJam.World;
using UnityEngine;

namespace KatsisVJam.Quest
{
    public class QuestItem : ALocationTrigger
    {
        [SerializeField]
        private QuestType _type;

        public override void EnterLocation()
        {
            QuestManager.Instance.ProgressQuest(_type);
            Destroy(gameObject);
        }
    }
}
