# Dinosaur  Game: Modular OOP Game Engine
A C# Object-Oriented Programming (OOP) project. This project is a game featuring various entities such as dinosaurs, birds, snakes, asteroids, and more, with power-ups, coins, and obstacles. The game is designed to demonstrate advanced OOP concepts, custom graphics, and interactive gameplay.

## Features
- Multiple player characters (Dinosaur, Bird, Snake, etc.)
- Enemies and obstacles (Asteroid, Bomb, JumpingCactus, TwinCactus, etc.)
- Collectibles (Coin, Diamond, Potion, PowerUps)
- Weapons (Gun, Bomb)
- Time travel and special abilities
- Custom icons and graphics
- Sound effects and music
- Modular and extensible codebase

## Project Structure
- `Program.cs` — Main entry point
- `GameScreen.cs` — Main game logic and rendering
- `StartWindow.cs`, `CustomizeWindow.cs` — UI windows
- Entity classes: `Dinosaur.cs`, `Bird.cs`, `Snake.cs`, `Asteroid.cs`, `Bomb.cs`, `Coin.cs`, `Diamond.cs`, `Earth.cs`, `Enemies.cs`, `JumpingCactus.cs`, `TwinCactus.cs`, `PowerUps.cs`, `Potion.cs`, `Gun.cs`, `TimeTravel.cs`
- `CustomIcons.cs` — Custom icon management
- `DistinctionUnitTest.cs` — Unit tests
- `font/`, `images/`, `sound/` — Assets
- `lib/SplashKit.cs` — SplashKit library for graphics and sound

## Getting Started
### Prerequisites
- [.NET 7.0 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/7.0)
- [SplashKit](https://www.splashkit.io/) (included in `lib/`)

### Build and Run
1. Open a terminal in the project directory.
2. Build the project:
   ```sh
   dotnet build DistinctionTask.csproj
   ```
3. Run the project:
   ```sh
   dotnet run --project DistinctionTask.csproj
   ```

### Running Tests
If unit tests are implemented in `DistinctionUnitTest.cs`, run:
```sh
dotnet test
```

## How to Play
- Use keyboard controls to move your character and interact with the game world.
- Collect coins, diamonds, and power-ups to increase your score and abilities.
- Avoid or defeat enemies and obstacles.
- Explore special features like time travel and customizations.

## Contributing
Pull requests are welcome. For major changes, please open an issue first to discuss what you would like to change.

## License
This project is for educational purposes. See the LICENSE file for details if available.
