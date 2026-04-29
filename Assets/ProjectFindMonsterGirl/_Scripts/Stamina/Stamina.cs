using System;

namespace ProjectFindMonsterGirl
{
    public class Stamina
    {
        [NonSerialized]
        private StaminaModel _model;
        [NonSerialized]
        private StaminaView _view;

        public Stamina(StaminaModel _model, StaminaView _view)
        {
            this._model = _model;
            this._view = _view;
        }

        public void Initialize()
        {
            _model.Initialize();
            _view.Initialize(_model.GetStartStamina());
            _view.HideNoStaminaNotification();
            _view.ShowStaminaPoints(_model.GetStamina());
        }

        public int GetStamina() => _model.GetStamina();

        public void AdjustStamina(int _adjust)
        {
            _model.AdjustStamina(_adjust);
            _view.ShowStaminaPoints(_model.GetStamina());
        }

        public void ShowNoStaminaNotification() => _view.ShowNoStaminaNotification();
    }
}