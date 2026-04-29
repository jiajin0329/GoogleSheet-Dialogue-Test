using System;
using UnityEngine;

namespace ProjectFindMonsterGirl
{
    [Serializable]
    public class VisitingView
    {
        [SerializeField]
        private GameObject _knockDoorSprite;
        [SerializeField]
        private AudioSource _knockDoorAudioSource;
        [SerializeField]
        private AudioSource _openDoorAudioSource;
        [SerializeField]
        private AudioSource _closeAudioSource;

        public void Initialize()
        {
            _knockDoorSprite.SetActive(false);
        }

        public void KnockDoor()
        {
            _knockDoorSprite.SetActive(true);
            _knockDoorAudioSource.Play();
        }

        public void AnswerDoor()
        {
            _openDoorAudioSource.Play();
        }
        
        public void CloseDoor()
        {
            _closeAudioSource.Play();
        }

        public void HideKnockDoorSprite() => _knockDoorSprite.SetActive(false);
    }
}