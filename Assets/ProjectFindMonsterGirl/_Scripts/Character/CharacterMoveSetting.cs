using UnityEngine;

namespace ProjectFindMonsterGirl
{
    [CreateAssetMenu(fileName = nameof(CharacterMoveSetting), menuName = "ScriptableObject/" + nameof(CharacterMoveSetting))]
    public class CharacterMoveSetting : ScriptableObject
    {
        [field: SerializeField]
        public Vector2 idleTimeRange { get; private set; } = new Vector2(1f, 3f);
        [field: SerializeField]
        public float speed { get; private set; } = 0.75f;
        [field: SerializeField]
        public Vector2 moveDistanceRange { get; private set; } = new Vector2(1f, 2f);
        [field: SerializeField]
        public float runAwaySpeed { get; private set; } = 1.5f;
        [field: SerializeField]
        public Vector2 runAwayDistanceRange { get; private set; } = new Vector2(2f, 3f);
    }
}