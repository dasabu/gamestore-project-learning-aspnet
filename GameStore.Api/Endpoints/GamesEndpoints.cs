using GameStore.Api.Data;
using GameStore.Api.Dtos;
using GameStore.Api.Entities;
using GameStore.Api.Mapping;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Api.Endpoints;

public static class GamesEndpoints
{
    const string GET_GAME_ENDPOINT_NAME = "GetGame";

    // private static readonly List<GameSummaryDto> games = [
    //     new (
    //         1,
    //         "Game 1",
    //         "Genre 1",
    //         19.99M,
    //         new DateOnly(1992, 7, 15)
    //     ),
    //     new (
    //         2,
    //         "Game 2",
    //         "Genre 2",
    //         59.99M,
    //         new DateOnly(2010, 9, 30)
    //     ),
    //     new (
    //         3,
    //         "Game 3",
    //         "Genre 3",
    //         79.99M,
    //         new DateOnly(2021, 9, 27)
    //     ),
    // ];

    public static RouteGroupBuilder MapGamesEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("games")
                        .WithParameterValidation();

        // Get all
        group.MapGet("/", async (GameStoreContext dbContext) =>
            await dbContext.Games
                           .Include(game => game.Genre)
                           .Select(game => game.ToGameSummaryDto())
                           .AsNoTracking()
                           .ToListAsync());

        // Get by id
        group.MapGet("/{id}", async (int id, GameStoreContext dbContext) =>
        {
            Game? game = await dbContext.Games.FindAsync(id);

            return game is null ? Results.NotFound() : Results.Ok(game.ToGameDetailsDto());
        })
        .WithName(GET_GAME_ENDPOINT_NAME);

        // Create
        group.MapPost("/", async (CreateGameDto newGame, GameStoreContext dbContext) =>
        {
            Game game = newGame.ToEntity();

            // Add entity to db
            dbContext.Games.Add(game);
            await dbContext.SaveChangesAsync();

            return Results.CreatedAtRoute(
                GET_GAME_ENDPOINT_NAME,
                new { id = game.Id },
                game.ToGameDetailsDto()
            );
        });

        // Update
        group.MapPut("/{id}", async (int id, UpdateGameDto updatedGame, GameStoreContext dbContext) =>
        {
            var existingGame = await dbContext.Games.FindAsync(id);

            if (existingGame is null)
            {
                return Results.NotFound();
            }

            // Locate to current entity inside the DB and replace with the updated game
            dbContext.Entry(existingGame)
                     .CurrentValues
                     .SetValues(updatedGame.ToEntity(id));
            await dbContext.SaveChangesAsync();

            return Results.NoContent();
        });

        // Delete
        group.MapDelete("/{id}", async (int id, GameStoreContext dbContext) =>
        {
            await dbContext.Games
                           .Where(game => game.Id == id)
                           .ExecuteDeleteAsync(); // Batch delete

            return Results.NoContent();
        });

        return group;
    }

    
}
