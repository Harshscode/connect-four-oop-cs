namespace ConnectFour;

public sealed class ComputerPlayer : Player
{
    private readonly Random _random;
    private readonly int _searchDepth;

    public ComputerPlayer(string name, char symbol, int searchDepth = 5, Random? random = null) : base(name, symbol)
    {
        _searchDepth = Math.Max(1, searchDepth);
        _random = random ?? new Random();
    }

    public override int GetMove(Board board, ConsoleView view)
    {
        var availableColumns = board.GetAvailableColumns();
        if (availableColumns.Count == 0)
        {
            throw new InvalidOperationException("No valid moves remain.");
        }

        var opponentSymbol = Symbol == 'X' ? 'O' : 'X';

        foreach (var column in OrderByPriority(availableColumns))
        {
            if (board.IsWinningMove(column, Symbol))
            {
                AnnounceMove(view, column, "winning move");
                return column;
            }
        }

        foreach (var column in OrderByPriority(availableColumns))
        {
            if (board.IsWinningMove(column, opponentSymbol))
            {
                AnnounceMove(view, column, "blocking move");
                return column;
            }
        }

        var bestScore = int.MinValue;
        var bestMoves = new List<int>();

        foreach (var column in OrderByPriority(availableColumns))
        {
            board.TryDropDisc(column, Symbol, out _);
            var score = Minimax(board, _searchDepth - 1, false, Symbol, opponentSymbol, int.MinValue, int.MaxValue);
            board.UndoDropDisc(column);

            if (score > bestScore)
            {
                bestScore = score;
                bestMoves.Clear();
                bestMoves.Add(column);
            }
            else if (score == bestScore)
            {
                bestMoves.Add(column);
            }
        }

        var chosenColumn = bestMoves[_random.Next(bestMoves.Count)];
        AnnounceMove(view, chosenColumn, "strategic move");
        return chosenColumn;
    }

    private void AnnounceMove(ConsoleView view, int column, string reason)
    {
        view.ShowInfo($"{Name} ({Symbol}) chooses column {column + 1} [{reason}].");
    }

    private int Minimax(Board board, int depth, bool maximizing, char aiSymbol, char opponentSymbol, int alpha, int beta)
    {
        if (board.CheckWin(aiSymbol))
        {
            return 1_000_000 + depth;
        }

        if (board.CheckWin(opponentSymbol))
        {
            return -1_000_000 - depth;
        }

        var availableColumns = board.GetAvailableColumns();
        if (depth == 0 || availableColumns.Count == 0)
        {
            return EvaluateBoard(board, aiSymbol, opponentSymbol);
        }

        if (maximizing)
        {
            var maxEval = int.MinValue;
            foreach (var column in OrderByPriority(availableColumns))
            {
                board.TryDropDisc(column, aiSymbol, out _);
                var eval = Minimax(board, depth - 1, false, aiSymbol, opponentSymbol, alpha, beta);
                board.UndoDropDisc(column);
                maxEval = Math.Max(maxEval, eval);
                alpha = Math.Max(alpha, eval);
                if (beta <= alpha)
                {
                    break;
                }
            }
            return maxEval;
        }

        var minEval = int.MaxValue;
        foreach (var column in OrderByPriority(availableColumns))
        {
            board.TryDropDisc(column, opponentSymbol, out _);
            var eval = Minimax(board, depth - 1, true, aiSymbol, opponentSymbol, alpha, beta);
            board.UndoDropDisc(column);
            minEval = Math.Min(minEval, eval);
            beta = Math.Min(beta, eval);
            if (beta <= alpha)
            {
                break;
            }
        }
        return minEval;
    }

    private static int EvaluateBoard(Board board, char aiSymbol, char opponentSymbol)
    {
        var score = 0;
        score += board.CountCenterControl(aiSymbol) * 6;
        score -= board.CountCenterControl(opponentSymbol) * 6;

        var grid = board.GetGridCopy();

        for (var row = 0; row < Board.Rows; row++)
        {
            for (var col = 0; col < Board.Columns - 3; col++)
            {
                score += EvaluateWindow(grid[row, col], grid[row, col + 1], grid[row, col + 2], grid[row, col + 3], aiSymbol, opponentSymbol);
            }
        }

        for (var row = 0; row < Board.Rows - 3; row++)
        {
            for (var col = 0; col < Board.Columns; col++)
            {
                score += EvaluateWindow(grid[row, col], grid[row + 1, col], grid[row + 2, col], grid[row + 3, col], aiSymbol, opponentSymbol);
            }
        }

        for (var row = 0; row < Board.Rows - 3; row++)
        {
            for (var col = 0; col < Board.Columns - 3; col++)
            {
                score += EvaluateWindow(grid[row, col], grid[row + 1, col + 1], grid[row + 2, col + 2], grid[row + 3, col + 3], aiSymbol, opponentSymbol);
            }
        }

        for (var row = 3; row < Board.Rows; row++)
        {
            for (var col = 0; col < Board.Columns - 3; col++)
            {
                score += EvaluateWindow(grid[row, col], grid[row - 1, col + 1], grid[row - 2, col + 2], grid[row - 3, col + 3], aiSymbol, opponentSymbol);
            }
        }

        return score;
    }

    private static int EvaluateWindow(char a, char b, char c, char d, char aiSymbol, char opponentSymbol)
    {
        var window = new[] { a, b, c, d };
        var aiCount = window.Count(x => x == aiSymbol);
        var opponentCount = window.Count(x => x == opponentSymbol);
        var emptyCount = window.Count(x => x == Board.EmptyCell);

        if (aiCount == 4) return 100000;
        if (opponentCount == 4) return -100000;
        if (aiCount == 3 && emptyCount == 1) return 120;
        if (aiCount == 2 && emptyCount == 2) return 12;
        if (opponentCount == 3 && emptyCount == 1) return -140;
        if (opponentCount == 2 && emptyCount == 2) return -14;
        return 0;
    }

    private static IEnumerable<int> OrderByPriority(IEnumerable<int> columns)
    {
        return columns.OrderBy(c => Math.Abs((Board.Columns / 2) - c));
    }
}
