public interface IGameRepository
{
    Game GetGame(Guid id);
    void SaveGame(Game game);
    Game CreateGame(Game game);
} 