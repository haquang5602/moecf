using Com.Hapiga.CoffeeMoe.Manager;
using Hapiga.UI;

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
        UIWingame.ShowUI();

        int currentLevel = SaveManager.LoadLevel();
        int nextLevel = currentLevel + 1;
        SaveManager.SaveLevel(nextLevel);
    }

    private void ShowLoseUI()
    {
        UILoseGame.OpenUI();
    }
}
