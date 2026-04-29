using System;
using Cysharp.Threading.Tasks;
using UnityEngine.Events;
using static ProjectFindMonsterGirl.InputModel;

namespace ProjectFindMonsterGirl
{
    [Serializable]
    public class Input
    {
        [NonSerialized]
        private InputModel _model;

        public Input(InputModel _model)
        {
            this._model = _model;
        }

        public void Initialize()
        {
            _model.Initialize();
        }

        public InteractState GetInteractState() => _model.interactState;
        
        public async UniTask SetInteractState(InteractState _set, float _waitTime = 0f)
        {
            if (_waitTime > 0)
                await UniTask.Delay((int)(_waitTime * 1000f));

            if (_model.interactState == InteractState.hDeco && _set == InteractState.none)
                return;

            if(_set == InteractState.hDecoEnd)
            {
                _model.interactState = InteractState.none;
                return;
            }

            _model.interactState = _set;
        }

        public void AddClickDownListener(UnityAction _listener) => _model.clickDownEvent += _listener;

        public void RemoveClickDownListener(UnityAction _listener) => _model.clickDownEvent -= _listener;

        public void AddClickDownNoConditionListener(UnityAction _listener) => _model.clickDownNoConditionEvent += _listener;

        public void RemoveClickDownNoConditionListener(UnityAction _listener) => _model.clickDownNoConditionEvent -= _listener;

        public void AddClickUpListener(UnityAction _listener) => _model.clickUpEvent += _listener;

        public void RemoveClickUpListener(UnityAction _listener) => _model.clickUpEvent -= _listener;

        public void Destroy()
        {
            _model.Destory();
        }
    }
}