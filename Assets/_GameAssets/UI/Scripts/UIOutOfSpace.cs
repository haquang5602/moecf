using UnityEngine;
using UnityEngine.UI;

public class UIOutOfSpace : Hapiga.UI.BaseUI
{
    [SerializeField] Button btnGiveup, btnContinue;

    private void Start()
    {
        btnGiveup.onClick.AddListener(GiveUp);
        btnContinue.onClick.AddListener(Continue);
    }

    public void OpenUI()
    {
        Show();
        UIManager.Instance.UILifeCoin.OpenUI();
    }

    public void CloseUI()
    {
        UIManager.Instance?.UILifeCoin.CloseUI();
        Hide();
    }
    private void GiveUp()
    {
        CloseUI();
        UIManager.Instance.UILoseGame.OpenUI();
    }

    private void Continue()
    {
        //TODO:Check Gold On Data
        bool HaveGold = Random.Range(0, 2) == 1;
        if(HaveGold)
        {
            CloseUI();
            //TODO:Continue game
        }
        else
        {
            //TODO:Open Shop
        }
    }
}
