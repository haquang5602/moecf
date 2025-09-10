using Com.Hapiga.CoffeeMoe.Manager;
using Helper;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIHome : Hapiga.UI.BaseUI
{
    [SerializeField] Button btnProfile, btnLife, btnCoin, btnSetting;
    [SerializeField] Button btnShop, btnHome, btnQuest, btnPlay;
    [SerializeField] TextMeshProUGUI txtCurrentLevel;

    private void OnEnable()
    {
        SaveManager.OnLevelChanged += UpdateCurrentLevelText;
    }

    private void OnDisable()
    {
        SaveManager.OnLevelChanged -= UpdateCurrentLevelText;
    }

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

        UpdateCurrentLevelText();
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

        int currentLevel = SaveManager.LoadLevel();
        LevelStateManager.Instance.StartLevel(currentLevel);
    }

    private void CloseUI()
    {
        Hide();
    }

    private void UpdateCurrentLevelText()
    {
        int currentLevel = SaveManager.LoadLevel();
        if (txtCurrentLevel != null)
            txtCurrentLevel.text = $"Level {currentLevel}";
    }
}
