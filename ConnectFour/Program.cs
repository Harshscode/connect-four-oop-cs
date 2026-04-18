namespace ConnectFour;

public static class Program
{
    public static void Main(string[] args)
    {
        var game = new GameController(new ConsoleView());
        game.Start();
    }
}
