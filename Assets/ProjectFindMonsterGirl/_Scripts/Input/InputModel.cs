using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

namespace ProjectFindMonsterGirl
{
    [Serializable]
    public class InputModel
    {
        public InteractState interactState;

        [SerializeField]
        private InputActionAsset _inputActionAsset;
        private InputAction _clickAction;

        public UnityAction clickDownEvent;
        public UnityAction clickDownNoConditionEvent;
        public UnityAction clickUpEvent;

        public enum InteractState
        {
            none,
            openUI,
            hDeco,
            hDecoEnd
        }

        public void Initialize()
        {
            _clickAction = _inputActionAsset.FindAction("Click");
            _clickAction.Enable();

            _clickAction.started += ClickDown;
            _clickAction.canceled += ClickUp;
        }

        public void ClickDown(InputAction.CallbackContext context)
        {
            clickDownNoConditionEvent?.Invoke();

            if (interactState == InteractState.openUI)
                return;

            clickDownEvent?.Invoke();
        }

        public void ClickUp(InputAction.CallbackContext context)
        {
            if (interactState == InteractState.openUI)
                return;

            clickUpEvent?.Invoke();
        }

        public void Destory()
        {
            _clickAction.started -= ClickDown;
            _clickAction.canceled -= ClickUp;
        }
    }
}