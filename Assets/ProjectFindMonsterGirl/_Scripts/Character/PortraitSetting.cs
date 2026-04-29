using System;
using UnityEngine;

namespace ProjectFindMonsterGirl
{
    [CreateAssetMenu(fileName = nameof(PortraitSetting), menuName = "ScriptableObject/" + nameof(PortraitSetting))]
    public class PortraitSetting : ScriptableObject
    {
        [field: SerializeField]
        public Vector2 localPosition { get; private set; }
        [field: SerializeField]
        public Vector2 size { get; private set; }
        [field: SerializeField]
        public SpriteSetting[] spriteSettings { get; private set; }

        [Serializable]
        public struct SpriteSetting
        {
            [field: SerializeField]
            public string uuid { get; private set; }
            [field: SerializeField]
            public Sprite sprite { get; private set; }
        }
    }
}