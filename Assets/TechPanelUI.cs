using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TechPanelUI : MonoBehaviour
{
    public Transform contentParent;          // Content внутри Scroll View
    public GameObject techButtonPrefab;

    public void OnMetalFilter() => SetFilter(ResourceType.Metal);
    public void OnWoodFilter() => SetFilter(ResourceType.Wood);
    public void OnEssenceFilter() => SetFilter(ResourceType.Essence);

    public ResourceType currentFilter = ResourceType.Wood; // Какой ресурс сейчас показываем

    private List<GameObject> spawnedButtons = new List<GameObject>();

    private void Start()
    {
        RefreshTechList();
    }

    public void RefreshTechList()
    {
        //проверка на работоспособность
        
        Debug.Log("RefreshTechList вызван");
        Debug.Log("Всего технологий: " + (GameManager.Instance != null ? GameManager.Instance.allTechNodes.Count.ToString() : "GameManager null"));

        // Очищаем старые кнопки
        foreach (var btn in spawnedButtons)
            Destroy(btn);
        spawnedButtons.Clear();

        var gm = GameManager.Instance;
        if (gm == null) return;

        foreach (var tech in gm.allTechNodes)
        {
            if (tech.resourceType != currentFilter) continue;

            GameObject go = Instantiate(techButtonPrefab, contentParent);
            spawnedButtons.Add(go);

            // Находим тексты
            var nameText = go.transform.Find("NameText")?.GetComponent<TextMeshProUGUI>();
            var descText = go.transform.Find("DescriptionText")?.GetComponent<TextMeshProUGUI>();
            var levelText = go.transform.Find("LevelText")?.GetComponent<TextMeshProUGUI>();
            var costText = go.transform.Find("CostText")?.GetComponent<TextMeshProUGUI>();
            var button = go.GetComponent<Button>();

            if (nameText) nameText.text = tech.name;
            if (descText) descText.text = tech.description;
            if (levelText) levelText.text = $"Ур. {tech.currentLevel}/{tech.maxLevel}";
            if (costText) costText.text = $"Стоимость: {FormatNumber(tech.GetCurrentCost())}";

            // Блокировка, если не открыта
            bool unlocked = tech.IsUnlocked(gm.GetTechDict());
            button.interactable = unlocked && tech.currentLevel < tech.maxLevel;

            // Цвет
            var colors = button.colors;
            colors.normalColor = unlocked ? Color.white : new Color(0.4f, 0.4f, 0.4f);
            button.colors = colors;

            // Покупка
            string techId = tech.id;
            button.onClick.AddListener(() =>
            {
                if (gm.TryBuyTech(techId))
                    RefreshTechList(); // Обновляем после покупки
            });
        }
    }

    public void SetFilter(ResourceType type)
    {
        currentFilter = type;
        RefreshTechList();
    }

    private string FormatNumber(double value)
    {
        if (value < 1000) return value.ToString("F0");
        if (value < 1_000_000) return (value / 1000).ToString("F1") + "K";
        if (value < 1_000_000_000) return (value / 1_000_000).ToString("F1") + "M";
        return (value / 1_000_000_000).ToString("F1") + "B";
    }
}