using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIBooster : Hapiga.UI.BaseUI
{
    [SerializeField] Button btnExit, btnBuy;
    [SerializeField] TextMeshProUGUI txtTitle, txtDescription;
    [SerializeField] Image imgIcon;

    private void Start()
    {
        btnExit.onClick.AddListener(Exit);
        btnBuy.onClick.AddListener(Buy);
    }

    public void OpenUI()
    {
        Show();
        UIManager.Instance.UILifeCoin.OpenUI(false, true);
    }

    public void CloseUI()
    {
        UIManager.Instance.UILifeCoin.CloseUI();
        Hide();
    }

    private void Exit()
    {
        CloseUI();
    }

    private void Buy()
    {
        //TODO: Logic Buy
    }
}
