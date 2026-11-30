using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ClickerUI : MonoBehaviour
{
    [Header("Кнопки клика")]
    public Button metalClickButton;
    public Button woodClickButton;
    public Button essenceClickButton;

    [Header("Текст ресурсов")]
    public TextMeshProUGUI metalText;
    public TextMeshProUGUI woodText;
    public TextMeshProUGUI essenceText;

    [Header("Стадии")]
    public TextMeshProUGUI metalStageText;
    public TextMeshProUGUI woodStageText;
    public TextMeshProUGUI essenceStageText;

    private void Start()
    {
        metalClickButton.onClick.AddListener(() => GameManager.Instance.ClickResource(ResourceType.Metal));
        woodClickButton.onClick.AddListener(() => GameManager.Instance.ClickResource(ResourceType.Wood));
        essenceClickButton.onClick.AddListener(() => GameManager.Instance.ClickResource(ResourceType.Essence));
    }

    private void Update()
    {
        var gm = GameManager.Instance;
        if (gm == null) return;

        metalText.text = $"Металл: {FormatNumber(gm.metal.amount)}";
        woodText.text = $"Дерево: {FormatNumber(gm.wood.amount)}";
        essenceText.text = $"Эссенция: {FormatNumber(gm.essence.amount)}";

        metalStageText.text = $"Стадия: {gm.metal.currentStage + 1}/12";
        woodStageText.text = $"Стадия: {gm.wood.currentStage + 1}/12";
        essenceStageText.text = $"Стадия: {gm.essence.currentStage + 1}/12";
    }

    private string FormatNumber(double value)
    {
        if (value < 1000) return value.ToString("F0");
        if (value < 1_000_000) return (value / 1000).ToString("F2") + "K";
        if (value < 1_000_000_000) return (value / 1_000_000).ToString("F2") + "M";
        return (value / 1_000_000_000).ToString("F2") + "B";
    }
}