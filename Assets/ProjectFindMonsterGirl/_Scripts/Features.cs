using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace ProjectFindMonsterGirl
{
    [Serializable]
    public class Features
    {

        [field: SerializeField]
        public CharacterFactory characterFactory { get; private set; }

        [SerializeField]
        private VisitingModel _visitingModel;
        [SerializeField]
        private VisitingView _visitingView;
        public Visiting visiting { get; private set; }

        public Room room { get; private set; }

        [SerializeField]
        private InputModel _inputModel;
        public Input input { get; private set; }

        [SerializeField]
        private InteractableObjectSelector _selector;

        [SerializeField]
        private DialogueSystemModel _dialogueSystemModel;
        [SerializeField]
        private DialogueSystemView _dialogueSystemView;
        public DialogueSystem dialogueSystem { get; private set; }

        [field: SerializeField]
        public CinemachineCameraHelper cinemachineCameraHelper { get; private set; }

        [SerializeField]
        private StaminaModel _staminaModel;
        [SerializeField]
        private StaminaView _staminaView;
        public Stamina stamina { get; private set; }

        public Features(CancellationToken _gameCancellationToken)
        {
            characterFactory = new(this);

            _visitingModel = new();
            _visitingView = new();
            visiting = new(_visitingModel, _visitingView, this);

            room = new(characterFactory);

            _inputModel = new();
            input = new(_inputModel);

            _selector = new(this);

            _dialogueSystemModel = new(_gameCancellationToken);
            _dialogueSystemView = new();
            dialogueSystem = new(_dialogueSystemModel, _dialogueSystemView, input);

            cinemachineCameraHelper = new();

            _staminaModel = new();
            _staminaView = new();
            stamina = new(_staminaModel, _staminaView);
        }

        public async UniTask Initialize()
        {
            visiting.Initialize();
            input.Initialize();
            _selector.Initialize();
            await dialogueSystem.Initialize();
            cinemachineCameraHelper.Initialize();
            stamina.Initialize();
        }

        public void Start()
        {
            visiting.Start().Forget();
        }

        public void Tick()
        {
            room.Tick();
        }

        public void Destroy()
        {
            input.Destroy();
        }

        public void DrawGizmos()
        {
            characterFactory.DrawGizmos();
        }
    }
}