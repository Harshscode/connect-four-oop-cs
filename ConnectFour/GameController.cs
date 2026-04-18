namespace ConnectFour;

public class GameController
{
    private readonly ConsoleView _view;

    public GameController(ConsoleView view)
    {
        _view = view;
    }

    public void Start()
    {
        var keepRunning = true;

        while (keepRunning)
        {
            _view.DisplayWelcome();
            var choice = _view.ReadMenuChoice();

            switch (choice)
            {
                case 1:
                    RunSession(isHumanVsComputer: false);
                    break;
                case 2:
                    RunSession(isHumanVsComputer: true);
                    break;
                case 3:
                    keepRunning = false;
                    break;
            }
        }

        _view.ShowSuccess("Thanks for playing Connect Four!");
    }

    private void RunSession(bool isHumanVsComputer)
    {
        var players = isHumanVsComputer ? CreateHumanVsComputerPlayers() : CreateHumanVsHumanPlayers();
        var leftPlayerWins = 0;
        var rightPlayerWins = 0;
        var draws = 0;
        var keepPlaying = true;

        while (keepPlaying)
        {
            var board = new Board();
            var currentPlayer = players.First;
            var otherPlayer = players.Second;
            string status = $"{currentPlayer.Name} ({currentPlayer.Symbol}) starts.";
            var gameFinished = false;

            while (!gameFinished)
            {
                _view.DisplayBoard(board, status, leftPlayerWins, rightPlayerWins, draws);

                try
                {
                    var selectedColumn = currentPlayer.GetMove(board, _view);
                    board.TryDropDisc(selectedColumn, currentPlayer.Symbol, out _);
                }
                catch (OperationCanceledException ex)
                {
                    _view.DisplayBoard(board, ex.Message, leftPlayerWins, rightPlayerWins, draws);
                    _view.ShowWarning("Returning to the main menu.");
                    _view.Pause();
                    return;
                }

                if (board.CheckWin(currentPlayer.Symbol))
                {
                    if (ReferenceEquals(currentPlayer, players.First))
                    {
                        leftPlayerWins++;
                    }
                    else
                    {
                        rightPlayerWins++;
                    }

                    _view.DisplayBoard(board, $"{currentPlayer.Name} ({currentPlayer.Symbol}) connects four and wins!", leftPlayerWins, rightPlayerWins, draws);
                    _view.ShowSuccess($"Winner: {currentPlayer.Name} with symbol {currentPlayer.Symbol}");
                    gameFinished = true;
                }
                else if (board.IsFull())
                {
                    draws++;
                    _view.DisplayBoard(board, "The board is full. This match is a draw.", leftPlayerWins, rightPlayerWins, draws);
                    _view.ShowInfo("No more valid moves remain.");
                    gameFinished = true;
                }
                else
                {
                    (currentPlayer, otherPlayer) = (otherPlayer, currentPlayer);
                    status = $"Next turn: {currentPlayer.Name} ({currentPlayer.Symbol})";
                }
            }

            keepPlaying = _view.AskYesNo("Play another round in this mode?");
        }
    }

    private (Player First, Player Second) CreateHumanVsHumanPlayers()
    {
        var playerOneName = _view.ReadRequiredText("Enter Player 1 name (X): ", "Player 1");
        var playerTwoName = _view.ReadRequiredText("Enter Player 2 name (O): ", "Player 2");

        return (new HumanPlayer(playerOneName, 'X'), new HumanPlayer(playerTwoName, 'O'));
    }

    private (Player First, Player Second) CreateHumanVsComputerPlayers()
    {
        var humanName = _view.ReadRequiredText("Enter your name (X): ", "Player");
        return (new HumanPlayer(humanName, 'X'), new ComputerPlayer("Computer", 'O'));
    }
}
