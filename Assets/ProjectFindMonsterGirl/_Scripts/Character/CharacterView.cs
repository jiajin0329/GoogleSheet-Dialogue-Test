using Cysharp.Threading.Tasks;
using UnityEngine;
using Logy.UnityCommonV01;
using System.Threading;
using System;

namespace ProjectFindMonsterGirl
{
    public class CharacterView
    {
        [NonSerialized]
        private CharacterSetting _setting;
        private GameObject _gameObject;
        public Transform transform { get; private set; }
        public SpriteRenderer spriteRenderer { get; private set; }
        private Vector3 _previousPosition;
        private Animator _animator;
        public Collider2D collider2D;
        private const string idle = "idle";
        private const string afterHDecoIdle = "afterHDecoIdle";
        private const string moving = "moving";
        private const string hDeco = "hDeco";
        private const string hDecoEnd = "hDecoEnd";
        private const string imprison = "imprison";

        public CharacterView(GameObject _gameObject, CharacterSetting _setting)
        {
            this._setting = _setting;
            this._gameObject = _gameObject;
            transform = _gameObject.transform;
            spriteRenderer = _gameObject.GetComponent<SpriteRenderer>();
            _animator = _gameObject.GetComponent<Animator>();
            collider2D = _gameObject.GetComponent<Collider2D>();
        }

        public void SetPosition(Vector3 _position)
        {
            if (_previousPosition == _position)
                return;

            transform.position = _position;
            _previousPosition = _position;
        }

        public void Idle() => _animator.Play(idle);

        public void AfterHDecoIdle() => _animator.Play(afterHDecoIdle);

        public void Move() => _animator.Play(moving);

        public void SetAnimatorSpeed(float _set) => _animator.speed = _set;

        public void SetFlipX(float _positionX) => spriteRenderer.flipX = _positionX < 0;

        private async UniTask WaitHDecoEndAnimationEnd(CancellationToken _cancellationToken)
        {
            await UniTask.Delay(500, cancellationToken: _cancellationToken);
            await UniTaskEX.WaitUntil(() => _animator.GetCurrentAnimatorStateInfo(0).IsName(hDecoEnd), _cancellationToken);
            await UniTaskEX.WaitUntil(() => _animator.GetCurrentAnimatorStateInfo(0).normalizedTime > 0.99f, _cancellationToken, 50);
        }

        public void Reveal()
        {
            if (_setting.type != CharacterModel.Type.monsterGirl)
                return;
            _animator.runtimeAnimatorController = _setting.monsterGirlRuntimeAnimatorController;
        }

        public void Imprison() => _animator.Play(imprison);

        public void EnableCollider2D() => collider2D.enabled = true;

        public void DisableCollider2D() => collider2D.enabled = false;
    }
}