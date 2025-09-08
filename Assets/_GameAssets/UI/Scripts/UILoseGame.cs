using UnityEngine;
using UnityEngine.UI;

public class UILoseGame : Hapiga.UI.BaseUI
{
    [SerializeField] Button btnExit, btnTryagain;

    private void Start()
    {
        btnExit.onClick.AddListener(Exit);
        btnTryagain.onClick.AddListener(TryAgain);
    }
    public void OpenUI()
    {
        Show();
        UIManager.Instance?.UILifeCoin.OpenUI();
    }

    public void CloseUI()
    {
        UIManager.Instance?.UILifeCoin.CloseUI();
        Hide();
    }

    private void Exit()
    {
        //TODO:Back to Home
    }

    private void TryAgain()
    {
        //TODO: check life on data
        bool HaveLife = Random.Range(0, 2) == 1;
        if(HaveLife)
        {
            //TODO: Try again
        }
        else
        {
            Exit();
        }
    }
}
