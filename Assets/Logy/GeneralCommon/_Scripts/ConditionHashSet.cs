using System.Collections.Generic;

namespace Logy.UnityCommonV01
{
    public class ConditionHashSet
    {
        private HashSet<Condition> _hashSet = new();

        public void Add(Condition _condition) => _hashSet.Add(_condition);

        public void Remove(Condition _condition)  => _hashSet.Add(_condition);

        public bool IsAllTrue()
        {
            foreach (var _condition in _hashSet)
            {
                if (!_condition.IsTrue())
                    return false;
            }

            return true;
        }

        public bool IsAllFalse()
        {
            foreach (var _condition in _hashSet)
            {
                if (_condition.IsTrue())
                    return false;
            }

            return true;
        }

        public void Clear() => _hashSet.Clear();
    }

    public interface Condition
    {
        public bool IsTrue() { return false; }
    }
}