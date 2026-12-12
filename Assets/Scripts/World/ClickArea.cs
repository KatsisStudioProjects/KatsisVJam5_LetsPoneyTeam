using KatsisVJam.Player;
using Sketch.Common;
using UnityEngine;
using UnityEngine.InputSystem;

namespace KatsisVJam.World
{
    public class ClickArea : MonoBehaviour
    {
        [SerializeField]
        private PlayerInput _pInput;

        private Camera _cam;

        private void Awake()
        {
            _cam = Camera.main;
        }

        private void OnMouseUpAsButton()
        {
            var pos = CursorUtils.GetPosition(_pInput);
            if (pos is { } p)
            {
                PlayerController.Instance.GoTo(_cam.ScreenToWorldPoint(p));
            }
        }
    }
}
