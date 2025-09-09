using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Helper;

public class UIIngame : Hapiga.UI.BaseUI
{
    [SerializeField] Button btnSetting, btnRetry;
    [SerializeField] Button[] boosters;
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
        UpdateCurrentLevelText();
    }

    private void OpenUISetting()
    {
        UIManager.Instance?.UISetting.OpenUI(OpenSettingPlacement.Ingame);
    }

    private void UpdateCurrentLevelText()
    {
        int currentLevel = SaveManager.LoadLevel();
        if (txtCurrentLevel != null)
            txtCurrentLevel.text = $"Level {currentLevel}";
    }
}
