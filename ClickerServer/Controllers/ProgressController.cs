using ClickerServer.Data;
using ClickerServer.DTOs;
using ClickerServer.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Security.Claims;
using System.Threading.Tasks;

namespace ClickerServer.Controllers
{
    [ApiController]
    [Route("api/progress")]
    [Authorize]
    public class ProgressController : ControllerBase
    {
        private readonly AppDbContext _db;

        public ProgressController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<ActionResult<ProgressDto>> GetProgress()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var progress = await _db.PlayerProgresses
                .Include(p => p.Techs)
                .FirstOrDefaultAsync(p => p.UserId == userId);

            if (progress == null)
            {
                // Создаём пустой прогресс при первом запросе
                progress = new PlayerProgress { UserId = userId };
                _db.PlayerProgresses.Add(progress);
                await _db.SaveChangesAsync();
            }

            return Ok(MapToDto(progress));
        }

        [HttpPut]
        public async Task<IActionResult> SaveProgress([FromBody] ProgressDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var progress = await _db.PlayerProgresses
                .Include(p => p.Techs)
                .FirstOrDefaultAsync(p => p.UserId == userId);

            if (progress == null)
            {
                progress = new PlayerProgress { UserId = userId };
                _db.PlayerProgresses.Add(progress);
            }

            // Обновляем основные поля
            progress.MetalAmount = dto.MetalAmount;
            progress.WoodAmount = dto.WoodAmount;
            progress.EssenceAmount = dto.EssenceAmount;

            progress.MetalTotalEarned = dto.MetalTotalEarned;
            progress.WoodTotalEarned = dto.WoodTotalEarned;
            progress.EssenceTotalEarned = dto.EssenceTotalEarned;

            progress.MetalStage = dto.MetalStage;
            progress.WoodStage = dto.WoodStage;
            progress.EssenceStage = dto.EssenceStage;

            progress.MetalBaseProduction = dto.MetalBaseProduction;
            progress.WoodBaseProduction = dto.WoodBaseProduction;
            progress.EssenceBaseProduction = dto.EssenceBaseProduction;

            progress.MetalMultiplier = dto.MetalMultiplier;
            progress.WoodMultiplier = dto.WoodMultiplier;
            progress.EssenceMultiplier = dto.EssenceMultiplier;

            progress.MetalClickPower = dto.MetalClickPower;
            progress.WoodClickPower = dto.WoodClickPower;
            progress.EssenceClickPower = dto.EssenceClickPower;

            progress.MetalCritChance = dto.MetalCritChance;
            progress.WoodCritChance = dto.WoodCritChance;
            progress.EssenceCritChance = dto.EssenceCritChance;

            progress.MetalCritMultiplier = dto.MetalCritMultiplier;
            progress.WoodCritMultiplier = dto.WoodCritMultiplier;
            progress.EssenceCritMultiplier = dto.EssenceCritMultiplier;

            progress.MetalQuality = dto.MetalQuality;
            progress.WoodQuality = dto.WoodQuality;
            progress.EssenceQuality = dto.EssenceQuality;

            progress.AscensionCurrency = dto.AscensionCurrency;
            progress.AscensionCount = dto.AscensionCount;
            progress.LastUpdatedUnix = dto.LastUpdatedUnix > 0
                ? dto.LastUpdatedUnix
                : DateTimeOffset.UtcNow.ToUnixTimeSeconds();

            // Обновляем технологии
            _db.TechProgresses.RemoveRange(progress.Techs);
            progress.Techs.Clear();

            foreach (var techDto in dto.Techs)
            {
                progress.Techs.Add(new TechProgress
                {
                    TechId = techDto.TechId,
                    Level = techDto.Level
                });
            }

            await _db.SaveChangesAsync();

            return Ok(new { message = "Прогресс сохранён" });
        }

        private static ProgressDto MapToDto(PlayerProgress p)
        {
            return new ProgressDto
            {
                MetalAmount = p.MetalAmount,
                WoodAmount = p.WoodAmount,
                EssenceAmount = p.EssenceAmount,

                MetalTotalEarned = p.MetalTotalEarned,
                WoodTotalEarned = p.WoodTotalEarned,
                EssenceTotalEarned = p.EssenceTotalEarned,

                MetalStage = p.MetalStage,
                WoodStage = p.WoodStage,
                EssenceStage = p.EssenceStage,

                MetalBaseProduction = p.MetalBaseProduction,
                WoodBaseProduction = p.WoodBaseProduction,
                EssenceBaseProduction = p.EssenceBaseProduction,

                MetalMultiplier = p.MetalMultiplier,
                WoodMultiplier = p.WoodMultiplier,
                EssenceMultiplier = p.EssenceMultiplier,

                MetalClickPower = p.MetalClickPower,
                WoodClickPower = p.WoodClickPower,
                EssenceClickPower = p.EssenceClickPower,

                MetalCritChance = p.MetalCritChance,
                WoodCritChance = p.WoodCritChance,
                EssenceCritChance = p.EssenceCritChance,

                MetalCritMultiplier = p.MetalCritMultiplier,
                WoodCritMultiplier = p.WoodCritMultiplier,
                EssenceCritMultiplier = p.EssenceCritMultiplier,

                MetalQuality = p.MetalQuality,
                WoodQuality = p.WoodQuality,
                EssenceQuality = p.EssenceQuality,

                AscensionCurrency = p.AscensionCurrency,
                AscensionCount = p.AscensionCount,

                LastUpdatedUnix = p.LastUpdatedUnix,

                Techs = p.Techs.Select(t => new TechProgressDto
                {
                    TechId = t.TechId,
                    Level = t.Level
                }).ToList()
            };
        }
    }
}