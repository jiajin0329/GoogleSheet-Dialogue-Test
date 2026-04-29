using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectFindMonsterGirl
{
    [Serializable]
    public class DialogueSystemView
    {
        [SerializeField]
        private GameObject _ui;

        [SerializeField]
        private TextMeshProUGUI _contentText;

        [SerializeField]
        private Image _dialogueImage;
        private RectTransform _dialogueImageRectTransform;

        [field: SerializeField]
        public Button button1 { get; private set; }
        private GameObject _button1GameObject;
        private TextMeshProUGUI _button1Text;

        [field: SerializeField]
        public Button button2 { get; private set; }
        private GameObject _button2GameObject;
        private TextMeshProUGUI _button2Text;

        [field: SerializeField]
        public Button button3 { get; private set; }
        private GameObject _button3GameObject;
        private TextMeshProUGUI _button3Text;

        public void Initialize()
        {
            _dialogueImageRectTransform = _dialogueImage.GetComponent<RectTransform>();

            _button1GameObject = button1.gameObject;
            _button1Text = _button1GameObject.transform.GetChild(0).GetComponent<TextMeshProUGUI>();

            _button2GameObject = button2.gameObject;
            _button2Text = _button2GameObject.transform.GetChild(0).GetComponent<TextMeshProUGUI>();

            _button3GameObject = button3.gameObject;
            _button3Text = _button3GameObject.transform.GetChild(0).GetComponent<TextMeshProUGUI>();

            CloseUI();
        }

        public void CloseUI()
        {
            HideAllButtons();
            _ui.SetActive(false);
        }

        private void HideAllButtons()
        {
            button1.gameObject.SetActive(false);
            button2.gameObject.SetActive(false);
            button3.gameObject.SetActive(false);
        }

        public void Execute()
        {
            HideAllButtons();
        }

        public void OpenUI()
        {
            _ui.SetActive(true);
        }

        public void SetContentText(string _content) => _contentText.text = _content;

        public void SetDialogueImage(DialogueImageSetting _dialogueImageData)
        {
            _dialogueImageRectTransform.sizeDelta = _dialogueImageData.size;
            _dialogueImageRectTransform.localPosition = _dialogueImageData.localPosition;
            _dialogueImage.sprite = _dialogueImageData.sprite;
        }

        public void SetButton1Name(string _set)
        {
            _button1GameObject.SetActive(true);
            _button1Text.text = _set;
        }

        public void SetButton2Name(string _set)
        {
            _button2GameObject.SetActive(true);
            _button2Text.text = _set;
        }

        public void SetButton3Name(string _set)
        {
            _button3GameObject.SetActive(true);
            _button3Text.text = _set;
        }
    }
}