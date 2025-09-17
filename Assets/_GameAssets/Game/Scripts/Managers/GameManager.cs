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

        public UserData userData;

        protected override void Awake()
        {
            base.Awake();
            Initialize();
            LoadData();
        }


        private void LoadData()
        {
            userData = UserData.LoadData();
            //UserData.OnLevelChanged += level => Debug.Log("Level changed: " + level);
            //UserData.OnCoinChanged += coin => Debug.Log("Coin changed: " + coin);
        }

        private void SaveData()
        {
            if (userData != null)
            {
                UserData.SaveData(userData);
            }
        }

        protected override void OnDestroy()
        {
            SaveData();
            Shutdown();
            base.OnDestroy();
        }

        public void Initialize()
        {
            Application.targetFrameRate = 61;
        }

        public void Shutdown()
        {
        }

        public void AddCoin(int amount)
        {
            userData.SetCoin(userData.Coin + amount);
        }

        public void NextLevel()
        {
            userData.SetLevel(userData.Level + 1);
        }
    }
}