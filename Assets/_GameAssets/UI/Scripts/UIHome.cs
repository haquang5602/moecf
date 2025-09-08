using UnityEngine;
using UnityEngine.UI;
using Helper;
using Com.Hapiga.CoffeeMoe.Manager;

public class UIHome : Hapiga.UI.BaseUI
{
    [SerializeField] Button btnProfile, btnLife, btnCoin, btnSetting;
    [SerializeField] Button btnShop, btnHome, btnQuest, btnPlay;
    private void Start()
    {
        btnSetting.onClick.AddListener(OpenUISetting);
        btnProfile.onClick.AddListener(ShowUIProfile);
        btnLife.onClick.AddListener(ShowUIlife);
        btnCoin.onClick.AddListener(ShowCoinShop);
        btnShop.onClick.AddListener(ShowUIShop);
        btnHome.onClick.AddListener(ShowUIHome);
        btnQuest.onClick.AddListener(ShowUIQuest);
        btnPlay.onClick.AddListener(PlayGame);
    }
    private void OpenUISetting()
    {
        UIManager.Instance?.UISetting.OpenUI(OpenSettingPlacement.Home);
    }

    private void ShowUIProfile()
    {
        //TODO: Show Profile
    }

    private void ShowUIlife()
    {
        UIManager.Instance?.UILife.OpenUI();
    }

    private void ShowCoinShop()
    {
        //TODO: show coin shop
    }
    private void ShowUIShop()
    {
        //TODO: show shop
    }
    private void ShowUIHome()
    {
        //TODO: ShowUIhome
    }

    private void ShowUIQuest()
    {
        //TODO: showUIquest
    }
    private void PlayGame()
    {
        CloseUI();
        UIManager.Instance.UIIngame.Show();
        LevelStateManager.Instance.StartLevel(30);
    }

    private void CloseUI()
    {
        Hide();
    }
}
