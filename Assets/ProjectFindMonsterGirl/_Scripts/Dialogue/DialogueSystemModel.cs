using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using Logy.UnityCommonV01;
using UnityEngine;
using UnityEngine.Events;

namespace ProjectFindMonsterGirl
{
    [Serializable]
    public class DialogueSystemModel
    {
        private CancellationToken _gameCancellationToken;
        [SerializeField]
        private DialogueSystemDatas _datas;
        [SerializeField]
        private BackGroundSetter _backGroundSetter;
        private bool _isOpenUI;
        private bool _isNextInput;
        private int _index;
        private int _skipWhenThisIndex;
        private int _skipToIndex;
        private int _endCount;
        public Dictionary<string, UnityAction> globalMethodDictionary;

        public UnityAction executeEvent;
        public UnityAction openUIEvent;
        public UnityAction<string> sayEvent;
        public UnityAction<DialogueImageSetting> setDialogueImageEvent;
        public UnityAction<string> showSelection1Event;
        public ConditionHashSet selection1ConditionHashSet;
        public UnityAction selection1Listener;
        public UnityAction<string> showSelection2Event;
        public ConditionHashSet selection2ConditionHashSet;
        public UnityAction selection2Listener;
        public UnityAction<string> showSelection3Event;
        public ConditionHashSet selection3ConditionHashSet;
        public UnityAction selection3Listener;
        public UnityAction internalCloseUIEvent;
        public UnityAction externalCloseUIEvent;

        public DialogueSystemModel(CancellationToken _gameCancellationToken)
        {
            this._gameCancellationToken = _gameCancellationToken;
            globalMethodDictionary = new();
            selection1ConditionHashSet = new();
            selection2ConditionHashSet = new();
            selection3ConditionHashSet = new();
        }

        public async UniTask Initialize()
        {
            await _datas.Initialize(_gameCancellationToken);
        }

        public void Execute(DialoguerData _dialoguerData)
        {
            if (!_isOpenUI)
                OpenUI();

            selection1Listener = null;
            selection2Listener = null;
            selection3Listener = null;
            selection1ConditionHashSet.Clear();
            selection2ConditionHashSet.Clear();
            selection3ConditionHashSet.Clear();
            executeEvent?.Invoke();
            FindAndExecuteActionList(_dialoguerData).Forget();
        }

        public void OpenUI()
        {
            _isOpenUI = true;
            externalCloseUIEvent = null;
            openUIEvent?.Invoke();
        }

