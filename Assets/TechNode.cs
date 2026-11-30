using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class TechNode
{
    public string id;
    public string name;
    public string description;

    public ResourceType resourceType;           // К какому ресурсу относится
    public int stage;                           // На какой стадии доступна (0–11)

    public double baseCost;
    public int maxLevel = 25;
    public int currentLevel = 0;

    public TechEffectType effectType;
    public double effectPerLevel;               // Сколько даёт за 1 уровень

    public List<string> prerequisiteIds = new List<string>();

    // --- Служебные ---
    public bool isStageUnlocker = false;        // Если true — это 14-я технология, открывающая новую стадию

    public bool IsUnlocked(Dictionary<string, TechNode> allTechs)
    {
        if (prerequisiteIds == null || prerequisiteIds.Count == 0) return true;

        foreach (var id in prerequisiteIds)
        {
            if (!allTechs.ContainsKey(id) || allTechs[id].currentLevel < 1)
                return false;
        }
        return true;
    }

    public double GetCurrentCost()
    {
        return baseCost * Math.Pow(1.18, currentLevel);
    }

    public bool CanBuy(ResourceData resource)
    {
        return currentLevel < maxLevel && resource.amount >= GetCurrentCost();
    }

    public void Buy(ResourceData resource, GameManager gm)
    {
        if (!CanBuy(resource)) return;

        resource.amount -= GetCurrentCost();
        currentLevel++;

        ApplyEffect(resource, gm);
    }

    private void ApplyEffect(ResourceData resource, GameManager gm)
    {
        switch (effectType)
        {
            case TechEffectType.BaseProduction:
                resource.baseProductionPerSecond += effectPerLevel;
                break;

            case TechEffectType.ProductionMultiplier:
                resource.productionMultiplier += effectPerLevel;
                break;

            case TechEffectType.ClickPower:
                resource.clickPower += effectPerLevel;
                break;

            case TechEffectType.CritChance:
                resource.critChance += (float)effectPerLevel;
                // Ограничиваем максимум 80%
                if (resource.critChance > 0.8f) resource.critChance = 0.8f;
                break;

            case TechEffectType.CritMultiplier:
                resource.critMultiplier += (float)effectPerLevel;
                break;

            case TechEffectType.Quality:
                resource.qualityLevel += (int)effectPerLevel;
                break;

            case TechEffectType.UnlockStage:
                // Открывает следующую стадию принудительно (или даёт большой бонус)
                if (isStageUnlocker)
                {
                    resource.AdvanceStage();
                }
                break;
        }
    }
}