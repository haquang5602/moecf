using Com.Hapiga.Scheherazade.Common.Singleton;
using Google.Play.Common.LoadingScreen;
using UnityEngine;

namespace Com.Hapiga.CoffeeMoe.Manager
{
    [Singleton(DontDestroyOnLoad = true)]
    public class GameManager : SingletonBehavior<GameManager>, IManager
    {
        private void Start()
        {
            Initialize();
            //LevelManager.Instance.Initialize();

            //UILoadingScreen.StartUILoading();
        }
        protected override void OnDestroy()
        {
            Shutdown();
            base.OnDestroy();
        }
        public void Initialize()
        {
            Application.targetFrameRate = 61;
        }

        public void Shutdown()
        {
            // cleanup if needed
        }

    }
}