using System.Collections.Concurrent;

public class InMemoryGameRepository : IGameRepository {

    private readonly ConcurrentDictionary<Guid, Game> _games = new();

    public Game GetGame(Guid Id)
    {
        if(_games.TryGetValue(Id, out var game))
        {
            return game;
        }
        throw new KeyNotFoundException($"Game with key {Id} not found");
    } 

    public void SaveGame(Game game) {
        if (game == null)
        {
            throw new ArgumentNullException(nameof(game));
        }
        _games[game.Id] = game;
    }

    public Game CreateGame(Game game) {
        Console.WriteLine("Creating game");
        if (game == null)
        {
            throw new ArgumentNullException(nameof(game));
        };
        _games[game.Id] = game;
        return game;
    }
}