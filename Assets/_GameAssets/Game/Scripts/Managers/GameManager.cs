using Com.Hapiga.CoffeeMoe.Renderers;
using Com.Hapiga.Scheherazade.Common.Singleton;
using Google.Play.Common.LoadingScreen;
using UnityEngine;
using Com.Hapiga.CoffeeMoe.SpoolSlot;

namespace Com.Hapiga.CoffeeMoe.Manager
{
    [Singleton(DontDestroyOnLoad = true)]
    public class GameManager : SingletonBehavior<GameManager>, IManager
    {
        public GridOccupancyManager gridOccupancyManager;
        public GridFabricRenderer gridFabricRenderer;
        public SpoolSlots spoolSlots;
        public BoosterController boosterController;

        private void Start()
        {
            Initialize();
            //LevelStateManager.Instance.StartLevel(30);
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