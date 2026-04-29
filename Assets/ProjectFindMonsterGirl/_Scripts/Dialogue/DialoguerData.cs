using System.Collections.Generic;
using System.Text;
using Logy.UnityCommonV01;
using UnityEngine.Events;

namespace ProjectFindMonsterGirl
{
    public class DialoguerData
    {
        private StringBuilder _uuid;
        public HashSet<string> tagHashSet { get; private set; }
        public Dictionary<string, UnityAction> methodDictionary { get; private set; }
        public Dictionary<string, Condition> conditionDictionary { get; private set; }

        public DialoguerData(string _uuid, HashSet<string> _tagHashSet)
        {
            this._uuid = new(_uuid);
            tagHashSet = _tagHashSet;
            methodDictionary = new();
            conditionDictionary = new();
        }

        public string GetUuid() => _uuid.ToString();

        public void SetUuid(string _set)
        {
            _uuid.Clear();
            _uuid.Append(_set);
        }
    }
}