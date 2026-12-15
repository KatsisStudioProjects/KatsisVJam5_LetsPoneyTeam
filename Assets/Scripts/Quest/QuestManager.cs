using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Assertions;

namespace KatsisVJam.Quest
{
    public class QuestManager : MonoBehaviour
    {
        public static QuestManager Instance { private set; get; }

        private readonly Dictionary<QuestType, int> _questProgress = new();

        private void Awake()
        {
            Instance = this;
        }

        public void ProgressQuest(QuestType type)
        {
            Assert.IsFalse(type == QuestType.None, "Tried to progress a quest with quest type none");

            if (_questProgress.ContainsKey(type)) _questProgress[type]++;
            else _questProgress.Add(type, 1);
        }

        public int GetQuestProgress(QuestType type) => _questProgress.TryGetValue(type, out var value) ? value : 0;
    }
}
