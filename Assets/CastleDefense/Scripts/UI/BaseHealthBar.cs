using UnityEngine;
using UnityEngine.UI;

/// <summary>HP bar floating above a castle (world-space canvas).</summary>
public class BaseHealthBar : MonoBehaviour
{
    public Castle castle;
    public Image fill;   // Image Type = Filled, Horizontal
    public Text label;

    void Update()
    {
        if (castle == null) return;
        fill.fillAmount = castle.HealthPercent;
        label.text = $"{castle.Health} / {castle.maxHealth}";
    }
}
