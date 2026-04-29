using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Logy.UnityCommonV01;
using static ProjectFindMonsterGirl.InputModel;

namespace ProjectFindMonsterGirl
{
    [Serializable]
    public class Character : Condition
    {
        private CharacterModel _model;
        [NonSerialized]
        private CharacterView _view;
        [NonSerialized]
        private Features _features;
        private bool _next;
        private CancellationTokenSource _cancellationTokenSource;

        public Character(CharacterModel _model, CharacterView _view, Features _features)
        {
            this._model = _model;
            this._view = _view;
            this._features = _features;

            _model.dialoguerData.methodDictionary.Add(nameof(RunAway), RunAway);
            _model.dialoguerData.methodDictionary.Add(nameof(Imprison), Imprison);
            _model.dialoguerData.methodDictionary.Add(nameof(Stay), Stay);
        }

        public void Initialize()
        {
            _model.idleEvent += _view.Idle;
            _model.afterHDecoIdleEvent += _view.AfterHDecoIdle;
            _model.moveEvent += _view.Move;
            _model.setDirectionEvent += _view.SetFlipX;
            _model.setSpeedMultiplierEvent += _view.SetAnimatorSpeed;
        }

        public int GetCollider2DInstanceID() => _view.collider2D.GetInstanceID();

        public void Start()
        {
            // 如果已經啟動避免重複呼叫
            if (_model.isActive)
                return;
            // 如果已經被囚禁則不啟動
            if (_model.tagHashSet.Contains(TagName.imprison))
                return;

            _model.Start().Forget();
        }

        public void Idle() => _model.Idle();

        public void Tick()
        {
            _view.SetPosition(_model.position);
        }

        public void Interact()
        {
            if (IsInteractConditionNotTrue())
                return;

            var dialogue = _features.dialogueSystem;
            dialogue.Execute(_model.dialoguerData);
        }

        private bool IsInteractConditionNotTrue()
        {
            if (_model.state == CharacterModel.State.canNotInteract)
                return true;
            if (_model.tagHashSet.Contains(TagName.imprison))
                return true;
            if (_features.input.GetInteractState() == InteractState.hDeco)
                return true;

            return false;
        }

        public void RunAway()
        {
            _model.RunAway().Forget();
            OtherCharactersStart();
        }

        private void OtherCharactersStart()
        {
            int i;
            for (i = 0; i < _features.room.characterList.Count; i++)
            {
                if (this != _features.room.characterList[i])
                    _features.room.characterList[i].Start();
            }
        }

        private async UniTask WaitNextInput()
        {
            _next = false;
            _features.input.AddClickDownNoConditionListener(SetNextTrue);
            CancellationTokenSource _cancellationTokenSource = new();
            await UniTaskEX.WaitUntil(() => _next, _cancellationTokenSource.Token, 50);
        }

        private void SetNextTrue()
        {
            _next = true;
            _features.input.RemoveClickDownNoConditionListener(SetNextTrue);
        }

        public void Cancel()
        {
            _model.Cancel();

            if (_cancellationTokenSource == null)
                return;

            _cancellationTokenSource.Cancel();
            _cancellationTokenSource = null;
        }

        private void AllRoomCharactersIdle()
        {
            int i;
            for (i = 0; i < _features.room.characterList.Count; i++)
            {
                _features.room.characterList[i].Idle();
            }
        }

        private void OtherCharactersDisableCollider2D()
        {
            int i;
            for (i = 0; i < _features.room.characterList.Count; i++)
            {
                if (this != _features.room.characterList[i])
                    _features.room.characterList[i].DisableCollider2D();
            }
        }

        public void DisableCollider2D() => _view.DisableCollider2D();

        public void Imprison()
        {
            _model.Imprison();
            _view.Imprison();

            Restart();
        }

        private void Restart()
        {
            _features.input.SetInteractState(InteractState.none).Forget();

            AllRoomCharactersStart();
            AllRoomCharactersEnableCollider2D();
        }

        public void Stay()
        {
            _model.CanInteract();
            Restart();
        }

        private void AllRoomCharactersStart()
        {
            for (int i = 0; i < _features.room.characterList.Count; i++)
            {
                _features.room.characterList[i].Start();
            }
        }

        private void AllRoomCharactersEnableCollider2D()
        {
            for (int i = 0; i < _features.room.characterList.Count; i++)
            {
                _features.room.characterList[i].EnableCollider2D();
            }
        }

        public void EnableCollider2D() => _view.EnableCollider2D();
    }
}