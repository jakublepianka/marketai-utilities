using Microsoft.EntityFrameworkCore;

namespace MarketAIUtilities.Console;

public class AiMessage
{
    public Guid Id { get; set; }
    public required string Message { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class Log
{
    public Guid Id { get; set; }
    public required string Message { get; set; }
}

public class WorkerDbContext : DbContext
{
    public WorkerDbContext(DbContextOptions<WorkerDbContext> options)
    : base(options)
    {
    }

    public DbSet<Log> Logs { get; set; }
    public DbSet<AiMessage> AiMessages { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Log>(entityTypeBuilder =>
        {
            entityTypeBuilder.HasKey(e => e.Id);
            entityTypeBuilder.Property(e => e.Message).HasMaxLength(1024).IsUnicode();
        });

        modelBuilder.Entity<AiMessage>(e =>
        {
            e.HasKey(x => x.Id);

            e.Property(x => x.Message)
             .HasMaxLength(8000)
             .IsUnicode()
             .IsRequired();

            e.Property(x => x.CreatedAt)
             .HasDefaultValueSql("CURRENT_TIMESTAMP");
        });
    }
}

