namespace GameStore.Api.Entities;

public class Game
{
    public int Id { get; set; }

    public required string Name { get; set; }

    // Associate with gerne id
    public int GenreId { get; set; }

    public Genre? Genre { get; set; }

    public decimal Price { set; get; }

    public DateOnly ReleaseDate { set; get; }

}
