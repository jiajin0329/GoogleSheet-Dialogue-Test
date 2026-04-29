using System;
using Unity.Cinemachine;
using UnityEngine;

namespace ProjectFindMonsterGirl
{
    [Serializable]
    public class CinemachineCameraHelper
    {
        [SerializeField]
        private CinemachineCamera _cinemachineCamera;
        private Transform _startFollow;
        private float _startOrthographicSize;

        public void Initialize()
        {
            _startFollow = _cinemachineCamera.Follow;
            _startOrthographicSize = _cinemachineCamera.Lens.OrthographicSize;
        }

        public void Reset()
        {
            _cinemachineCamera.Follow = _startFollow;
            _cinemachineCamera.Lens.OrthographicSize = _startOrthographicSize;
        }

        public void SetFollow(Transform _follow) => _cinemachineCamera.Follow = _follow;

        public float GetOrthographicSize() => _cinemachineCamera.Lens.OrthographicSize;

        public void SetOrthographicSize(float _set) => _cinemachineCamera.Lens.OrthographicSize = _set;
    }
}