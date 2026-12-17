using UnityEngine;
using UnityEngine.Events;

namespace KatsisVJam.Quest
{
    public class DayManager : MonoBehaviour
    {
        public static DayManager Instance { set; get; }

        public UnityEvent OnDayChange { get; } = new();

        private int _currentDay;
        public int CurrentDay
        {
            set
            {
                _currentDay = value;
                OnDayChange?.Invoke();
            }
            get => _currentDay;
        }

        private void Awake()
        {
            Instance = this;
        }
    }
}
