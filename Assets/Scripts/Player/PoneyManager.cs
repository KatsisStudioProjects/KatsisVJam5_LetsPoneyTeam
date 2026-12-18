using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace KatsisVJam.Player
{
    public class PoneyManager : MonoBehaviour
    {
        public static PoneyManager Instance { set; get; }

        private readonly List<APoneyController> _ponies = new();
        private int[] _layers;

        private void Awake()
        {
            Instance = this;

            _layers = new int[]
            {
                SortingLayer.NameToID("PoneyLayer1"),
                SortingLayer.NameToID("PoneyLayer2"),
                SortingLayer.NameToID("PoneyLayer3"),
                SortingLayer.NameToID("PoneyLayer4")
            };
        }

        private void FixedUpdate()
        {
            int index = 0;
            foreach (var p in _ponies.OrderByDescending(x => x.transform.position.y))
            {
                p.ApplyLayer(_layers[index]);
                index++;
            }
        }

        public void Register(APoneyController poney)
        {
            _ponies.Add(poney);
        }


        public void Unregister(APoneyController poney)
        {
            _ponies.Remove(poney);
        }
    }
}
