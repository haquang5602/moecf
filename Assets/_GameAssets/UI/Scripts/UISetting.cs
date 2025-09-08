using Helper;
using UnityEngine;
using UnityEngine.UI;

public class UISetting : Hapiga.UI.BaseUI
{
    [SerializeField] Button btnExit, btnPrivacyPolicy, btnRestorePurchase;
    [SerializeField] Button btnContinue, btnQuit;
    [SerializeField] Transform ingameFunction;
    bool openIngameFunction;
    private void Start()
    {
        btnExit.onClick.AddListener(CloseUI);
        btnPrivacyPolicy.onClick.AddListener(PrivacyPolicy);
        btnRestorePurchase.onClick.AddListener(RestorePurchase);
        btnContinue.onClick.AddListener(Continue);
        btnQuit.onClick.AddListener(QuitGame);
    }
    public void OpenUI(OpenSettingPlacement openSettingPlacement)
    {
        openIngameFunction = openSettingPlacement == OpenSettingPlacement.Ingame;
        ingameFunction.gameObject.SetActive(openIngameFunction);
        Show();

        if(openIngameFunction)
        {
            UIManager.Instance?.UILifeCoin.OpenUI(true, false);
        }
    }

    private void CloseUI()
    {
        if(openIngameFunction)
        {
            UIManager.Instance?.UILifeCoin.CloseUI();
            openIngameFunction = false;
        }
        Hide();
    }

    private void Continue()
    {
        //TODO: Logicn continue
    }
    private void QuitGame()
    {
        //TODO: Logic quit game
    }

    private void PrivacyPolicy()
    {
        //TODO: Logic privacy Policy
    }

    private void RestorePurchase()
    {
        //TODO: logic restore
    }
}
