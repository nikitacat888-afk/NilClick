// Scripts/Network/ProgressService.cs
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProgressService : MonoBehaviour
{
    public static ProgressService Instance { get; private set; }

    public event Action OnProgressLoaded;
    public event Action OnProgressSaved;
    public event Action<string> OnProgressError;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void LoadProgress(Action onSuccess = null, Action<string> onError = null)
    {
        StartCoroutine(ApiClient.Instance.SendRequest<ProgressDto>(
            "GET", "/progress", null,
            dto =>
            {
                ApplyProgress(dto);
                OnProgressLoaded?.Invoke();
                onSuccess?.Invoke();
            },
            error =>
            {
                OnProgressError?.Invoke(error);
                onError?.Invoke(error);
            }
        ));
    }

    public void SaveProgress(Action onSuccess = null, Action<string> onError = null)
    {
        var dto = BuildProgressDto();
        StartCoroutine(ApiClient.Instance.SendRequest<object>(
            "PUT", "/progress", dto,
            _ =>
            {
                OnProgressSaved?.Invoke();
                onSuccess?.Invoke();
            },
            error =>
            {
                OnProgressError?.Invoke(error);
                onError?.Invoke(error);
            }
        ));
    }

    private ProgressDto BuildProgressDto()
    {
        var gm = GameManager.Instance;
        var dto = new ProgressDto
        {
            metalAmount = gm.metal.amount,
            woodAmount = gm.wood.amount,
            essenceAmount = gm.essence.amount,

            metalTotalEarned = gm.metal.totalEarned,
            woodTotalEarned = gm.wood.totalEarned,
            essenceTotalEarned = gm.essence.totalEarned,

            metalStage = gm.metal.currentStage,
            woodStage = gm.wood.currentStage,
            essenceStage = gm.essence.currentStage,

            metalBaseProduction = gm.metal.baseProductionPerSecond,
            woodBaseProduction = gm.wood.baseProductionPerSecond,
            essenceBaseProduction = gm.essence.baseProductionPerSecond,

            metalMultiplier = gm.metal.productionMultiplier,
            woodMultiplier = gm.wood.productionMultiplier,
            essenceMultiplier = gm.essence.productionMultiplier,

            metalClickPower = gm.metal.clickPower,
            woodClickPower = gm.wood.clickPower,
            essenceClickPower = gm.essence.clickPower,

            metalCritChance = gm.metal.critChance,
            woodCritChance = gm.wood.critChance,
            essenceCritChance = gm.essence.critChance,

            metalCritMultiplier = gm.metal.critMultiplier,
            woodCritMultiplier = gm.wood.critMultiplier,
            essenceCritMultiplier = gm.essence.critMultiplier,

            metalQuality = gm.metal.qualityLevel,
            woodQuality = gm.wood.qualityLevel,
            essenceQuality = gm.essence.qualityLevel,

            ascensionCurrency = gm.ascensionCurrency,
            ascensionCount = gm.ascensionCount,

            lastUpdatedUnix = DateTimeOffset.UtcNow.ToUnixTimeSeconds()
        };

        // Технологии
        foreach (var tech in gm.allTechNodes)
        {
            if (tech.currentLevel > 0)
            {
                dto.techs.Add(new TechProgressDto
                {
                    techId = tech.id,
                    level = tech.currentLevel
                });
            }
        }

        return dto;
    }

    private void ApplyProgress(ProgressDto dto)
    {
        var gm = GameManager.Instance;
        if (gm == null) return;

        gm.metal.amount = dto.metalAmount;
        gm.wood.amount = dto.woodAmount;
        gm.essence.amount = dto.essenceAmount;

        gm.metal.totalEarned = dto.metalTotalEarned;
        gm.wood.totalEarned = dto.woodTotalEarned;
        gm.essence.totalEarned = dto.essenceTotalEarned;

        gm.metal.currentStage = dto.metalStage;
        gm.wood.currentStage = dto.woodStage;
        gm.essence.currentStage = dto.essenceStage;

        gm.metal.baseProductionPerSecond = dto.metalBaseProduction;
        gm.wood.baseProductionPerSecond = dto.woodBaseProduction;
        gm.essence.baseProductionPerSecond = dto.essenceBaseProduction;

        gm.metal.productionMultiplier = dto.metalMultiplier;
        gm.wood.productionMultiplier = dto.woodMultiplier;
        gm.essence.productionMultiplier = dto.essenceMultiplier;

        gm.metal.clickPower = dto.metalClickPower;
        gm.wood.clickPower = dto.woodClickPower;
        gm.essence.clickPower = dto.essenceClickPower;

        gm.metal.critChance = dto.metalCritChance;
        gm.wood.critChance = dto.woodCritChance;
        gm.essence.critChance = dto.essenceCritChance;

        gm.metal.critMultiplier = dto.metalCritMultiplier;
        gm.wood.critMultiplier = dto.woodCritMultiplier;
        gm.essence.critMultiplier = dto.essenceCritMultiplier;

        gm.metal.qualityLevel = dto.metalQuality;
        gm.wood.qualityLevel = dto.woodQuality;
        gm.essence.qualityLevel = dto.essenceQuality;

        gm.ascensionCurrency = dto.ascensionCurrency;
        gm.ascensionCount = dto.ascensionCount;

        // Сброс уровней технологий
        foreach (var tech in gm.allTechNodes)
            tech.currentLevel = 0;

        // Применение сохранённых
        var dict = gm.GetTechDict();
        foreach (var t in dto.techs)
        {
            if (dict.TryGetValue(t.techId, out var tech))
                tech.currentLevel = t.level;
        }
    }
}