using UnityEngine;
using UnityEngine.UI;

public class OxygenHUD : MonoBehaviour
{
    [SerializeField] OxygenSystem oxygen;
    [SerializeField] Image bar;
    [SerializeField] Text label;

    static readonly Color[] stageColors =
    {
        new Color(0.2f, 0.9f, 0.4f), // vert
        new Color(0.6f, 0.9f, 0.2f), // vert-jaune
        new Color(1f, 0.6f, 0.1f),   // orange
        new Color(1f, 0.15f, 0.15f)  // rouge
    };

    void Update()
    {
        bar.fillAmount = oxygen.Current / oxygen.Max;
        bar.color = stageColors[oxygen.GetStage()];
        label.text = $"O₂ {oxygen.Percent:0}%";
    }
}