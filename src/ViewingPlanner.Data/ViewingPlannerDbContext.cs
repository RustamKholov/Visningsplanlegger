using Microsoft.EntityFrameworkCore;
using ViewingPlanner.Domain.Entities;
using ViewingPlanner.Domain.Enums;

namespace ViewingPlanner.Data;

public class ViewingPlannerDbContext : DbContext
{
    public ViewingPlannerDbContext(DbContextOptions<ViewingPlannerDbContext> options) : base(options)
    {
    }

    public DbSet<Property> Properties { get; set; }
    public DbSet<Viewing> Viewings { get; set; }
    public DbSet<Attendee> Attendees { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);


        modelBuilder.Entity<Property>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Address).IsRequired().HasMaxLength(500);
            entity.Property(e => e.AgentName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Notes).HasMaxLength(1000);
            entity.Property(e => e.CreatedAt).IsRequired();

            entity.HasMany(e => e.Viewings)
                  .WithOne(e => e.Property)
                  .HasForeignKey(e => e.PropertyId)
                  .OnDelete(DeleteBehavior.Cascade);
        });


        modelBuilder.Entity<Viewing>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.PropertyId).IsRequired();
            entity.Property(e => e.StartUtc).IsRequired();
            entity.Property(e => e.Capacity).IsRequired();
            entity.Property(e => e.Status)
                  .IsRequired()
                  .HasConversion<int>();
            entity.Property(e => e.Notes).HasMaxLength(1000);
            entity.Property(e => e.PublicSlug).IsRequired().HasMaxLength(50);
            entity.Property(e => e.CreatedAt).IsRequired();

            entity.HasIndex(e => e.PublicSlug).IsUnique();

            entity.HasMany(e => e.Attendees)
                  .WithOne(e => e.Viewing)
                  .HasForeignKey(e => e.ViewingId)
                  .OnDelete(DeleteBehavior.Cascade);
        });


        modelBuilder.Entity<Attendee>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.ViewingId).IsRequired();
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(250);
            entity.Property(e => e.Phone).IsRequired().HasMaxLength(20);
            entity.Property(e => e.RegisteredAt).IsRequired();
            entity.Property(e => e.CheckedIn).IsRequired();
            entity.Property(e => e.CheckedInAt);


            entity.HasIndex(e => new { e.ViewingId, e.Email }).IsUnique();
        });

    }


}
