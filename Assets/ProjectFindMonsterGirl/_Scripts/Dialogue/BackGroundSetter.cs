using System;
using UnityEngine;

namespace ProjectFindMonsterGirl
{
    public class BackGroundSetter : MonoBehaviour
    {
        [field: SerializeField]
        public BackGroundSettingOnInspector[] settings { get; private set; }
    }

    [Serializable]
    public struct BackGroundSettingOnInspector
    {
        [field: SerializeField]
        public string artUuid { get; private set; }
        
        [field: SerializeField]
        public GameObject gameObject { get; private set; }
    }
}