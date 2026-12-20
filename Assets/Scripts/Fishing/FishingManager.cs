using KatsisVJam.Audio;
using KatsisVJam.Player;
using KatsisVJam.Poney;
using KatsisVJam.Story;
using Sketch.Common;
using Sketch.VN;
using Sketch.VN.InkleInk;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace KatsisVJam.Fishing
{
    public class FishingManager : MonoBehaviour
    {
        public static FishingManager Instance { private set; get; }

        [SerializeField]
        private GameObject _container;

        [SerializeField]
        private GameObject _fishPrefab;

        [SerializeField]
        private Transform _fishSpawnerLeft, _fishSpawnerRight;

        [SerializeField]
        private Transform _spear;
        private CircleCollider2D _spearColl;

        [SerializeField]
        private TMP_Text _fishLeftText;

        private PlayerInput _pInput;

        public bool IsPlaying => _container.activeInHierarchy;

        private Camera _cam;
        private Vector2 _spearBasePos;

        private float _dist;

        #region SpearThrow
        private bool _canThrow = true;
        private float _throwTimer;
        private bool _isThrowing;
        private Vector2 _throwPos;
        private GameObject _fishCaught;
        #endregion SpearThrow

        private int _fishLeft;

        private NpcController _npc;

        private void Awake()
        {
            Instance = this;

            _pInput = GetComponentInChildren<PlayerInput>();
            _cam = Camera.main;
            _spearColl = _spear.GetComponent<CircleCollider2D>();

            _container.SetActive(false);
            StartCoroutine(ThrowFishesCoroutine());
        }

        public void StartMinigame(NpcController npc)
        {
            _npc = npc;
            _spearBasePos = _spear.position;
            _container.SetActive(true);
            _fishLeft = npc.FilledIndex == 0 ? 1 : (npc.FilledIndex * 5);
            _fishLeftText.text = _fishLeft.ToString();
            BgmManager.Instance.PlayFishing();
        }

        private void EndMinigame()
        {
            _canThrow = true;
            VNManager.Instance.ShowStory(new InkStory(_npc.Info.Story, (state) => {
                state["firstMeet"] = false;
                state["beforeMinigame"] = false;
                state["haveMinigameReq"] = true;
                state["sexCount"] = _npc.FilledIndex;
            }),
                onDone: () =>
                {
                    _container.SetActive(false);
                    _canThrow = true;
                    BgmManager.Instance.PlayVillage();
                },
                onTags: (name, content) =>
                {
                    if (name == "cg")
                    {
                        if (content == "show") StoryManager.Instance.ShowCG(_npc.Info.CG, _npc.Info.Bellies[_npc.FilledIndex]);
                        else if (content == "cum")
                        {
                            StoryManager.Instance.ShowCG(_npc.Info.CG, _npc.Info.Bellies[_npc.FilledIndex + 1]);
                            _npc.CumInside();
                        }
                        else if (content == "hide") StoryManager.Instance.HideCG();
                        return true;
                    }
                    else if (name == "text")
                    {
                        if (content == "narration") StoryManager.Instance.SetTextNarration();
                        else StoryManager.Instance.SetTextNormal();
                        return true;
                    }
                    return false;
                });
        }

        private void Update()
        {
            if (!IsPlaying) return;

            if (!_canThrow)
            {
                _throwTimer -= Time.deltaTime * 3f;
                if (_throwTimer <= 0f)
                {
                    if (_isThrowing)
                    {
                        _isThrowing = false;
                        _throwTimer = 1f;

                        var target = Physics2D.OverlapCircle((Vector2)_spear.position + _spearColl.offset, _spearColl.radius, LayerMask.GetMask("Fish"));
                        if (target != null)
                        {
                            target.GetComponent<Fish>().Catch(_spear);
                            _fishCaught = target.gameObject;

                            if (_npc.IsLastSexScene && _fishLeft <= 5)
                            {
                                EndMinigame();
                                return;
                            }
                        }
                    }
                    else
                    {
                        if (_fishCaught != null)
                        {
                            Destroy(_fishCaught);
                            _fishCaught = null;

                            _fishLeft--;
                            _fishLeftText.text = _fishLeft.ToString();

                            if (_fishLeft <= 0)
                            {
                                EndMinigame();
                                return;
                            }
                        }
                        _canThrow = true;
                    }
                }

                if (_isThrowing) _spear.position = Vector2.Lerp(_throwPos, _spearBasePos, _throwTimer / _dist);
                else _spear.position = Vector2.Lerp(_spearBasePos, _throwPos, _throwTimer);
            }
        }

        public IEnumerator ThrowFishesCoroutine()
        {
            while (true)
            {
                yield return new WaitForSeconds(Random.Range(2f, 4f));
                if (IsPlaying) ThrowFish();
            }
        }

        private void ThrowFish()
        {
            var isLeft = Random.Range(0, 2) == 0;

            var go = Instantiate(_fishPrefab, (isLeft ? _fishSpawnerLeft : _fishSpawnerRight).position, Quaternion.identity);
            go.transform.localScale = new Vector3(go.transform.localScale.x * (isLeft ? -1f : 1f), go.transform.localScale.y, go.transform.localScale.z);

            var fish = go.GetComponent<Fish>();
            var angle = Random.Range((Mathf.PI / 4f) + (Mathf.PI / 16f), (Mathf.PI / 4f) + (Mathf.PI / 8f));
            fish.FallSpeed = Random.Range(3f, 8f);
            fish.Dir = new Vector2(Mathf.Cos(angle) * (isLeft ? 1f : -1f), Mathf.Sin(angle)) * Random.Range(15f, 20f);
        }

        public void ThrowSpear()
        {
            if (_canThrow)
            {
                var pos = CursorUtils.GetPosition(_pInput);
                if (pos is { } p)
                {
                    var clickPos = (Vector2)_cam.ScreenToWorldPoint(p);
                    _canThrow = false;
                    _throwPos = clickPos - _spearColl.offset;
                    _isThrowing = true;
                    _throwTimer = Vector2.Distance(clickPos, _spearColl.offset) / 20f;
                    _dist = _throwTimer;
                }
            }
        }
    }
}
