using System;
using Cysharp.Threading.Tasks;
using UnityEngine.Events;
using UnityEngine;

namespace ProjectFindMonsterGirl
{
    [Serializable]
    public class VisitingModel
    {
        [field: SerializeField]
        public VisitingSetting setting { get; private set; }
        private int _visitorCount;
        private bool _isKnockDoor;

        public Func<int> generateVisitorEvent;
        public Func<int> visitorArrivedEvent;
        public Func<bool> cantAnswerDoorCondition;
        public UnityAction knockDoorEvent;
        public UnityAction answerDoorEvent;
        public UnityAction takeInGuestEvent;
        public UnityAction rejectGuestEvent;

        public async UniTask Start()
        {
            _visitorCount = generateVisitorEvent?.Invoke() ?? 0;
            await WaitRandomTimeVisitorArrived(setting.waitTimeRange.x, setting.waitTimeRange.x);
        }

        public async UniTask WaitRandomTimeVisitorArrived(float _min, float _max)
        {
            if (_visitorCount == 0)
                return;

            // Wait for a random time before knocking the door
            int _waitTime = (int)(UnityEngine.Random.Range(_min, _max) * 1000f);
            if (_waitTime > 0)
                await UniTask.Delay(_waitTime);

            VisitorArrived();
        }

        public void VisitorArrived()
        {
            _visitorCount = visitorArrivedEvent?.Invoke() ?? 0;
            KnockDoor();
        }

        public void KnockDoor()
        {
            _isKnockDoor = true;
            knockDoorEvent?.Invoke();
        }

        public void AnswerDoor()
        {
            if (!_isKnockDoor)
                return;
            if (cantAnswerDoorCondition?.Invoke() ?? false)
                return;

            _isKnockDoor = false;
            answerDoorEvent?.Invoke();
        }

        public void TakeInVisitor()
        {
            takeInGuestEvent?.Invoke();
            WaitRandomTimeVisitorArrived(setting.waitTimeRange.x, setting.waitTimeRange.y).Forget();
        }

        public void RejectVisitor()
        {
            rejectGuestEvent?.Invoke();
            WaitRandomTimeVisitorArrived(setting.waitTimeRange.x, setting.waitTimeRange.y).Forget();
        }
    }
}