using EventEase.Models;
using Microsoft.EntityFrameworkCore;

namespace EventEase.Data;

public class EventEaseDbContext(DbContextOptions<EventEaseDbContext> options) : DbContext(options)
{
    public DbSet<EventItem> Events => Set<EventItem>();
    public DbSet<Registration> Registrations => Set<Registration>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<EventItem>()
            .HasMany(item => item.Registrations)
            .WithOne(registration => registration.Event)
            .HasForeignKey(registration => registration.EventId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Registration>()
            .HasIndex(registration => new { registration.EventId, registration.Email })
            .IsUnique();
    }
}
