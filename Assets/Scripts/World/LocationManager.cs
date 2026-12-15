using Ink.UnityIntegration;
using KatsisVJam.Game;
using Sketch.VN;
using Sketch.VN.InkleInk;
using UnityEngine;

namespace KatsisVJam.World
{
    public class LocationManager : MonoBehaviour
    {
        public static LocationManager Instance { private set; get; }

        [SerializeField]
        private GameObject _forestContainer;

        [SerializeField]
        private InkFile _forestStory;

        private void Awake()
        {
            Instance = this;
            _forestContainer.SetActive(StaticGameState.State == GameState.FromIntro);
        }

        private void Start()
        {
            if (StaticGameState.State == GameState.FromIntro)
            {
                VNManager.Instance.ShowStory(new InkStory(_forestStory, (state) =>
                {
                    state["isIntro"] = true;
                }), onDone: () =>
                {
                    _forestContainer.SetActive(false);
                });
            }
        }

        public void GoInForest()
        {
            _forestContainer.SetActive(true);
            VNManager.Instance.ShowStory(new InkStory(_forestStory, (state) =>
            {
                state["isIntro"] = false;
            }), onDone: () =>
            {
                _forestContainer.SetActive(false);
            });
        }
    }
}
