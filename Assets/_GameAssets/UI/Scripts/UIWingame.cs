using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIWingame : Hapiga.UI.BaseUI
{
    [SerializeField] TextMeshProUGUI txtReward;
    [SerializeField] Button btnX2Coin, btnNext;

    private void Start()
    {
        btnX2Coin.onClick.AddListener(X2Coin);
        btnNext.onClick.AddListener(Next);
    }

    private void X2Coin()
    {
        //TODO:  x2 coin
    }

    private void Next()
    {
        CloseUI();
        UIManager.Instance?.UIHome.Show();
        //TODO: Next
    }
    public void ShowUI()
    {
        Show();
        UIManager.Instance?.UILifeCoin.OpenUI(false, true);
    }
    public void CloseUI()
    {
        UIManager.Instance?.UILifeCoin.CloseUI();
        Hide();
    }
}
