using ConnectFour;
using Xunit;

namespace ConnectFour.Tests;

public class ComputerPlayerTests
{
    [Fact]
    public void GetMove_ShouldChooseWinningMove_WhenAvailable()
    {
        var board = new Board();
        var view = new ConsoleView();
        var computer = new ComputerPlayer("CPU", 'O', random: new Random(0));

        board.TryDropDisc(0, 'O', out _);
        board.TryDropDisc(1, 'O', out _);
        board.TryDropDisc(2, 'O', out _);

        var move = computer.GetMove(board, view);

        Assert.Equal(3, move);
    }

    [Fact]
    public void GetMove_ShouldBlockOpponentWinningMove_WhenNeeded()
    {
        var board = new Board();
        var view = new ConsoleView();
        var computer = new ComputerPlayer("CPU", 'O', random: new Random(0));

        board.TryDropDisc(0, 'X', out _);
        board.TryDropDisc(1, 'X', out _);
        board.TryDropDisc(2, 'X', out _);

        var move = computer.GetMove(board, view);

        Assert.Equal(3, move);
    }

    [Fact]
    public void GetMove_ShouldPreferCenterColumn_OnEmptyBoard()
    {
        var board = new Board();
        var view = new ConsoleView();
        var computer = new ComputerPlayer("CPU", 'O', random: new Random(0));

        var move = computer.GetMove(board, view);

        Assert.Equal(3, move);
    }
}
