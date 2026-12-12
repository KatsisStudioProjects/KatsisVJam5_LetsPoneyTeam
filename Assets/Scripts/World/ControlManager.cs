using KatsisVJam.Player;
using Sketch.Common;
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
            _clickTarget = LayerMask.GetMask("ClickTarget");
        }

        public void OnWorldClick(InputAction.CallbackContext value)
        {
            var pos = CursorUtils.GetPosition(_pInput);
            if (pos is { } p && Physics2D.Raycast(_cam.ScreenToWorldPoint(p), Vector2.zero, 100f, _clickTarget))
            {
                PlayerController.Instance.GoTo(_cam.ScreenToWorldPoint(p));
            }
        }
    }
}
