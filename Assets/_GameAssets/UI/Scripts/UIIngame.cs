using Com.Hapiga.CoffeeMoe.Manager;
using Com.Hapiga.CoffeeMoe.Renderers;
using Com.Hapiga.CoffeeMoe.SpoolSlot;
using Helper;
using System.Linq;
using System.Numerics;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIIngame : Hapiga.UI.BaseUI
{
    [SerializeField] Button btnSetting, btnRetry;
    [SerializeField] Button[] boosters;
    [SerializeField] TextMeshProUGUI txtCurrentLevel;

    private void OnEnable()
    {
        SaveManager.OnLevelChanged += UpdateCurrentLevelText;
    }

    private void OnDisable()
    {
        SaveManager.OnLevelChanged -= UpdateCurrentLevelText;
    }

    private void Start()
    {
        btnSetting.onClick.AddListener(OpenUISetting);
        UpdateCurrentLevelText();
        boosters[0].onClick.AddListener(HandleBooster1Onclick);
        boosters[1].onClick.AddListener(HandleBooster2Onclick);
        boosters[2].onClick.AddListener(HandleBooster3Onclick);
    }

    private void OpenUISetting()
    {
        UIManager.Instance?.UISetting.OpenUI(OpenSettingPlacement.Ingame);
    }

    private void UpdateCurrentLevelText()
    {
        int currentLevel = SaveManager.LoadLevel();
        if (txtCurrentLevel != null)
            txtCurrentLevel.text = $"Level {currentLevel}";
    }

    private void HandleBooster1Onclick()
    {
        if (AnyAnimationPlaying()) return;
        GameManager.Instance.boosterController.ToggleBooster3();
    }
    private void HandleBooster2Onclick()
    {
        if (AnyAnimationPlaying()) return;
        GameManager.Instance.boosterController.ToggleBooster1();
    }
    private void HandleBooster3Onclick()
    {
        if (AnyAnimationPlaying()) return;
        GameManager.Instance.boosterController.ActivateBooster2();
    }

    private bool AnyAnimationPlaying()
    {
        var fabricFlow = GameManager.Instance?.gridFabricRenderer?.flowManager;
        if (fabricFlow != null && fabricFlow.IsAnimating)
            return true;

        var spools = GridObjectRenderer.Instance?.GetAllSpools();
        if (spools != null && spools.Any(s =>
        {
            var moveComp = s.GetComponent<SpoolMoveToSlot>();
            return moveComp != null && moveComp.IsAnimating;
        }))
            return true;

        return false;
    }
}
