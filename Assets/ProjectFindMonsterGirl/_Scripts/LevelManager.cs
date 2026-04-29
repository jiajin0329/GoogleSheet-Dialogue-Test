using System.Threading;
using Cysharp.Threading.Tasks;
using Logy.UnityCommonV01;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace ProjectFindMonsterGirl
{
    public class LevelManager : MonoBehaviour
    {
        private CancellationTokenSource _cancellationTokenSource;

        [SerializeField]
        private Features _features;

        [SerializeField]
        private Button _reStartButton;
        
        private State _state;

        private enum State : byte
        {
            none,
            awake,
            start,
            update
        }

        public LevelManager()
        {
            _cancellationTokenSource = new();
            _features = new(_cancellationTokenSource.Token);
        }

        private async UniTaskVoid Awake()
        {
            await _features.Initialize();
            _reStartButton.onClick.AddListener(ReloadScene);

            _state = State.awake;
        }

        private void ReloadScene()
        {
            _features.room.AllRoomCharactersCancel();

            Scene _currentScene = SceneManager.GetActiveScene();
            SceneManager.LoadScene(_currentScene.buildIndex);
        }

        private async UniTaskVoid Start()
        {
            await UniTaskEX.WaitUntil(() => _state > State.none, _cancellationTokenSource.Token);

            _features.Start();

            _state = State.start;
        }
        
        private void Update()
        {
            if (_state < State.start)
                return;

            _features.Tick();
        }

        private void OnDestroy()
        {
            _cancellationTokenSource.Cancel();
            _features.Destroy();
        }

        private void OnDrawGizmos()
        {
            _features.DrawGizmos();
        }
    }
}