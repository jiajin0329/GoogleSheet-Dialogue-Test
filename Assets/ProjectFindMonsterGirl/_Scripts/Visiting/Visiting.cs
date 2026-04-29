using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;

namespace ProjectFindMonsterGirl
{
    public class Visiting
    {
        private VisitingModel _model;
        [NonSerialized]
        private VisitingView _view;
        private List<CharacterModel> _visitorList;
        private CharacterModel _arrivedVisitor;
        [NonSerialized]
        private Features _features;

        public Visiting(VisitingModel _model, VisitingView _view, Features _features)
        {
            this._model = _model;
            this._view = _view;
            _visitorList = new();
            this._features = _features;
        }

        public void Initialize()
        {
            _view.Initialize();
            _model.generateVisitorEvent += GenerateVisitorListener;
            _model.visitorArrivedEvent += VisitorArrivedListener;
            _model.knockDoorEvent += _view.KnockDoor;
            _model.cantAnswerDoorCondition += CantAnswerDoorCondition;
            _model.answerDoorEvent += AnswerDoorListener;

            _features.dialogueSystem.GetGlobalMethodDictionary().Add(nameof(TakeInVisitor), TakeInVisitor);
            _features.dialogueSystem.GetGlobalMethodDictionary().Add(nameof(RejectVisitor), RejectVisitor);
        }

        private int GenerateVisitorListener()
        {
            var _characterFactory = _features.characterFactory;

            _visitorList.Add(_characterFactory.NewCharacterModel(_characterFactory.normalCharacterSettings[0], _characterFactory.GenerateInMoveZone()));
            _visitorList.Add(_characterFactory.NewCharacterModel(_characterFactory.normalCharacterSettings[1], _characterFactory.GenerateInMoveZone()));
            _visitorList.Add(_characterFactory.NewCharacterModel(_characterFactory.monsterGirlCharacterSettings[0], _characterFactory.GenerateInMoveZone()));

            // int i;
            // for (i = 0; i < _model.setting.generateAmounts[0].normal; i++)
            // {
            //     _visitorList.Add(_characterFactory.NewRandomNormalCharacterModel());
            // }
            // for (i = 0; i < _model.setting.generateAmounts[0].monsterGirl; i++)
            // {
            //     _visitorList.Add(_characterFactory.NewRandomMonsterGirlCharacterModel());
            // }

            return _visitorList.Count;
        }

        private int VisitorArrivedListener()
        {
            int _randomIndex = UnityEngine.Random.Range(0, _visitorList.Count);
            _arrivedVisitor = _visitorList[_randomIndex];
            _visitorList.RemoveAt(_randomIndex);

            return _visitorList.Count;
        }

        private bool CantAnswerDoorCondition()
        {
            if (_features.input.GetInteractState() is InputModel.InteractState.hDeco)
                return true;
            return false;
        }

        public void AnswerDoor() => _model.AnswerDoor();

        private void AnswerDoorListener()
        {
            ExecuteDialogue();
            _view.HideKnockDoorSprite();
            _view.AnswerDoor();
        }

        private void ExecuteDialogue()
        {
            var _dialogue = _features.dialogueSystem;
            _dialogue.Execute(_arrivedVisitor.dialoguerData);
        }

        private void TakeInVisitor()
        {
            _features.room.TakeInCharacter(_arrivedVisitor);
            _model.TakeInVisitor();
            _view.CloseDoor();
        }

        private void RejectVisitor()
        {
            _model.RejectVisitor();
            _view.CloseDoor();
        }
        
        public async UniTask Start() => await _model.Start();
    }
}