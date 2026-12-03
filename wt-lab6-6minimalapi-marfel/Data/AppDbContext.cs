using Microsoft.EntityFrameworkCore;
using wt_lab7_7postgres_efcore_marfel.Models;

namespace wt_lab7_7postgres_efcore_marfel.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<ProjectTask> Tasks => Set<ProjectTask>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<ProjectTask>().HasData(
            new ProjectTask { Id = 1, Title = "Разработать API", Assignee = "Иван", Priority = "High", IsCompleted = false, CreatedAt = new DateTime(2026, 1, 1) },
            new ProjectTask { Id = 2, Title = "Написать тесты", Assignee = "Анна", Priority = "Medium", IsCompleted = true, CreatedAt = new DateTime(2026, 1, 2) },
            new ProjectTask { Id = 3, Title = "Обновить документацию", Assignee = "Петр", Priority = "Low", IsCompleted = false, CreatedAt = new DateTime(2026, 1, 3) }
        );
    }
}