using GameStore.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Api.Data;

// DbContext: an obj represents a session with the database, can be used to query and save intances
// options: provide GameStoreContext all of details how to conenct to actual db
// DbSet: an obj can be used to query and save instances
public class GameStoreContext(DbContextOptions<GameStoreContext> options)
    : DbContext(options)
{
    public DbSet<Game> Games => Set<Game>();

    public DbSet<Genre> Genres => Set<Genre>();

    // Execute when migrating
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Ensure these data will exist when migration is completed
        modelBuilder.Entity<Genre>().HasData(
            new { Id = 1, Name = "Fighting" },
            new { Id = 2, Name = "Roleplaying" },
            new { Id = 3, Name = "Sports" },
            new { Id = 4, Name = "Racing" },
            new { Id = 5, Name = "Kids and Family" }
        );
    }
}
