namespace ConnectFour;

public sealed class HumanPlayer : Player
{
    public HumanPlayer(string name, char symbol) : base(name, symbol)
    {
    }

    public override int GetMove(Board board, ConsoleView view)
    {
        while (true)
        {
            view.ShowPrompt($"{Name} ({Symbol}), choose a column (1-{Board.Columns}) or type Q to quit match: ");
            var input = Console.ReadLine()?.Trim();

            if (string.Equals(input, "Q", StringComparison.OrdinalIgnoreCase))
            {
                throw new OperationCanceledException($"{Name} ended the current match.");
            }

            if (!int.TryParse(input, out var columnNumber))
            {
                view.ShowWarning("Invalid input. Please enter a number.");
                continue;
            }

            var zeroBasedColumn = columnNumber - 1;

            if (zeroBasedColumn < 0 || zeroBasedColumn >= Board.Columns)
            {
                view.ShowWarning($"Please choose a number between 1 and {Board.Columns}.");
                continue;
            }

            if (board.IsColumnFull(zeroBasedColumn))
            {
                view.ShowWarning("That column is full. Choose another one.");
                continue;
            }

            return zeroBasedColumn;
        }
    }
}
