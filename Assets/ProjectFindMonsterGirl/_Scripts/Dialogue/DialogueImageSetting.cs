using UnityEngine;

namespace ProjectFindMonsterGirl
{
    public struct DialogueImageSetting
    {
        public Vector2 localPosition { get; private set; }
        public Vector2 size { get; private set; }
        public Sprite sprite { get; private set; }

        public DialogueImageSetting(Vector2 _localPosition, Vector2 _size, Sprite _sprite)
        {
            localPosition = _localPosition;
            size = _size;
            sprite = _sprite;
        }
    }
}