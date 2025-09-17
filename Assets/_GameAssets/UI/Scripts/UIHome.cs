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
        UserData.OnLevelChanged += UpdateCurrentLevelText;
    }

    private void OnDisable()
    {
        UserData.OnLevelChanged -= UpdateCurrentLevelText;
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

        UpdateCurrentLevelText(GameManager.Instance.userData.Level);
    }

    private void OpenUISetting()
    {
        UIManager.Instance?.UISetting.OpenUI(OpenSettingPlacement.Home);
    }

    private void ShowUIProfile()
    {
    }

    private void ShowUIlife()
    {
        UIManager.Instance?.UILife.OpenUI();
    }

    private void ShowCoinShop()
    {
    }

    private void ShowUIShop()
    {
    }

    private void ShowUIHome()
    {
    }

    private void ShowUIQuest()
    {
    }

    private void PlayGame()
    {
        CloseUI();
        UIManager.Instance.UIIngame.Show();

        int currentLevel = GameManager.Instance.userData.Level;
        LevelStateManager.Instance.StartLevel(currentLevel);
    }

    private void CloseUI()
    {
        Hide();
    }

    private void UpdateCurrentLevelText(int level)
    {
        if (txtCurrentLevel != null)
            txtCurrentLevel.text = $"Level {level}";
    }
}
