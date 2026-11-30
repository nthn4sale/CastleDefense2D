using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// One unit in the recruitment panel. Looks normal when the player can recruit,
/// darker when not (not enough money or on cooldown). Shows the cooldown in
/// seconds only while cooling down.
/// </summary>
public class RecruitCard : MonoBehaviour
{
    public UnitData unit;
    public Button button;
    public Image icon;
    public Text nameText;
    public Text costText;
    public Text cooldownText;
    public Image darkOverlay;

    static readonly Color CostOk = new Color(1f, 0.86f, 0.25f);
    static readonly Color CostTooHigh = new Color(1f, 0.4f, 0.35f);

    public float CooldownLeft { get; private set; }
    public bool IsReady
    {
        get
        {
            var bm = BattleManager.Instance;
            return unit != null && bm != null && !bm.IsOver && CooldownLeft <= 0f && bm.CanAfford(unit.cost);
        }
    }

    void Awake()
    {
        button.onClick.AddListener(Recruit);
        if (unit == null) return;
        nameText.text = unit.displayName;
        costText.text = $"${unit.cost}";
        icon.sprite = unit.sprite;
        icon.preserveAspect = true;
    }

    public void Recruit()
    {
        if (!IsReady) return;
        if (BattleManager.Instance.TryRecruit(unit))
            CooldownLeft = unit.spawnCooldown;
    }

    void Update()
    {
        var bm = BattleManager.Instance;
        if (unit == null || bm == null) return;

        if (CooldownLeft > 0f) CooldownLeft = Mathf.Max(0f, CooldownLeft - Time.deltaTime);

        darkOverlay.enabled = !IsReady;
        bool cooling = CooldownLeft > 0f;
        cooldownText.gameObject.SetActive(cooling);
        if (cooling) cooldownText.text = $"{CooldownLeft:0.0}s";
        costText.color = bm.CanAfford(unit.cost) ? CostOk : CostTooHigh;
    }
}
