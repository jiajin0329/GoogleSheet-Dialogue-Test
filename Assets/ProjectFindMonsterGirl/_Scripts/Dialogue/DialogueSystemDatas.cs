using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;


namespace ProjectFindMonsterGirl
{
    [CreateAssetMenu(fileName = nameof(DialogueSystemDatas), menuName = "ScriptableObject/" + nameof(DialogueSystemDatas))]
    public class DialogueSystemDatas : ScriptableObject
    {
        [SerializeField]
        private PortraitSetting[] _portraitSettings;
        public Dictionary<string, DialogueImageSetting> portraitDictionary { get; private set; }

        [SerializeField]
        private bool _loadGoogleSheetDatasOnGameStart;
        [SerializeField]
        private string _url;

        [SerializeField]
        private GoogleSheetData[] _googleSheetDatas;
        public Dictionary<string, List<Action>> actionListDictionary { get; private set; }

        [Serializable]
        private struct GoogleSheetData
        {
            [SerializeField]
            internal string _uuid;
            [SerializeField]
            internal string _type;
            [SerializeField]
            internal string _arg1;
            [SerializeField]
            internal string _arg2;
            [SerializeField]
            internal string _arg3;
        }

        public struct Action
        {
            public string type { get; internal set; }
            public string arg1 { get; internal set; }
            public string arg2 { get; internal set; }
            public string arg3 { get; internal set; }

            public static class Type
            {
                public const string Say = "Say";
                public const string ShowBackGround = "ShowBackGround";
                public const string HideBackGround = "HideBackGround";
                public const string SetDialogueImage = "SetDialogueImage";
                public const string SetUuid = "SetUuid";
                public const string ExecuteDialogue = "ExecuteDialogue";
                public const string ShowSelection1 = "ShowSelection1";
                public const string ShowSelection2 = "ShowSelection2";
                public const string ShowSelection3 = "ShowSelection3";
                public const string AddTag = "AddTag";
                public const string RemoveTag = "RemoveTag";
                public const string IfHasTag = "IfHasTag";
                public const string ElseIfHasTag = "ElseIfHasTag";
                public const string Else = "Else";
                public const string EndIf = "EndIf";
                public const string CallCharacterMethod = "CallCharacterMethod";
                public const string CallGameMethod = "CallGameMethod";
                public const string CloseUI = "CloseUI";
            }
        }

        public DialogueSystemDatas()
        {
            portraitDictionary = new();
            actionListDictionary = new();
        }

        public async UniTask Initialize(CancellationToken _cancellationToken)
        {
            BuildPortraitDictionary();

            if (_loadGoogleSheetDatasOnGameStart)
            {
                await LoadGoogleSheetDatasAsync(_cancellationToken);
            }

            BuildActionListDictionary();
        }

        private void BuildActionListDictionary()
        {
            actionListDictionary.Clear();
            int i;
            GoogleSheetData _googleSheetData;
            StringBuilder _uuid = new(); ;
            for (i = 0; i < _googleSheetDatas.Length; i++)
            {
                _googleSheetData = _googleSheetDatas[i];

                if (_googleSheetData._type == null)
                    continue;

                if (_googleSheetData._uuid.Length > 0)
                {
                    _uuid.Clear();
                    _uuid.Append(_googleSheetData._uuid);
                }

                if (actionListDictionary.ContainsKey(_uuid.ToString()))
                    actionListDictionary[_uuid.ToString()].Add(BuildAction(_googleSheetData));
                else
                {
                    List<Action> _actionList = new();
                    _actionList.Add(BuildAction(_googleSheetData));
                    actionListDictionary.Add(_uuid.ToString(), _actionList);
                }
            }
        }

        private void BuildPortraitDictionary()
        {
            if (_portraitSettings.Length < 1)
                Logy.UnityCommonV01.Debug.LogError($"{nameof(_portraitSettings)} is null");

            portraitDictionary.Clear();

            PortraitSetting _portraitSetting;
            PortraitSetting.SpriteSetting[] _spriteSettings;
            PortraitSetting.SpriteSetting _spriteSetting;
            for (int i = 0; i < _portraitSettings.Length; i++)
            {
                _portraitSetting = _portraitSettings[i];
                _spriteSettings = _portraitSetting.spriteSettings;
                for (int j = 0; j < _spriteSettings.Length; j++)
                {
                    _spriteSetting = _spriteSettings[j];
                    DialogueImageSetting _dialogueImageData = new
                    (
                        _portraitSetting.localPosition,
                        _portraitSetting.size,
                        _spriteSetting.sprite
                    );
                    portraitDictionary.Add(_spriteSetting.uuid, _dialogueImageData);
                }
            }
        }

        [ContextMenu(nameof(LoadGoogleSheetDatas))]
        private void LoadGoogleSheetDatas()
        {
            LoadGoogleSheetDatasAsync(CancellationToken.None).Forget();
        }

        private async UniTask LoadGoogleSheetDatasAsync(CancellationToken _cancellationToken)
        {
            using var _request = UnityWebRequest.Get(_url);
            await _request.SendWebRequest().ToUniTask(cancellationToken: _cancellationToken);

            if (_request.result != UnityWebRequest.Result.Success)
            {
                UnityEngine.Debug.LogError($"Failed to load Google Sheet: {_request.error}");
                return;
            }

            var _jsonText = _request.downloadHandler.text;
            var _json = "{\"Items\":" + _jsonText + "}";
            _googleSheetDatas = JsonUtility.FromJson<Wrapper<GoogleSheetData>>(_json).Items;
        }

        [Serializable]
        private class Wrapper<T> { public T[] Items; }

        private Action BuildAction(GoogleSheetData _googleSheetData)
        {
            return new()
            {
                type = _googleSheetData._type,
                arg1 = _googleSheetData._arg1,
                arg2 = _googleSheetData._arg2,
                arg3 = _googleSheetData._arg3,
            };
        }
    }
}