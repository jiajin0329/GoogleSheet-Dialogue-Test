using System;
using UnityEngine;

namespace ProjectFindMonsterGirl
{
    [Serializable]
    public class StaminaModel
    {
        [SerializeField]
        private int _startStamina;
        [SerializeField]
        private int _currentStamina;

        public void Initialize()
        {
            _currentStamina = _startStamina;
        }

        public int GetStartStamina() => _startStamina;

        public int GetStamina() => _currentStamina;

        public void SetStamina(int _set)
        {
            if (_set < 0)
            {
                _currentStamina = 0;
            }
            else
            {
                _currentStamina = _set;
            }
        }

        public void AdjustStamina(int _adjust)
        {
            SetStamina(_currentStamina + _adjust);
        }
    }
}