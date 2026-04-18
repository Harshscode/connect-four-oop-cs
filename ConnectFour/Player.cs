namespace ConnectFour;

public abstract class Player
{
    protected Player(string name, char symbol)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Player name is required.", nameof(name));
        }

        if (symbol == Board.EmptyCell)
        {
            throw new ArgumentException("Player symbol cannot be the empty board symbol.", nameof(symbol));
        }

        Name = name.Trim();
        Symbol = symbol;
    }

    public string Name { get; }
    public char Symbol { get; }

    public abstract int GetMove(Board board, ConsoleView view);
}
