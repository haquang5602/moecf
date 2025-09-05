using UnityEngine;
using UnityEngine.UI;
using Helper;

public class UIIngame : Hapiga.UI.BaseUI
{
    [SerializeField] Button btnSetting, btnRetry;
    [SerializeField] Button[] boosters;
    private void Start()
    {
        btnSetting.onClick.AddListener(OpenUISetting);
    }
    private void OpenUISetting()
    {
        UIManager.Instance?.UISetting.OpenUI(OpenSettingPlacement.Ingame);
    }
}
