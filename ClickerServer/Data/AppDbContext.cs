using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ClickerServer.Models;

namespace ClickerServer.Data;

public class AppDbContext : IdentityDbContext<ApplicationUser>
{
	public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

	public DbSet<PlayerProgress> PlayerProgresses { get; set; }
	public DbSet<TechProgress> TechProgresses { get; set; }

	protected override void OnModelCreating(ModelBuilder builder)
	{
		base.OnModelCreating(builder);

		builder.Entity<PlayerProgress>()
			.HasOne(p => p.User)
			.WithMany()
			.HasForeignKey(p => p.UserId)
			.OnDelete(DeleteBehavior.Cascade);

		builder.Entity<TechProgress>()
			.HasOne(t => t.PlayerProgress)
			.WithMany(p => p.Techs)
			.HasForeignKey(t => t.PlayerProgressId)
			.OnDelete(DeleteBehavior.Cascade);
	}
}