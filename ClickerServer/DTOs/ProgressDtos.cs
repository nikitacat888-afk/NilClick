using System.Collections.Generic;

namespace ClickerServer.DTOs
{
    public class ProgressDto
    {
        public double MetalAmount { get; set; }
        public double WoodAmount { get; set; }
        public double EssenceAmount { get; set; }

        public double MetalTotalEarned { get; set; }
        public double WoodTotalEarned { get; set; }
        public double EssenceTotalEarned { get; set; }

        public int MetalStage { get; set; }
        public int WoodStage { get; set; }
        public int EssenceStage { get; set; }

        public double MetalBaseProduction { get; set; }
        public double WoodBaseProduction { get; set; }
        public double EssenceBaseProduction { get; set; }

        public double MetalMultiplier { get; set; } = 1;
        public double WoodMultiplier { get; set; } = 1;
        public double EssenceMultiplier { get; set; } = 1;

        public double MetalClickPower { get; set; } = 1;
        public double WoodClickPower { get; set; } = 1;
        public double EssenceClickPower { get; set; } = 1;

        public float MetalCritChance { get; set; } = 0.05f;
        public float WoodCritChance { get; set; } = 0.05f;
        public float EssenceCritChance { get; set; } = 0.05f;

        public float MetalCritMultiplier { get; set; } = 3f;
        public float WoodCritMultiplier { get; set; } = 3f;
        public float EssenceCritMultiplier { get; set; } = 3f;

        public int MetalQuality { get; set; }
        public int WoodQuality { get; set; }
        public int EssenceQuality { get; set; }

        public double AscensionCurrency { get; set; }
        public int AscensionCount { get; set; }

        public List<TechProgressDto> Techs { get; set; } = new();
        public long LastUpdatedUnix { get; set; }
    }

    public class TechProgressDto
    {
        public string TechId { get; set; } = string.Empty;
        public int Level { get; set; }
    }
}