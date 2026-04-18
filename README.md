# Connect Four OOP

A classic two-player strategy game implemented in C# using Object-Oriented Programming principles.

## Overview

Connect Four is a two-player connection board game where players take turns dropping colored discs into a seven-column, six-row grid. The first player to connect four discs horizontally, vertically, or diagonally wins!

## Features

- **Two-player mode**: Human vs Human gameplay
- **Single-player mode**: Human vs Computer AI
- **AI opponent**:  algorithm with alpha-beta pruning and configurable search depth
- **Win detection**: Horizontal, vertical, and diagonal win checking
- **Score tracking**: Track wins across multiple rounds
- **Input validation**: Handles invalid inputs gracefully with helpful messages

## Project Structure

```
connect-four-oop-cs/
├── ConnectFour.sln           # Solution file
├── ConnectFour/
│   ├── ConnectFour.csproj    # Main project file (.NET 10)
│   ├── Program.cs            # Entry point
│   ├── Board.cs              # Game board with win detection
│   ├── Player.cs             # Abstract base player class
│   ├── HumanPlayer.cs        # Human player implementation
│   ├── ComputerPlayer.cs     # AI player with  algorithm
│   ├── GameController.cs    # Game logic and state management
│   └── ConsoleView.cs        # UI view layer
└── ConnectFour.Tests/
    ├── ConnectFour.Tests.csproj  # Test project (.NET 8)
    ├── BoardTests.cs             # Unit tests for Board
    └── ComputerPlayerTests.cs    # Unit tests for AI
```

## Requirements

- .NET SDK 8.0 or higher (for running tests)
- .NET SDK 10.0 or higher (for running the game)

## How to Run

### Build and Run the Game

```bash
cd ConnectFour
dotnet run
```

### Run Tests

```bash
dotnet test
```

### Build Without Running

```bash
dotnet build
```

## How to Play

1. **Start the game**: Run `dotnet run` in the ConnectFour directory
2. **Choose a mode**:
   - Press `1` for Human vs Human
   - Press `2` for Human vs Computer
   - Press `3` to exit
3. **Enter player names** when prompted
4. **Make moves**: Enter a column number (1-7) to drop your disc
5. **Win condition**: Connect four discs horizontally, vertically, or diagonally
6. **Play again**: Choose to play another round or return to the main menu

## OOP Principles Applied

- **Encapsulation**: Private fields with public properties and methods
- **Inheritance**: Abstract `Player` base class with `HumanPlayer` and `ComputerPlayer` subclasses
- **Polymorphism**: Different player types implement `GetMove()` differently
- **Single Responsibility**: Each class has a specific purpose (Board, Player, View, Controller)
- **Separation of Concerns**: UI logic separated from game logic

## Game Rules

1. Players take turns dropping discs into the grid
2. Player 1 uses 'X', Player 2/Computer uses 'O'
3. Discs fall to the lowest available position in the chosen column
4. The first player to connect 4 discs in a row wins
5. If the board fills with no winner, the game is a draw

## License

This project is for educational purposes.