        private async UniTaskVoid FindAndExecuteActionList(DialoguerData _dialoguerData)
        {
            var _actionList = _datas.actionListDictionary[_dialoguerData.GetUuid()];
            _endCount = _actionList.Count;
            _skipWhenThisIndex = -1;

            _index = 0;
            DialogueSystemDatas.Action _currentAction;
            while (_index < _endCount)
            {
                if (_index == _skipWhenThisIndex)
                {
                    _index = _skipToIndex;
                    if (_index >= _endCount)
                        break;
                }

                _currentAction = _actionList[_index];

                switch (_currentAction.type)
                {
                    case DialogueSystemDatas.Action.Type.Say:
                        await Say(_currentAction.arg1);
                        break;
                    case DialogueSystemDatas.Action.Type.ShowBackGround:
                        ShowBackGround(_currentAction.arg1);
                        break;
                    case DialogueSystemDatas.Action.Type.HideBackGround:
                        HideBackGround();
                        break;
                    case DialogueSystemDatas.Action.Type.SetDialogueImage:
                        SetDialogueImage(_currentAction.arg1);
                        break;
                    case DialogueSystemDatas.Action.Type.SetUuid:
                        _dialoguerData.SetUuid(_currentAction.arg1);
                        break;
                    case DialogueSystemDatas.Action.Type.ExecuteDialogue:
                        ExecuteDialogue(_currentAction.arg1, _dialoguerData);
                        return;
                    case DialogueSystemDatas.Action.Type.ShowSelection1:
                        ShowSelection1(_currentAction.arg1, _currentAction.arg2, _currentAction.arg3, _dialoguerData);
                        break;
                    case DialogueSystemDatas.Action.Type.ShowSelection2:
                        ShowSelection2(_currentAction.arg1, _currentAction.arg2, _currentAction.arg3, _dialoguerData);
                        break;
                    case DialogueSystemDatas.Action.Type.ShowSelection3:
                        ShowSelection3(_currentAction.arg1, _currentAction.arg2, _currentAction.arg3, _dialoguerData);
                        break;
                    case DialogueSystemDatas.Action.Type.AddTag:
                        AddTag(_currentAction.arg1, _dialoguerData);
                        break;
                    case DialogueSystemDatas.Action.Type.RemoveTag:
                        RemoveTag(_currentAction.arg1, _dialoguerData);
                        break;
                    case DialogueSystemDatas.Action.Type.IfHasTag:
                        HasTag(_currentAction.arg1, _dialoguerData, _actionList);
                        continue;
                    case DialogueSystemDatas.Action.Type.ElseIfHasTag:
                        HasTag(_currentAction.arg1, _dialoguerData, _actionList);
                        continue;
                    case DialogueSystemDatas.Action.Type.CallCharacterMethod:
                        CallCharacterMethod(_currentAction.arg1, _dialoguerData);
                        break;
                    case DialogueSystemDatas.Action.Type.CallGameMethod:
                        CallGameMethod(_currentAction.arg1);
                        break;
                    case DialogueSystemDatas.Action.Type.CloseUI:
                        CloseUI();
                        return;
                }

                _index++;
            }
        }

        private async UniTask Say(string _content)
        {
            _isNextInput = false;
            sayEvent?.Invoke(_content);

            await UniTaskEX.WaitUntil(() => _isNextInput, _gameCancellationToken, 100);
        }

        public void SetNextInputTrue() => _isNextInput = true;

        private void ShowBackGround(string _artUuid)
        {
            BackGroundSettingOnInspector _setting;
            for (int i = 0; i < _backGroundSetter.settings.Length; i++)
            {
                _setting = _backGroundSetter.settings[i];

                if (_artUuid != _setting.artUuid)
                    _backGroundSetter.settings[i].gameObject.SetActive(false);
                else
                    _backGroundSetter.settings[i].gameObject.SetActive(true);
            }
        }

        private void HideBackGround()
        {
            for (int i = 0; i < _backGroundSetter.settings.Length; i++)
            {
                _backGroundSetter.settings[i].gameObject.SetActive(false);
            }
        }

        private void SetDialogueImage(string _artUuid)
        {
            var _dialogueImage = _datas.portraitDictionary[_artUuid];
            setDialogueImageEvent?.Invoke(_dialogueImage);
        }

        private void ExecuteDialogue(string _uuid, DialoguerData _dialoguerData)
        {
            _dialoguerData.SetUuid(_uuid);
            Execute(_dialoguerData);
        }

        private void ShowSelection1(string _buttonName, string _arg2, string _arg3, DialoguerData _dialoguerData)
        {
            showSelection1Event?.Invoke(_buttonName);

            if (_arg2 == DialogueSystemDatas.Action.Type.CloseUI)
            {
                selection1Listener += CloseUI;
                return;
            }

            if (_arg3 != null && _dialoguerData.conditionDictionary.ContainsKey(_arg3))
                selection1ConditionHashSet.Add(_dialoguerData.conditionDictionary[_arg3]);

            void _ExecuteDialogue() => ExecuteDialogue(_arg2, _dialoguerData);
            selection1Listener += _ExecuteDialogue;
        }

        public void CallSelection1Listener()
        {
            if (selection1ConditionHashSet.IsAllTrue())
                selection1Listener?.Invoke();
        }

