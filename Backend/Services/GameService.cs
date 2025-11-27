// Handles game rules, move validation, win/draw logic
public class GameService
{

    private readonly IGameRepository _repo;

    public GameService(IGameRepository repo)
    {
        _repo = repo;
    }

    public Game NewGame()
    {
        var newGame = new Game();
        _repo.CreateGame(newGame);
        return newGame;
    }

    public bool CheckWinner(Game game, Move move)
    {
        var player = move.Player;
        var board = game.Board;
        
        foreach (var line in game.Win)
        {
            bool winner = true;
            foreach (var cell in line)
            {
                if (board[cell.row][cell.col] != player)
                {
                    winner = false;
                    break;
                }
            }
            if (winner)
            return winner;
        }
        return false;
}

    public Game MakeMove(Guid id, Move move)
    {
        var currentGame = _repo.GetGame(id);

        var row = move.Row;
        var col = move.Col;

        if (currentGame.PlayerTurn != move.Player)
        {
            throw new InvalidOperationException("Wrong Player's Turn!");
        }
        else if (currentGame.Board[row][col] != ' ')
        {
            throw new InvalidOperationException("Tile already occupied");
        }
        else
        {
            currentGame.TurnNumber++;
            currentGame.Board[row][col] = move.Player;
            if (CheckWinner(currentGame, move))
            {
                currentGame.Winner = move.Player;
            } else if(currentGame.IsDraw())
            {
                currentGame.Winner = 'D';
            }
            if (currentGame.PlayerTurn == 'X')
            {
                currentGame.PlayerTurn = 'O';
            } else
            {
                currentGame.PlayerTurn = 'X';
            }
            }
            return currentGame;
        }
    }
