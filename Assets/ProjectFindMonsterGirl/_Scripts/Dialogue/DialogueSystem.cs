using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Logy.UnityCommonV01;
using UnityEngine.Events;
using static ProjectFindMonsterGirl.InputModel;

namespace ProjectFindMonsterGirl
{
    public class DialogueSystem
    {
        [NonSerialized]
        private DialogueSystemModel _model;
        [NonSerialized]
        private DialogueSystemView _view;
        [NonSerialized]
        private Input _input;

        public DialogueSystem(DialogueSystemModel _model, DialogueSystemView _view, Input _input)
        {
            this._model = _model;
            this._view = _view;
            this._input = _input;
        }

        public async UniTask Initialize()
        {
            await _model.Initialize();
            _view.Initialize();

            _model.executeEvent += _view.Execute;
            _model.openUIEvent += _view.OpenUI;
            _model.sayEvent += _view.SetContentText;
            _model.setDialogueImageEvent += _view.SetDialogueImage;
            _model.showSelection1Event += _view.SetButton1Name;
            _model.showSelection2Event += _view.SetButton2Name;
            _model.showSelection3Event += _view.SetButton3Name;
            _model.internalCloseUIEvent += InternalCloseUIListener;

            _view.button1.onClick.AddListener(_model.CallSelection1Listener);
            _view.button2.onClick.AddListener(_model.CallSelection2Listener);
            _view.button3.onClick.AddListener(_model.CallSelection3Listener);

            _input.AddClickDownNoConditionListener(_model.SetNextInputTrue);
        }

        private void InternalCloseUIListener()
        {
            _input.SetInteractState(InteractState.none, 0.5f).Forget();
            _view.CloseUI();
        }

        public void Execute(DialoguerData _dialoguerData)
        {
            _input.SetInteractState(InteractState.openUI).Forget();
            _model.Execute(_dialoguerData);
        }

        public void CloseUI() => _model.CloseUI();

        public void AddSelection1Condition(Condition _condition) => _model.selection1ConditionHashSet.Add(_condition);

        public void RemoveSelection1Condition(Condition _condition) => _model.selection1ConditionHashSet.Remove(_condition);

        public void AddSelection1Listener(UnityAction _listener) => _model.selection1Listener += _listener;

        public void RemoveSelection1Listener(UnityAction _listener) => _model.selection1Listener -= _listener;

        public void AddSelection2Condition(Condition _condition) => _model.selection2ConditionHashSet.Add(_condition);

        public void RemoveSelection2Condition(Condition _condition) => _model.selection2ConditionHashSet.Remove(_condition);

        public void AddSelection2Listener(UnityAction _listener) => _model.selection2Listener += _listener;

        public void RemoveSelection2Listener(UnityAction _listener) => _model.selection2Listener -= _listener;

        public Dictionary<string, UnityAction> GetGlobalMethodDictionary() => _model.globalMethodDictionary;

        public void AddCloseUIListener(UnityAction _listener) => _model.externalCloseUIEvent += _listener;

        public void RemoveCloseUIListener(UnityAction _listener) => _model.externalCloseUIEvent -= _listener;
    }
}