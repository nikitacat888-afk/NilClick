using System;
using UnityEngine;

[Serializable]
public class ResourceData
{
    public ResourceType type;
    public string displayName;

    [Header("Текущие значения")]
    public double amount;
    public double totalEarned;

    [Header("Добыча")]
    public double baseProductionPerSecond = 0;      // Базовая автодобыча
    public double productionMultiplier = 1;         // Множитель (зависит от базовой добычи)
    public double clickPower = 1;

    [Header("Крит")]
    public float critChance = 0.05f;                // 5% по умолчанию
    public float critMultiplier = 3f;               // ×3 при крите

    [Header("Качество")]
    public int qualityLevel = 0;                    // Открывает новые рецепты

    [Header("Стадии")]
    public int currentStage = 0;
    public const int MaxStages = 12;

    public double[] stageRequirements = new double[12]
    {
        100, 500, 2500, 12000, 60000, 300000,
        1_500_000, 8_000_000, 40_000_000, 200_000_000, 1_000_000_000, 5_000_000_000
    };

    // Итоговое производство = базовая × множитель
    public double GetProductionPerSecond()
    {
        return baseProductionPerSecond * productionMultiplier;
    }

    public bool CanAdvanceStage()
    {
        if (currentStage >= MaxStages - 1) return false;
        return totalEarned >= stageRequirements[currentStage];
    }

    public void AdvanceStage()
    {
        if (CanAdvanceStage())
        {
            currentStage++;
            Debug.Log($"{displayName} → Стадия {currentStage + 1}");
        }
    }
}