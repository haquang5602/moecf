using Com.Hapiga.CoffeeMoe.Manager;
using Hapiga.UI;
using System.Collections;
using UnityEngine;

public class UIManager : UIManagerSingleton<UIManager>
{
    public UIHome UIHome;
    public UILife UILife;
    public UISetting UISetting;
    public UIIngame UIIngame;
    public UIBreakGame UIBreakGame;
    public UIBooster UIBooster;
    public UIOutOfSpace UIOutOfSpace;
    public UILoseGame UILoseGame;
    public UIWingame UIWingame;
    public UINewElement UINewElement;
    public UILifeCoin UILifeCoin;

    [SerializeField] private float winUIDelay = 1f;

    private void Start()
    {
        if (LevelStateManager.Instance != null)
        {
            LevelStateManager.Instance.OnLevelWon += ShowWinUI;
            LevelStateManager.Instance.OnLevelLost += ShowLoseUI;
        }
    }

    private void OnDisable()
    {
        if (LevelStateManager.Instance != null)
        {
            LevelStateManager.Instance.OnLevelWon -= ShowWinUI;
            LevelStateManager.Instance.OnLevelLost -= ShowLoseUI;
        }
    }

    private void ShowWinUI()
    {
        StartCoroutine(DoShowWinUI());
    }

    private IEnumerator DoShowWinUI()
    {
        yield return new WaitForSeconds(winUIDelay);
        UIWingame.ShowUI();

        int currentLevel = GameManager.Instance.userData.Level;
        int nextLevel = currentLevel + 1;
        GameManager.Instance.userData.SetLevel(nextLevel);
    }


    private void ShowLoseUI()
    {
        UILoseGame.OpenUI();
    }
}
