using System.Collections;
using UnityEngine;

namespace KatsisVJam.Fishing
{
    public class FishingManager : MonoBehaviour
    {
        [SerializeField]
        private GameObject _fishPrefab;

        [SerializeField]
        private Transform _fishSpawnerLeft, _fishSpawnerRight;

        private void Awake()
        {
            StartCoroutine(ThrowFishesCoroutine());
        }

        public IEnumerator ThrowFishesCoroutine()
        {
            while (true)
            {
                yield return new WaitForSeconds(Random.Range(2f, 4f));
                ThrowFish();
            }
        }

        private void ThrowFish()
        {
            var isLeft = Random.Range(0, 2) == 0;

            var go = Instantiate(_fishPrefab, (isLeft ? _fishSpawnerLeft : _fishSpawnerRight).position, Quaternion.identity);
            go.transform.localScale = new Vector3(go.transform.localScale.x * (isLeft ? 1f : -1f), go.transform.localScale.y, go.transform.localScale.z);

            var fish = go.GetComponent<Fish>();
            var angle = Random.Range(Mathf.PI / 4f, (Mathf.PI / 4f) + (Mathf.PI / 8f));
            fish.FallSpeed = Random.Range(3f, 8f);
            fish.Dir = new Vector2(Mathf.Cos(angle) * (isLeft ? -1f : 1f), Mathf.Sin(angle)) * Random.Range(10f, 20f);
        }
    }
}
