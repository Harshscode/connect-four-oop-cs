namespace ConnectFour;

public class ConsoleView
{
    public void DisplayWelcome()
    {
        Console.Clear();
        WriteHeader("CONNECT FOUR");
        Console.WriteLine("Drop four discs in a row to win.");
        Console.WriteLine("Choose a mode:");
        Console.WriteLine("  1. Human vs Human");
        Console.WriteLine("  2. Human vs Computer");
        Console.WriteLine("  3. Exit");
        Console.WriteLine();
    }

    public void DisplayBoard(Board board, string? status = null, int humanWins = 0, int computerOrPlayerTwoWins = 0, int draws = 0)
    {
        Console.Clear();
        WriteHeader("CONNECT FOUR");

        Console.WriteLine($" Scoreboard  |  Left Player Wins: {humanWins}  Right Player Wins: {computerOrPlayerTwoWins}  Draws: {draws}");
        Console.WriteLine();

        if (!string.IsNullOrWhiteSpace(status))
        {
            Console.WriteLine($" {status}");
            Console.WriteLine();
        }

        for (var row = 0; row < Board.Rows; row++)
        {
            Console.Write(" |");
            for (var col = 0; col < Board.Columns; col++)
            {
                Console.Write($" {board.GetCell(row, col)} ");
            }
            Console.WriteLine("|");
        }

        Console.WriteLine(" +---------------------------+");
        Console.WriteLine("   1  2  3  4  5  6  7");
        Console.WriteLine();
    }

    public void ShowPrompt(string message)
    {
        Console.Write(message);
    }

    public void ShowInfo(string message)
    {
        Console.WriteLine(message);
    }

    public void ShowWarning(string message)
    {
        Console.WriteLine($"[!] {message}");
    }

    public void ShowSuccess(string message)
    {
        Console.WriteLine($"[OK] {message}");
    }

    public int ReadMenuChoice()
    {
        while (true)
        {
            ShowPrompt("Choose an option (1-3): ");
            var input = Console.ReadLine();

            if (int.TryParse(input, out var choice) && choice is >= 1 and <= 3)
            {
                return choice;
            }

            ShowWarning("Invalid menu choice.");
        }
    }

    public string ReadRequiredText(string prompt, string fallback)
    {
        ShowPrompt(prompt);
        var input = Console.ReadLine();
        return string.IsNullOrWhiteSpace(input) ? fallback : input.Trim();
    }

    public bool AskYesNo(string prompt)
    {
        while (true)
        {
            ShowPrompt($"{prompt} (Y/N): ");
            var input = Console.ReadLine()?.Trim().ToUpperInvariant();

            if (input == "Y") return true;
            if (input == "N") return false;

            ShowWarning("Please enter Y or N.");
        }
    }

    public void Pause(string message = "Press Enter to continue...")
    {
        ShowPrompt(message);
        Console.ReadLine();
    }

    private static void WriteHeader(string title)
    {
        Console.WriteLine("====================================");
        Console.WriteLine($" {title}");
        Console.WriteLine("====================================");
        Console.WriteLine();
    }
}
