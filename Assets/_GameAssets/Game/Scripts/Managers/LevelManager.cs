// LevelManager.cs
using Com.Hapiga.CoffeeMoe.Renderers;
using UnityEngine;

namespace Com.Hapiga.CoffeeMoe.Manager
{
    public class LevelManager : MonoBehaviour
    {
        public string configFile = "Configs/map01";
        public GridBaseRenderer gridBaseRenderer;
        public GridObjectRenderer gridObjectRenderer;
        public GridFabricRenderer gridFabricRenderer;

        private LevelConfig currentLevelConfig;

        private void Start()
        {
            StartLevel();
        }

        public void StartLevel()
        {
            currentLevelConfig = LoadLevelConfig(configFile);
            if (currentLevelConfig == null)
            {
                Debug.LogError("Không load được LevelConfig!");
                return;
            }

            // render dựa trên config đã load
            gridBaseRenderer.RenderBase(currentLevelConfig.sharedGrid);
            gridObjectRenderer.RenderObjects(currentLevelConfig.sharedGrid);
            gridFabricRenderer.RenderFabric(currentLevelConfig.fabricGrid);
        }

        private LevelConfig LoadLevelConfig(string configFile)
        {
            TextAsset jsonFile = Resources.Load<TextAsset>(configFile);
            if (jsonFile == null)
            {
                Debug.LogError($"Không tìm thấy file config ở Resources/{configFile}.json");
                return null;
            }
            return JsonUtility.FromJson<LevelConfig>(jsonFile.text);
        }
    }

}



//[Header("Level Data")]
//public LevelDatabase levelDatabase;
//public Transform levelParent;

//public event Action<LevelStatus> OnLevelCompleted;
//public event Action OnLevelStarted;
//public event Action OnLevelStopped;
//public event Action OnLevelReplayed;
//public event Action<LevelStatus> OnLevelStatusChanged;
//public event Action<bool> OnPauseStateChanged;

//public LevelStatus LevelStatus
//{
//    get => _status;
//    private set
//    {
//        if (_status == value) return;
//        _status = value;
//        OnLevelStatusChanged?.Invoke(_status);
//    }
//}

//public bool Paused => _pauseStack > 0;

//private LevelStatus _status;
//private int _pauseStack;
//private bool _coroutinesRunning;
//private Queue<IEnumerator> _coroutineQueue;
//private GameObject _currentLevelInstance;
//private int _currentLevelIndex = -1;

//public void Initialize()
//{
//    _coroutineQueue = new Queue<IEnumerator>();
//    LevelStatus = LevelStatus.None;
//    ApplyLevel(3);
//    StartLevel();
//}
//public void Shutdown()
//{
//    _coroutineQueue.Clear();
//    StopAllCoroutines();
//    OnLevelStarted = null;
//    OnLevelStopped = null;
//    OnLevelReplayed = null;
//    OnLevelStatusChanged = null;
//    OnPauseStateChanged = null;
//    OnLevelCompleted = null;

//    if (_currentLevelInstance != null)
//    {
//        Destroy(_currentLevelInstance);
//        _currentLevelInstance = null;
//    }
//}


//private void Update()
//{
//    if (_coroutinesRunning) return;
//    if (_coroutineQueue.Count > 0)
//    {
//        StartCoroutine(ProcessCoroutineQueue());
//    }
//}

//public void ApplyLevel(int levelNumber)
//{
//    QueueAction(ApplyLevelCoroutine(levelNumber));
//}

//public void StartLevel()
//{
//    QueueAction(StartLevelCoroutine());
//}

//public void StopLevel()
//{
//    QueueAction(StopLevelCoroutine());
//}

//public void ReplayLevel()
//{
//    QueueAction(ReplayLevelCoroutine());
//}

//public void PauseLevel()
//{
//    if (LevelStatus != LevelStatus.Playing) return;
//    _pauseStack++;
//    OnPauseStateChanged?.Invoke(Paused);
//}

//public void ResumeLevel()
//{
//    if (_pauseStack <= 0) return;
//    _pauseStack--;
//    OnPauseStateChanged?.Invoke(Paused);
//}

//private void QueueAction(IEnumerator coroutine)
//{
//    _coroutineQueue.Enqueue(coroutine);
//}

//private IEnumerator ProcessCoroutineQueue()
//{
//    var coroutine = _coroutineQueue.Dequeue();
//    if (coroutine == null) yield break;
//    _coroutinesRunning = true;
//    yield return StartCoroutine(coroutine);
//    _coroutinesRunning = false;
//}

//private IEnumerator ApplyLevelCoroutine(int levelNumber)
//{
//    if (LevelStatus != LevelStatus.None)
//    {
//        Debug.LogWarning("Cannot apply level while another level is in progress.");
//        yield break;
//    }

//    int index = levelNumber - 1;

//    if (levelDatabase == null || index < 0 || index >= levelDatabase.levels.Length)
//    {
//        Debug.LogError($"Invalid level number: {levelNumber}");
//        yield break;
//    }

//    if (_currentLevelInstance != null)
//    {
//        Destroy(_currentLevelInstance);
//    }

//    var prefab = levelDatabase.levels[index];
//    if (prefab != null)
//    {
//        _currentLevelInstance = Instantiate(prefab, levelParent ? levelParent : null);
//    }

//    _currentLevelIndex = index;
//    Debug.Log($"Level {levelNumber} applied.");
//}

//private IEnumerator StartLevelCoroutine()
//{
//    LevelStatus = LevelStatus.Playing;
//    OnLevelStarted?.Invoke();
//    yield break;
//}

//private IEnumerator StopLevelCoroutine()
//{
//    LevelStatus = LevelStatus.None;

//    if (_currentLevelInstance != null)
//    {
//        Destroy(_currentLevelInstance);
//        _currentLevelInstance = null;
//    }

//    OnLevelStopped?.Invoke();
//    yield break;
//}

//private IEnumerator ReplayLevelCoroutine()
//{
//    yield return StopLevelCoroutine();
//    yield return ApplyLevelCoroutine(_currentLevelIndex + 1);
//    yield return StartLevelCoroutine();
//    OnLevelReplayed?.Invoke();
//}

//private void HandleLevelCompleted()
//{
//    Debug.Log("Level Completed: " + LevelStatus);
//    OnLevelCompleted?.Invoke(LevelStatus);
//}
