using Mono.Cecil;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    private float _saveTimer;
    public static GameManager Instance { get; private set; }
    public Dictionary<string, TechNode> GetTechDict() => techDict;

    [Header("Ресурсы")]
    public ResourceData metal;
    public ResourceData wood;
    public ResourceData essence;

    [Header("Технологии")]
    public List<TechNode> allTechNodes = new List<TechNode>();
    private Dictionary<string, TechNode> techDict = new Dictionary<string, TechNode>();

    [Header("Ascension (заготовка)")]
    public double ascensionCurrency;          // специальная валюта
    public int ascensionCount;
    // Здесь потом будут артефакты

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        InitializeResources();
        InitializeTechs();
    }

    private void InitializeResources()
    {
        metal = new ResourceData
        {
            type = ResourceType.Metal,
            displayName = "Металл",
            clickPower = 1,
            baseProductionPerSecond = 0
        };

        wood = new ResourceData
        {
            type = ResourceType.Wood,
            displayName = "Древесина",
            clickPower = 1,
            baseProductionPerSecond = 0
        };

        essence = new ResourceData
        {
            type = ResourceType.Essence,
            displayName = "Эссенция",
            clickPower = 1,
            baseProductionPerSecond = 0
        };
    }

    private void GenerateTechTreeForResource(ResourceType type, string prefix, double baseCostStart)
    {
        // Структура дерева:
        // Root (1)
        // ├── A1, A2, A3          (3)
        // │   ├── A1a, A1b, A1c
        // │   ├── A2a, A2b, A2c
        // │   └── A3a, A3b, A3c   (9)
        // Итого 13 основных + 1 StageUnlocker = 14

        string rootId = $"{prefix}_root";

        // 1. Корень
        allTechNodes.Add(new TechNode
        {
            id = rootId,
            name = $"{GetResourceName(type)}: Основа",
            description = "+0.1 базовой добычи",
            resourceType = type,
            stage = 0,
            baseCost = baseCostStart,
            effectType = TechEffectType.BaseProduction,
            effectPerLevel = 0.1,
            maxLevel = 20
        });

        // 2. Три главные ветки
        string[] branchNames = { "Сила", "Скорость", "Удача" };
        TechEffectType[] branchEffects = {
        TechEffectType.ClickPower,
        TechEffectType.ProductionMultiplier,
        TechEffectType.CritChance
    };
        double[] branchValues = { 0.4, 0.08, 0.015 };

        for (int i = 0; i < 3; i++)
        {
            string branchId = $"{prefix}_branch_{i}";

            allTechNodes.Add(new TechNode
            {
                id = branchId,
                name = $"{GetResourceName(type)}: {branchNames[i]}",
                description = GetEffectDescription(branchEffects[i], branchValues[i]),
                resourceType = type,
                stage = 0,
                baseCost = baseCostStart * 3,
                effectType = branchEffects[i],
                effectPerLevel = branchValues[i],
                prerequisiteIds = new List<string> { rootId },
                maxLevel = 25
            });

            // 3. По три подветки от каждой
            string[] subNames = { "Улучшение I", "Улучшение II", "Улучшение III" };
            TechEffectType[] subEffects = {
            TechEffectType.BaseProduction,
            TechEffectType.CritMultiplier,
            TechEffectType.Quality
        };
            double[] subValues = { 0.15, 0.25, 1 };

            for (int j = 0; j < 3; j++)
            {
                string subId = $"{prefix}_sub_{i}_{j}";

                allTechNodes.Add(new TechNode
                {
                    id = subId,
                    name = $"{GetResourceName(type)}: {branchNames[i]} → {subNames[j]}",
                    description = GetEffectDescription(subEffects[j], subValues[j]),
                    resourceType = type,
                    stage = 0,
                    baseCost = baseCostStart * 8,
                    effectType = subEffects[j],
                    effectPerLevel = subValues[j],
                    prerequisiteIds = new List<string> { branchId },
                    maxLevel = 20
                });
            }
        }

        // 4. 14-я технология — открытие следующей стадии
        allTechNodes.Add(new TechNode
        {
            id = $"{prefix}_stage_unlock",
            name = $"{GetResourceName(type)}: Переход на новую стадию",
            description = "Открывает следующую стадию развития",
            resourceType = type,
            stage = 0,
            baseCost = baseCostStart * 50,
            effectType = TechEffectType.UnlockStage,
            effectPerLevel = 1,
            isStageUnlocker = true,
            maxLevel = 1,
            // Требует все 9 подветок (можно упростить)
            prerequisiteIds = new List<string>
        {
            $"{prefix}_sub_0_0", $"{prefix}_sub_0_1", $"{prefix}_sub_0_2",
            $"{prefix}_sub_1_0", $"{prefix}_sub_1_1", $"{prefix}_sub_1_2",
            $"{prefix}_sub_2_0", $"{prefix}_sub_2_1", $"{prefix}_sub_2_2"
        }
        });
    }

    private string GetResourceName(ResourceType type)
    {
        return type switch
        {
            ResourceType.Metal => "Металл",
            ResourceType.Wood => "Дерево",
            ResourceType.Essence => "Эссенция",
            _ => "Ресурс"
        };
    }

    private string GetEffectDescription(TechEffectType type, double value)
    {
        return type switch
        {
            TechEffectType.BaseProduction => $"+{value} базовой добычи за уровень",
            TechEffectType.ProductionMultiplier => $"+{value * 100}% множителя за уровень",
            TechEffectType.ClickPower => $"+{value} силы клика за уровень",
            TechEffectType.CritChance => $"+{value * 100}% шанса крита за уровень",
            TechEffectType.CritMultiplier => $"+{value} к множителю крита за уровень",
            TechEffectType.Quality => $"+{value} качества за уровень",
            _ => "Улучшение"
        };
    }

    private void InitializeTechs()
    {
        allTechNodes.Clear();

        // Генерируем дерево для каждого ресурса
        GenerateTechTreeForResource(ResourceType.Metal, "metal", 15);
        GenerateTechTreeForResource(ResourceType.Wood, "wood", 10);
        GenerateTechTreeForResource(ResourceType.Essence, "essence", 25);

        // Заполняем словарь
        techDict.Clear();
        foreach (var tech in allTechNodes)
            techDict[tech.id] = tech;
    }

    private void Update()
    {
        // Автодобыча
        float dt = Time.deltaTime;

        AddResource(ResourceType.Metal, metal.GetProductionPerSecond() * dt);
        AddResource(ResourceType.Wood, wood.GetProductionPerSecond() * dt);
        AddResource(ResourceType.Essence, essence.GetProductionPerSecond() * dt);

        // Проверка перехода стадий
        CheckStageProgression(metal);
        CheckStageProgression(wood);
        CheckStageProgression(essence);
    }

    public void ClickResource(ResourceType type)
    {
        ResourceData res = GetResource(type);
        if (res == null) return;

        double gain = res.clickPower;

        // Проверка крита
        if (UnityEngine.Random.value < res.critChance)
        {
            gain *= res.critMultiplier;
            // Здесь можно вызвать эффект крита (текст "КРИТ!" и т.д.)
        }

        AddResource(type, gain);
    }

    public void AddResource(ResourceType type, double amount)
    {
        if (amount <= 0) return;

        ResourceData res = GetResource(type);
        res.amount += amount;
        res.totalEarned += amount;
    }

    public ResourceData GetResource(ResourceType type)
    {
        return type switch
        {
            ResourceType.Metal => metal,
            ResourceType.Wood => wood,
            ResourceType.Essence => essence,
            _ => null
        };
    }

    private void CheckStageProgression(ResourceData res)
    {
        if (res.CanAdvanceStage())
        {
            res.AdvanceStage();
            OnStageAdvanced(res);
        }
    }

    private void OnStageAdvanced(ResourceData res)
    {
        // Здесь можно разблокировать новые технологии, здания и т.д.
        Debug.Log($"Открыта новая стадия для {res.displayName}: {res.currentStage + 1}");

        // Пример: при переходе на определённые стадии открывать новые ветки технологий
    }

    // === Покупка технологий ===
    public bool TryBuyTech(string techId)
    {
        if (!techDict.TryGetValue(techId, out TechNode tech)) return false;
        if (!tech.IsUnlocked(techDict)) return false;

        // Было: tech.requiredResource  →  стало: tech.resourceType
        ResourceData res = GetResource(tech.resourceType);
        if (!tech.CanBuy(res)) return false;

        // Теперь Buy принимает два аргумента: resource + GameManager
        tech.Buy(res, this);
        return true;
    }

    // === ASCENSION (заготовка) ===
    public void PerformAscension()
    {
        // Считаем, сколько валюты асценшена дать
        double points = CalculateAscensionPoints();
        ascensionCurrency += points;
        ascensionCount++;

        // Сброс прогресса
        ResetProgress();

        Debug.Log($"Ascension #{ascensionCount}. Получено {points} валюты асценшена.");
    }

    private double CalculateAscensionPoints()
    {
        // Простая формула — можно сделать сложнее
        return System.Math.Sqrt(metal.totalEarned + wood.totalEarned + essence.totalEarned) / 1000.0;
    }

    private void ResetProgress()
    {
        metal.amount = 0;
        wood.amount = 0;
        essence.amount = 0;

        metal.currentStage = 0;
        wood.currentStage = 0;
        essence.currentStage = 0;

        metal.productionMultiplier = 1;
        wood.productionMultiplier = 1;
        essence.productionMultiplier = 1;

        metal.baseProductionPerSecond = 0;
        wood.baseProductionPerSecond = 0;
        essence.baseProductionPerSecond = 0;

        metal.clickPower = 1;
        wood.clickPower = 1;
        essence.clickPower = 1;

        // Сброс уровней технологий (или частичный)
        foreach (var tech in allTechNodes)
        {
            tech.currentLevel = 0;
        }

        // Артефакты асценшена остаются
    }

    // Позже здесь будет покупка артефактов за ascensionCurrency
}