using System;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectFindMonsterGirl
{
    [Serializable]
    public class StaminaView
    {
        [SerializeField]
        private RectTransform _staminaPoint;
        [SerializeField]
        private float _space;
        private GameObject[] _staminaPointArray;
        [SerializeField]
        private GameObject _noStaminaNotification;
        private Button _noStaminaNotificationOKButton;

        public void Initialize(int _stamina)
        {
            _staminaPointArray = new GameObject[_stamina];
            _staminaPointArray[0] = _staminaPoint.gameObject;

            int i;
            for (i = 1; i < _staminaPointArray.Length; i++)
            {
                RectTransform _clone = UnityEngine.Object.Instantiate(_staminaPoint, _staminaPoint.parent);
                Vector3 _targetLocalPosition = _clone.localPosition;
                _targetLocalPosition.x += _space * i;
                _clone.localPosition = _targetLocalPosition;
                _staminaPointArray[i] = _clone.gameObject;
            }

            _noStaminaNotificationOKButton = _noStaminaNotification.transform.GetChild(1).GetComponent<Button>();
        }

        public void ShowStaminaPoints(int _stamina)
        {
            int i;
            //show staminaPoint
            for (i = 0; i < _stamina; i++)
            {
                _staminaPointArray[i].SetActive(true);
            }

            //hide staminaPoint
            for (; i < _staminaPointArray.Length; i++)
            {
                _staminaPointArray[i].SetActive(false);
            }
        }

        public void ShowNoStaminaNotification()
        {
            _noStaminaNotificationOKButton.onClick.RemoveAllListeners();
            _noStaminaNotification.SetActive(true);
            _noStaminaNotificationOKButton.onClick.AddListener(HideNoStaminaNotification);
        }
        
        public void HideNoStaminaNotification()
        {
            _noStaminaNotification.SetActive(false);
        }
    }
}