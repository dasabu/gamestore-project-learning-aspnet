namespace GameStore.Api.Dtos;

// By default, record is immutable
// => Fit for Dto: transfer data from one point to another without changing
// Also, Reduce boileplate code

public record class GameSummaryDto(
    int Id,
    string Name,
    string Genre,
    decimal Price,
    DateOnly ReleaseDate
);


