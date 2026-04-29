using System;
using UnityEngine;

namespace ProjectFindMonsterGirl
{
    [CreateAssetMenu(fileName = nameof(VisitingSetting), menuName = "ScriptableObject/" + nameof(VisitingSetting))]
    public class VisitingSetting : ScriptableObject
    {
        [field: SerializeField]
        public GenerateAmount[] generateAmounts { get; private set; }
        [field: SerializeField]
        public Vector2 waitTimeRange { get; private set; } = new(3f, 6f);

        [Serializable]
        public struct GenerateAmount
        {
            [field: SerializeField]
            public int normal { get; private set; }
            [field: SerializeField]
            public int monsterGirl { get; private set; }
        }
    }
}