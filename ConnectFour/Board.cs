namespace ConnectFour;

public class Board
{
    public const int Rows = 6;
    public const int Columns = 7;
    public const char EmptyCell = '.';

    private readonly char[,] _grid;

    public Board()
    {
        _grid = new char[Rows, Columns];
        Reset();
    }

    public char[,] GetGridCopy()
    {
        var copy = new char[Rows, Columns];
        Array.Copy(_grid, copy, _grid.Length);
        return copy;
    }

    public char GetCell(int row, int column)
    {
        ValidatePosition(row, column);
        return _grid[row, column];
    }

    public void Reset()
    {
        for (var row = 0; row < Rows; row++)
        {
            for (var col = 0; col < Columns; col++)
            {
                _grid[row, col] = EmptyCell;
            }
        }
    }

    public bool IsColumnFull(int column)
    {
        ValidateColumn(column);
        return _grid[0, column] != EmptyCell;
    }

    public bool IsFull()
    {
        for (var col = 0; col < Columns; col++)
        {
            if (!IsColumnFull(col))
            {
                return false;
            }
        }

        return true;
    }

    public bool TryDropDisc(int column, char symbol, out int placedRow)
    {
        ValidateColumn(column);
        ValidateSymbol(symbol);
        placedRow = -1;

        for (var row = Rows - 1; row >= 0; row--)
        {
            if (_grid[row, column] == EmptyCell)
            {
                _grid[row, column] = symbol;
                placedRow = row;
                return true;
            }
        }

        return false;
    }

    public bool UndoDropDisc(int column)
    {
        ValidateColumn(column);

        for (var row = 0; row < Rows; row++)
        {
            if (_grid[row, column] != EmptyCell)
            {
                _grid[row, column] = EmptyCell;
                return true;
            }
        }

        return false;
    }

    public bool CheckWin(char symbol)
    {
        ValidateSymbol(symbol);

        for (var row = 0; row < Rows; row++)
        {
            for (var col = 0; col < Columns; col++)
            {
                if (_grid[row, col] != symbol)
                {
                    continue;
                }

                if (HasLineOfFour(row, col, 0, 1, symbol) ||
                    HasLineOfFour(row, col, 1, 0, symbol) ||
                    HasLineOfFour(row, col, 1, 1, symbol) ||
                    HasLineOfFour(row, col, -1, 1, symbol))
                {
                    return true;
                }
            }
        }

        return false;
    }

    public bool IsWinningMove(int column, char symbol)
    {
        if (IsColumnFull(column))
        {
            return false;
        }

        TryDropDisc(column, symbol, out _);
        var isWin = CheckWin(symbol);
        UndoDropDisc(column);
        return isWin;
    }

    public IReadOnlyList<int> GetAvailableColumns()
    {
        var available = new List<int>();

        for (var col = 0; col < Columns; col++)
        {
            if (!IsColumnFull(col))
            {
                available.Add(col);
            }
        }

        return available;
    }

    public int CountCenterControl(char symbol)
    {
        ValidateSymbol(symbol);
        var count = 0;
        var centerColumn = Columns / 2;

        for (var row = 0; row < Rows; row++)
        {
            if (_grid[row, centerColumn] == symbol)
            {
                count++;
            }
        }

        return count;
    }

    private bool HasLineOfFour(int startRow, int startCol, int rowDelta, int colDelta, char symbol)
    {
        for (var i = 1; i < 4; i++)
        {
            var row = startRow + (rowDelta * i);
            var col = startCol + (colDelta * i);

            if (row < 0 || row >= Rows || col < 0 || col >= Columns)
            {
                return false;
            }

            if (_grid[row, col] != symbol)
            {
                return false;
            }
        }

        return true;
    }

    private static void ValidateColumn(int column)
    {
        if (column < 0 || column >= Columns)
        {
            throw new ArgumentOutOfRangeException(nameof(column), $"Column must be between 0 and {Columns - 1}.");
        }
    }

    private static void ValidatePosition(int row, int column)
    {
        if (row < 0 || row >= Rows)
        {
            throw new ArgumentOutOfRangeException(nameof(row));
        }

        if (column < 0 || column >= Columns)
        {
            throw new ArgumentOutOfRangeException(nameof(column));
        }
    }

    private static void ValidateSymbol(char symbol)
    {
        if (symbol == EmptyCell)
        {
            throw new ArgumentException("A player symbol cannot be the empty cell token.", nameof(symbol));
        }
    }
}
