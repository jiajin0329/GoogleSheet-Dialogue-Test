using TMPro;
using UnityEngine;

namespace ProjectFindMonsterGirl
{
    public class TextMeshProUGUIAnimationEvent : MonoBehaviour
    {
        [SerializeField]
        private TextMeshProUGUI _text1;
        [SerializeField]
        private TextMeshProUGUI _text2;

        private void SetText(string _set) => _text1.text = _set;

        private void SetText2(string _set) => _text2.text = _set;
    }
}