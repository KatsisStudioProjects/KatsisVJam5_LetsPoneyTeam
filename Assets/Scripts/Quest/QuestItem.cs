using KatsisVJam.Player;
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
            var poney = QuestManager.Instance.GetPoney(_type);
            if (poney.FirstMeet)
            {
                PlayerController.Instance.ShowQuickInfo(poney.Info.QuestItemDenySentence);
            }
            else if (QuestManager.Instance.GetQuestProgress(_type) >= poney.Info.RequirementCount)
            {
                PlayerController.Instance.ShowQuickInfo("I think I have enough of that for now");
            }
            else
            {
                QuestManager.Instance.ProgressQuest(_type);
                Destroy(gameObject);
            }
        }
    }
}
