using System;
using UnityEngine;
using Com.Hapiga.Scheherazade.Common.Singleton;

namespace Com.Hapiga.CoffeeMoe.Manager
{
    public enum LevelState
    {
        None,
        Playing,
        Paused,
        Won,
        Lost
    }

    public class LevelStateManager : SingletonBehavior<LevelStateManager>
    {
        public event Action<LevelState> OnStateChanged;
        public event Action OnLevelStarted;
        public event Action OnLevelWon;
        public event Action OnLevelLost;
        public event Action OnLevelPaused;
        public event Action OnLevelResumed;

        public LevelState CurrentState { get; private set; } = LevelState.None;

        [SerializeField] private LevelManager levelManager;

        public void StartLevel(int levelIndex)
        {
            //GameManager.Instance.boosterController.StopAllCoroutines();
            GameManager.Instance.spoolSlots.ClearAllSlots();
            levelManager.StartLevel(levelIndex);
            SetState(LevelState.Playing);
            OnLevelStarted?.Invoke();
        }

        public void WinLevel()
        {
            if (CurrentState != LevelState.Playing) return;
            SetState(LevelState.Won);
            OnLevelWon?.Invoke();
        }

        public void LoseLevel()
        {
            if (CurrentState != LevelState.Playing) return;
            SetState(LevelState.Lost);
            OnLevelLost?.Invoke();
        }

        public void PauseLevel()
        {
            if (CurrentState != LevelState.Playing) return;
            SetState(LevelState.Paused);
            OnLevelPaused?.Invoke();
        }

        public void ResumeLevel()
        {
            if (CurrentState != LevelState.Paused) return;
            SetState(LevelState.Playing);
            OnLevelResumed?.Invoke();
        }

        public void RestartLevel(int levelIndex)
        {
            levelManager.StartLevel(levelIndex);
            SetState(LevelState.Playing);
            OnLevelStarted?.Invoke();
        }

        private void SetState(LevelState newState)
        {
            if (CurrentState == newState) return;
            CurrentState = newState;
            OnStateChanged?.Invoke(CurrentState);
            Debug.Log($"[LevelStateManager] State changed to: {CurrentState}");
        }
    }
}
