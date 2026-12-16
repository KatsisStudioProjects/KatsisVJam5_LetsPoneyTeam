using KatsisVJam.Fishing;
using KatsisVJam.Player;
using Sketch.Common;
using Sketch.VN;
using UnityEngine;
using UnityEngine.InputSystem;

namespace KatsisVJam.World
{
    public class ControlManager : MonoBehaviour
    {
        private PlayerInput _pInput;
        private Camera _cam;
        private int _clickTarget;

        private void Awake()
        {
            _pInput = GetComponentInChildren<PlayerInput>();
            _cam = Camera.main;
            _clickTarget = LayerMask.GetMask("ClickTarget", "WorldTrigger");
        }

        public void OnWorldClick(InputAction.CallbackContext value)
        {
            if (VNManager.Instance.IsStoryOngoing)
            {
                if (value.phase != InputActionPhase.Started) VNManager.Instance.DisplayNextDialogue();
                return;
            }

            if (FishingManager.Instance.IsPlaying)
            {
                FishingManager.Instance.ThrowSpear();
                return;
            }

            if (value.phase == InputActionPhase.Started)
            {
                var pos = CursorUtils.GetPosition(_pInput);
                if (pos is { } p)
                {
                    var hit = Physics2D.Raycast(_cam.ScreenToWorldPoint(p), Vector2.zero, 100f, _clickTarget);
                    if (hit.collider != null)
                    {
#if UNITY_EDITOR
                        Debug.Log($"[MOV] Clicked on {hit.collider.name}");
#endif
                        if (hit.collider.TryGetComponent<ALocationTrigger>(out var loc))
                        {
                            PlayerController.Instance.GoTo(loc.RelatedPosition.position, loc);
                        }
                        else
                        {
                            PlayerController.Instance.GoTo(_cam.ScreenToWorldPoint(p), null);
                        }
                    }
                }
            }
        }
    }
}
