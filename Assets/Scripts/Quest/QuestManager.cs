using KatsisVJam.Player;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.Events;

namespace KatsisVJam.Quest
{
    public class QuestManager : MonoBehaviour
    {
        public static QuestManager Instance { private set; get; }

        private readonly Dictionary<QuestType, Quest> _questProgress = new();

        public UnityEvent OnQuestProgression { get; } = new();

        private void Awake()
        {
            Instance = this;
        }

        public void RegisterQuest(NpcController poney)
        {
            _questProgress.Add(poney.Info.Quest, new() { Progress = 0, Poney = poney });
        }

        public void ProgressQuest(QuestType type)
        {
            Assert.IsFalse(type == QuestType.None, "Tried to progress a quest with quest type none");
            _questProgress[type].Progress++;
            OnQuestProgression.Invoke();
        }

        public void ResetQuestProgress(QuestType type)
        {
            _questProgress[type].Progress = 0;
        }

        public int GetQuestProgress(QuestType type) => _questProgress.TryGetValue(type, out var value) ? value.Progress : 0;

        public NpcController GetPoney(QuestType type) => _questProgress[type].Poney;
    }

    public class Quest
    {
        public int Progress { set; get; }
        public NpcController Poney { set; get; }
    }
}
