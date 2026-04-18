using ConnectFour;
using Xunit;

namespace ConnectFour.Tests;

public class BoardTests
{
    [Fact]
    public void TryDropDisc_ShouldPlaceDiscInLowestAvailableRow()
    {
        var board = new Board();

        var success = board.TryDropDisc(0, 'X', out var row);

        Assert.True(success);
        Assert.Equal(5, row);
        Assert.Equal('X', board.GetCell(5, 0));
    }

    [Fact]
    public void TryDropDisc_ShouldReturnFalse_WhenColumnIsFull()
    {
        var board = new Board();

        for (var i = 0; i < Board.Rows; i++)
        {
            board.TryDropDisc(0, 'X', out _);
        }

        var success = board.TryDropDisc(0, 'O', out _);

        Assert.False(success);
    }

    [Fact]
    public void UndoDropDisc_ShouldRemoveTopMostDiscInAColumn()
    {
        var board = new Board();
        board.TryDropDisc(0, 'X', out _);
        board.TryDropDisc(0, 'O', out _);

        var undone = board.UndoDropDisc(0);

        Assert.True(undone);
        Assert.Equal(Board.EmptyCell, board.GetCell(4, 0));
        Assert.Equal('X', board.GetCell(5, 0));
    }

    [Fact]
    public void CheckWin_ShouldDetectHorizontalWin()
    {
        var board = new Board();

        for (var column = 0; column < 4; column++)
        {
            board.TryDropDisc(column, 'X', out _);
        }

        Assert.True(board.CheckWin('X'));
    }

    [Fact]
    public void CheckWin_ShouldDetectVerticalWin()
    {
        var board = new Board();

        for (var i = 0; i < 4; i++)
        {
            board.TryDropDisc(0, 'X', out _);
        }

        Assert.True(board.CheckWin('X'));
    }

    [Fact]
    public void CheckWin_ShouldDetectDiagonalWin()
    {
        var board = new Board();

        board.TryDropDisc(0, 'X', out _);

        board.TryDropDisc(1, 'O', out _);
        board.TryDropDisc(1, 'X', out _);

        board.TryDropDisc(2, 'O', out _);
        board.TryDropDisc(2, 'O', out _);
        board.TryDropDisc(2, 'X', out _);

        board.TryDropDisc(3, 'O', out _);
        board.TryDropDisc(3, 'O', out _);
        board.TryDropDisc(3, 'O', out _);
        board.TryDropDisc(3, 'X', out _);

        Assert.True(board.CheckWin('X'));
    }

    [Fact]
    public void IsWinningMove_ShouldReturnTrue_ForImmediateWinningColumn()
    {
        var board = new Board();
        board.TryDropDisc(0, 'X', out _);
        board.TryDropDisc(1, 'X', out _);
        board.TryDropDisc(2, 'X', out _);

        Assert.True(board.IsWinningMove(3, 'X'));
    }

    [Fact]
    public void IsFull_ShouldReturnTrue_WhenBoardHasNoSpaces()
    {
        var board = new Board();
        var symbols = new[] { 'X', 'O' };
        var index = 0;

        for (var column = 0; column < Board.Columns; column++)
        {
            for (var row = 0; row < Board.Rows; row++)
            {
                board.TryDropDisc(column, symbols[index % 2], out _);
                index++;
            }
        }

        Assert.True(board.IsFull());
    }
}
