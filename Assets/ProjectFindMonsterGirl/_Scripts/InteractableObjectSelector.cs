using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace ProjectFindMonsterGirl
{
    [Serializable]
    public class InteractableObjectSelector
    {
        [NonSerialized]
        private Features _features;
        private int _clickDownObjectLayer;
        private Collider2D _castCollider2D;
        private int _doorLayer;
        private int _characterLayer;

        public InteractableObjectSelector(Features _features)
        {
            this._features = _features;
        }

        public void Initialize()
        {
            _features.input.AddClickDownListener(ClickDown);

            _features.input.AddClickUpListener(ClickUp);
            _doorLayer = LayerMask.NameToLayer("Door");
            _characterLayer = LayerMask.NameToLayer("Character");
        }

        /// <summary>
        /// ClickDown to record ObjectLayer.
        /// </summary>
        public void ClickDown()
        {
            Logy.UnityCommonV01.Debug.Log("ClickDown");

            _castCollider2D = CastGameObjectLayer();
            if (_castCollider2D == null)
                return;
            _clickDownObjectLayer = _castCollider2D.gameObject.layer;
        }

        private Collider2D CastGameObjectLayer()
        {
            Vector2 screenPosition = Mouse.current.position.ReadValue();
            Vector3 _mouseWorldPosition = Camera.main.ScreenToWorldPoint(screenPosition);

            RaycastHit2D hit = Physics2D.Raycast
            (
                (Vector2)_mouseWorldPosition,
                Vector2.zero,
                100f
            );

            if (hit.collider == null)
                return null;

            return hit.collider;
        }

        /// <summary>
        /// Pressing and releasing on the same ObjectLayer calls the specified method.
        /// </summary>
        public void ClickUp()
        {
            Logy.UnityCommonV01.Debug.Log("ClickUp");
            Collider2D _castCollider2D = CastGameObjectLayer();

            if (_castCollider2D == null)
                return;
            if (_clickDownObjectLayer != _castCollider2D.gameObject.layer)
                return;

            ExecuteSelectedObjectMethod();
        }

        private void ExecuteSelectedObjectMethod()
        {
            if (_clickDownObjectLayer == _doorLayer)
                _features.visiting.AnswerDoor();
            else if (_clickDownObjectLayer == _characterLayer)
                _features.room.characterCollider2DIdDictionary[_castCollider2D.GetInstanceID()].Interact();
        }
    }
}