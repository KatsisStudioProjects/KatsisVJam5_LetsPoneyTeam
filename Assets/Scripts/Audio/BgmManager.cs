using UnityEngine;

namespace KatsisVJam.Audio
{
    public class BgmManager : MonoBehaviour
    {
        public static BgmManager Instance { private set; get; }

        private AudioSource _source;

        [SerializeField]
        private AudioClip _forest, _fishing, _village;

        private void Awake()
        {
            Instance = this;

            _source = GetComponentInChildren<AudioSource>();
        }

        public void PlayVillage()
        {
            _source.clip = _village;
            _source.Play();
        }

        public void PlayForest()
        {
            _source.clip = _forest;
            _source.Play();
        }

        public void PlayFishing()
        {
            _source.clip = _fishing;
            _source.Play();
        }
    }
}