        private void ShowSelection2(string _buttonName, string _arg2, string _arg3, DialoguerData _dialoguerData)
        {
            showSelection2Event?.Invoke(_buttonName);

            if (_arg2 == DialogueSystemDatas.Action.Type.CloseUI)
            {
                selection2Listener += CloseUI;
                return;
            }

            if (_arg3 != null && _dialoguerData.conditionDictionary.ContainsKey(_arg3))
                selection2ConditionHashSet.Add(_dialoguerData.conditionDictionary[_arg3]);

            void _ExecuteDialogue() => ExecuteDialogue(_arg2, _dialoguerData);
            selection2Listener += _ExecuteDialogue;
        }

        public void CallSelection2Listener()
        {
            if (selection2ConditionHashSet.IsAllTrue())
                selection2Listener?.Invoke();
        }

        private void ShowSelection3(string _buttonName, string _arg2, string _arg3, DialoguerData _dialoguerData)
        {
            showSelection3Event?.Invoke(_buttonName);

            if (_arg2 == DialogueSystemDatas.Action.Type.CloseUI)
            {
                selection3Listener += CloseUI;
                return;
            }

            if (_arg3 != null && _dialoguerData.conditionDictionary.ContainsKey(_arg3))
                selection2ConditionHashSet.Add(_dialoguerData.conditionDictionary[_arg3]);

            void _ExecuteDialogue() => ExecuteDialogue(_arg2, _dialoguerData);
            selection3Listener += _ExecuteDialogue;
        }

        public void CallSelection3Listener()
        {
            if (selection3ConditionHashSet.IsAllTrue())
                selection3Listener?.Invoke();
        }

        private void AddTag(string _add, DialoguerData _dialoguerData) => _dialoguerData.tagHashSet.Add(_add);

        private void RemoveTag(string _remove, DialoguerData _dialoguerData) => _dialoguerData.tagHashSet.Remove(_remove);

        private void HasTag(string _tagName, DialoguerData _dialoguerData, List<DialogueSystemDatas.Action> _actionList)
        {
            // 如果有標籤
            if (_dialoguerData.tagHashSet.Contains(_tagName))
            {
                // 尋找HasTag結尾
                SetSkipWhenThisIndexAndSkipToIndex(_actionList);
                _index++;
                return;
            }

            _index = FindIfHasTagFalseNextIndex(_actionList);
        }

        private void SetSkipWhenThisIndexAndSkipToIndex(List<DialogueSystemDatas.Action> _actionList)
        {
            bool _isFindSkipWhenThisIndex = false;
            for (int i = _index + 1; _index < _endCount; i++)
            {
                var _action = _actionList[i];

                if (_action.type is DialogueSystemDatas.Action.Type.ElseIfHasTag or DialogueSystemDatas.Action.Type.Else)
                {
                    if (_isFindSkipWhenThisIndex)
                        continue;

                    _isFindSkipWhenThisIndex = true;
                    _skipWhenThisIndex = i;
                }
                else if (_action.type == DialogueSystemDatas.Action.Type.EndIf)
                {
                    _skipToIndex = i + 1;
                    break;
                }
            }
        }

        /// <summary>
        /// 如果IfHasTag == False尋找下一個ElseIfHasTag、Else、EndIf
        /// </summary>
        private int FindIfHasTagFalseNextIndex(List<DialogueSystemDatas.Action> _actionList)
        {
            for (int i = _index + 1; _index < _endCount; i++)
            {
                var _action = _actionList[i];
                switch (_action.type)
                {
                    case DialogueSystemDatas.Action.Type.ElseIfHasTag:
                        return i;
                    case DialogueSystemDatas.Action.Type.Else:
                        return i + 1;
                    case DialogueSystemDatas.Action.Type.EndIf:
                        return i + 1;
                }
            }

            return _index;
        }

        private void CallCharacterMethod(string _methodName, DialoguerData _dialoguerData) => _dialoguerData.methodDictionary[_methodName]?.Invoke();

        private void CallGameMethod(string _methodName) => globalMethodDictionary[_methodName]?.Invoke();

        public void CloseUI()
        {
            _isOpenUI = false;

            internalCloseUIEvent?.Invoke();
            externalCloseUIEvent?.Invoke();
        }
    }
}