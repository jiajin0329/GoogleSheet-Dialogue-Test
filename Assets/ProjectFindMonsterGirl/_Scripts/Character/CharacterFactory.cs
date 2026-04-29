using System;
using UnityEngine;

namespace ProjectFindMonsterGirl
{
    [Serializable]
    public class CharacterFactory
    {
        [NonSerialized]
        private Features _features;

        [field: SerializeField]
        public CharacterSetting[] normalCharacterSettings { get; private set; }
        [field: SerializeField]
        public CharacterSetting[] monsterGirlCharacterSettings { get; private set; }

        [SerializeField]
        private Vector2[] _moveZone = new Vector2[2]
        {
            new Vector2(-3.5f, -1.9f),
            new Vector2(3.5f, -1.15f)
        };

        public CharacterFactory(Features _features)
        {
            this._features = _features;

            _moveZone = new Vector2[2]
            {
                new Vector2(-3.5f, -1.9f),
                new Vector2(3.5f, -1.15f)
            };
        }

        public CharacterModel NewCharacterModel(CharacterSetting _setting, Vector3 _generatePosition)
        {
            return new
            (
                _setting,
                _generatePosition,
                _moveZone
            );
        }

        public CharacterModel NewRandomNormalCharacterModel()
        {
            var _setting = RandomSelectCharacterSetting(normalCharacterSettings);
            return NewCharacterModel(_setting, GenerateInMoveZone());
        }
        
        public Vector3 GenerateInMoveZone()
        {
            return new
            (
                UnityEngine.Random.Range(_moveZone[0].x, _moveZone[1].x),
                UnityEngine.Random.Range(_moveZone[0].y, _moveZone[0].y),
                0f
            );
        }

        private CharacterSetting RandomSelectCharacterSetting(CharacterSetting[] _settings)
            => _settings[UnityEngine.Random.Range(0, _settings.Length)];

        public CharacterModel NewRandomMonsterGirlCharacterModel()
        {
            var _setting = RandomSelectCharacterSetting(monsterGirlCharacterSettings);
            return NewCharacterModel(_setting, GenerateInMoveZone());
        }

        public Character GenerateCharacter(CharacterModel _characterModel)
        {
            GameObject _characterObject = UnityEngine.Object.Instantiate(_characterModel.setting.prefab, _characterModel.position, Quaternion.identity);
            CharacterView _characterView = new(_characterObject, _characterModel.setting);
            
            return new Character(_characterModel, _characterView, _features);
        }

        public void DrawGizmos()
        {
            Gizmos.color = Color.green;
            Vector3 bottomLeft = new Vector3(_moveZone[0].x, _moveZone[0].y, 0f);
            Vector3 topRight = new Vector3(_moveZone[1].x, _moveZone[1].y, 0f);
            Vector3 topLeft = new Vector3(_moveZone[0].x, _moveZone[1].y, 0f);
            Vector3 bottomRight = new Vector3(_moveZone[1].x, _moveZone[0].y, 0f);

            Gizmos.DrawLine(bottomLeft, topLeft);
            Gizmos.DrawLine(topLeft, topRight);
            Gizmos.DrawLine(topRight, bottomRight);
            Gizmos.DrawLine(bottomRight, bottomLeft);
        }
    }
}