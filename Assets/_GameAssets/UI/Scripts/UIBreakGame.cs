using UnityEngine;
using UnityEngine.UI;

public class UIBreakGame : Hapiga.UI.BaseUI
{
    [SerializeField] Button btnExit, btnRetry;

    private void Start()
    {
        btnExit.onClick.AddListener(Exit);
        btnRetry.onClick.AddListener(Retry);
    }

    public void OpenUI()
    {
        Show();
    }
    public void CloseUI()
    {
        Hide();
    }

    private void Exit()
    {
        //TODO: Exit
    }

    private void Retry()
    {
         //TODO: retry
    }
}
