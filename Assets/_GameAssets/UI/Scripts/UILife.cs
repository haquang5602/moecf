using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UILife : Hapiga.UI.BaseUI
{
    [SerializeField] Image imgRefill, imgMaxLife;
    [SerializeField] Button btnExit, btnAdsRefill, btnRefill;
    [SerializeField] TextMeshProUGUI txtCountDown;

    private void Start()
    {
        btnExit.onClick.AddListener(CloseUI);
        btnAdsRefill.onClick.AddListener(AdsRefill);
        btnRefill.onClick.AddListener(CoinRefill);
    }
    public void OpenUI()
    {
        //TODO: logic maxLife by data
        bool maxLife = Random.Range(0, 2) == 1;

        imgRefill.gameObject.SetActive(!maxLife);
        imgMaxLife.gameObject.SetActive(maxLife);
        Show();
    }

    private void CloseUI()
    {
        Hide();
    }
    private void AdsRefill()
    {
        //TODO: Ads to refill life
    }

    private void CoinRefill()
    {
        //TODO: Coin to refill life
    }
}
