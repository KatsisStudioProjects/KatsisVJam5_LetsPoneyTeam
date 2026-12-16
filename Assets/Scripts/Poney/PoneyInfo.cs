using Ink.UnityIntegration;
using KatsisVJam.Quest;
using Sketch.VN;
using UnityEngine;

namespace KatsisVJam.Poney
{
    [CreateAssetMenu(menuName = "ScriptableObject/PoneyInfo", fileName = "PoneyInfo")]
    public class PoneyInfo : VNCharacterInfo
    {
        [Header("Story")]
        public InkFile Story;

        [Header("Sprites")]
        public Sprite FIdle;
        public Sprite FWalk1, FWalk2, BIdle, BWalk1, BWalk2;
        public Sprite[] Bodies, Eyes;
        public Sprite BodyTop;

        [Header("Quest")]
        public QuestType Quest;
        public int RequirementCount;
        public string QuestItemDenySentence;
        public Sprite CG;
        public Sprite[] Bellies;
    }
}
