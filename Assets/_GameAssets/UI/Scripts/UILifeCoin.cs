using UnityEngine;
using UnityEngine.UI;

public class UILifeCoin : Hapiga.UI.BaseUI
{
    [SerializeField] Button btnLife, btnCoin;

    private void Start()
    {
        btnLife.onClick.AddListener(ShowUILife);
        btnCoin.onClick.AddListener(ShowCoinShop);
    }
    public void OpenUI(bool showLife = true, bool showCoin = true)
    {
        btnLife.gameObject.SetActive(showLife);
        btnCoin.gameObject.SetActive(showCoin);
        Show();
    }

    public void CloseUI()
    {
        Hide();
    }

    private void ShowUILife()
    {
        UIManager.Instance?.UILife.OpenUI();
    }

    private void ShowCoinShop()
    {
        //TODO: show gold shop
    }
}
