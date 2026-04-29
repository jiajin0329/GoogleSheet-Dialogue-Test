using UnityEngine;

namespace ProjectFindMonsterGirl
{
    [CreateAssetMenu(fileName = nameof(CharacterSetting), menuName = "ScriptableObject/" + nameof(CharacterSetting))]
    public class CharacterSetting : ScriptableObject
    {
        [field: SerializeField]
        public CharacterModel.Type type { get; private set; }
        [field: SerializeField]
        public GameObject prefab { get; private set; }
        [field: SerializeField]
        public string startDialogueUuid { get; private set; }
        [field: SerializeField]
        public CharacterMoveSetting moveSetting { get; private set; }
        [field: SerializeField]
        public RuntimeAnimatorController normalRuntimeAnimatorController { get; private set; }
        [field: SerializeField]
        public RuntimeAnimatorController monsterGirlRuntimeAnimatorController { get; private set; }
    }
}