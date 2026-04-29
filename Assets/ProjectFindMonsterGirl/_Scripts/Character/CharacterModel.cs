using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Events;

namespace ProjectFindMonsterGirl
{
    [Serializable]
    public class CharacterModel
    {
        public CharacterSetting setting { get; private set; }
        public DialoguerData dialoguerData { get; private set; }
        public Vector2 position { get; private set; }
        private Rect _moveZone;
        public State state { get; private set; }
        public HashSet<string> tagHashSet { get; private set; }
        private const float _360Radian = Mathf.PI * 2f;
        private CancellationTokenSource _cancellationTokenSource;
        public bool isActive { get; private set; }

        public UnityAction idleEvent;
        public UnityAction afterHDecoIdleEvent;
        public UnityAction moveEvent;
        public UnityAction<float> setDirectionEvent;
        public UnityAction<float> setSpeedMultiplierEvent;

        public enum Type
        {
            normal,
            monsterGirl
        }

        public enum State
        {
            canInteract,
            canNotInteract
        }

        public CharacterModel(CharacterSetting _setting, Vector3 _position, Vector2[] _moveZone)
        {
            setting = _setting;
            tagHashSet = new();
            dialoguerData = new(_setting.startDialogueUuid, tagHashSet);
            position = _position;
            this._moveZone = new(_moveZone[0].x, _moveZone[0].y, _moveZone[1].x - _moveZone[0].x, _moveZone[1].y - _moveZone[0].y);
        }

        public async UniTaskVoid Start()
        {
            if (tagHashSet.Contains(TagName.imprison))
                return;

            BuildCancellationTokenSource();

            Idle();

            if (tagHashSet.Contains(TagName.afterHDeco))
                return;

            await IdleRandomWaitTime();

            await Move();

            Start().Forget();
        }

        private void BuildCancellationTokenSource()
        {
            if (_cancellationTokenSource != null)
                return;

            isActive = true;
            _cancellationTokenSource = new();
        }

        public void Idle()
        {
            if (tagHashSet.Contains(TagName.imprison))
                return;

            if (tagHashSet.Contains(TagName.afterHDeco))
                afterHDecoIdleEvent?.Invoke();
            else
                idleEvent?.Invoke();

            setSpeedMultiplierEvent?.Invoke(1f);

            Debug.Log($"{nameof(Idle)} Start");
        }

        public async UniTask IdleRandomWaitTime()
        {
            float _idleTime = UnityEngine.Random.Range(setting.moveSetting.idleTimeRange.x, setting.moveSetting.idleTimeRange.y);
            await UniTask.Delay((int)(_idleTime * 1000f), cancellationToken: _cancellationTokenSource.Token);

            Logy.UnityCommonV01.Debug.Log($"{nameof(Idle)} End");
        }

        public async UniTask Move()
        {
            Logy.UnityCommonV01.Debug.Log($"{nameof(Move)} Start");

            moveEvent?.Invoke();
            setSpeedMultiplierEvent?.Invoke(1f);

            await MoveTo
            (
                RandomPositionInMoveZone(setting.moveSetting.moveDistanceRange.x, setting.moveSetting.moveDistanceRange.y),
                setting.moveSetting.speed
            );

            Logy.UnityCommonV01.Debug.Log($"{nameof(Move)} End");
        }

        private Vector3 RandomPositionInMoveZone(float _minDistance, float _maxDistance)
        {
            float _randomDistance = UnityEngine.Random.Range(_minDistance, _maxDistance);

            float _randomRadian;
            Vector2 _offset;
            Vector2 _randomPosition;
            do
            {
                _randomRadian = UnityEngine.Random.Range(0, _360Radian);
                _offset = new(_randomDistance * Mathf.Sin(_randomRadian), _randomDistance * Mathf.Cos(_randomRadian));
                _randomPosition = position + _offset;
            }
            while (!_moveZone.Contains(_randomPosition));

            setDirectionEvent?.Invoke(_offset.x);

            return _randomPosition;
        }

        private async UniTask MoveTo(Vector2 _targetPosition, float _speed)
        {
            BuildCancellationTokenSource();

            Vector2 _difference;
            float _step;
            while (true)
            {
                _difference = _targetPosition - position;
                if (_difference == Vector2.zero)
                    break;

                _step = _speed * Time.deltaTime;
                if (_difference.magnitude < _step)
                {
                    position = _targetPosition;
                    break;
                }

                position += _difference.normalized * _step;

                await UniTask.Yield(_cancellationTokenSource.Token);
            }
        }

        public async UniTaskVoid RunAway()
        {
            Logy.UnityCommonV01.Debug.Log($"{nameof(RunAway)} Start");

            Cancel();
            CanNotInteract();

            moveEvent?.Invoke();
            setSpeedMultiplierEvent?.Invoke(setting.moveSetting.runAwaySpeed / setting.moveSetting.speed);

            await MoveTo
            (
                RandomPositionInMoveZone(setting.moveSetting.runAwayDistanceRange.x, setting.moveSetting.runAwayDistanceRange.y),
                setting.moveSetting.runAwaySpeed
            );

            Idle();

            await ShakeVector2(position, SetPosition, 2f, 0.01f, _cancellationTokenSource.Token);

            CanInteract();

            Logy.UnityCommonV01.Debug.Log($"{nameof(RunAway)} End");

            Start().Forget();
        }

        public async UniTask ShakeVector2
        (
            Vector2 original,
            Action<Vector2> setter,
            float duration,
            float strength,
            CancellationToken token)
        {
            float time = 0f;

            while (time < duration)
            {
                token.ThrowIfCancellationRequested();

                time += Time.deltaTime;

                Vector2 random = UnityEngine.Random.insideUnitCircle.normalized;

                setter(original + random * strength);

                await UniTask.Yield();
            }

            setter(original);
        }

        private void SetPosition(Vector2 _set) => position = _set;

        public void CanNotInteract() => state = State.canNotInteract;

        public void CanInteract() => state = State.canInteract;

        public void Cancel()
        {
            if (_cancellationTokenSource != null)
            {
                _cancellationTokenSource.Cancel();
                _cancellationTokenSource = null;
                isActive = false;
            }
        }

        public void Imprison()
        {
            tagHashSet.Add(TagName.imprison);
            Cancel();
        }
    }
}