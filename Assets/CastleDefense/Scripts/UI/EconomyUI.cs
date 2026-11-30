using UnityEngine;
using UnityEngine.UI;

/// <summary>Bottom-left: money ($50/250), income and the economy upgrade button.</summary>
public class EconomyUI : MonoBehaviour
{
    public Text moneyText;
    public Text incomeText;
    public Button upgradeButton;
    public Text upgradeText;
    public Image upgradeDarkOverlay;

    void Awake() => upgradeButton.onClick.AddListener(Upgrade);

    public void Upgrade() => BattleManager.Instance?.TryUpgradeEconomy();

    void Update()
    {
        var bm = BattleManager.Instance;
        if (bm == null) return;

        moneyText.text = $"${Mathf.FloorToInt(bm.Money)}/{bm.MaxMoney}";
        incomeText.text = $"Lv.{bm.EconomyLevel + 1}   +{bm.Income:0}/s";

        if (bm.CanUpgradeEconomy)
        {
            upgradeText.text = $"UPGRADE\n${bm.EconomyUpgradeCost}";
            upgradeDarkOverlay.enabled = !bm.CanAfford(bm.EconomyUpgradeCost) || bm.IsOver;
        }
        else
        {
            upgradeText.text = "MAX\nLEVEL";
            upgradeDarkOverlay.enabled = true;
        }
    }
}
