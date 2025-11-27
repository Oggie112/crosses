public class Game {
    // Game state properties and methods would go here
    public Guid Id { get; set; } = Guid.NewGuid();
    public char[][] Board { get; set; } = new char[][]
    {
        new[] {' ', ' ', ' '},
        new[] {' ', ' ', ' '},
        new[] {' ', ' ', ' '},
    };
    public char PlayerTurn {get; set;} = 'X';
    public char? Winner {get; set;} = null;
    public bool IsDraw() => TurnNumber >= 9;

    public int TurnNumber {get; set;} = 0;
    public readonly (int row, int col)[][] Win =
    {
            new[] { (0,0), (0,1), (0,2) },
    new[] { (1,0), (1,1), (1,2) },
    new[] { (2,0), (2,1), (2,2) },

    new[] { (0,0), (1,0), (2,0) },
    new[] { (0,1), (1,1), (2,1) },
    new[] { (0,2), (1,2), (2,2) },

    new[] { (0,0), (1,1), (2,2) },
    new[] { (0,2), (1,1), (2,0) },
    };

}