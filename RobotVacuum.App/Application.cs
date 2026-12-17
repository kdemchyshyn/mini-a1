using RobotVacuum.Model;
using RobotVacuumMapStarter;

namespace RobotVacuum.App;

public sealed class Application
{
    private GameMode? game;

    private readonly Dictionary<string, Direction> dirMapping = new()
    {
        ["up"] = Direction.Up,
        ["down"] = Direction.Down,
        ["left"] = Direction.Left,
        ["right"] = Direction.Right,
    };

    private readonly IGameSaver saver;
    private readonly IGameLoader loader;

    public Application(IGameSaver saver, IGameLoader loader)
    {
        this.saver = saver;
        this.loader = loader;
    }

    public void Run()
    {
        Console.WriteLine("Commands:\n"+
                          " - start [seed]\n"+
                          " - move <up|down|left|right>\n"+
                          " - clean\n"+
                          " - wait\n"+
                          " - save <path>\n"+
                          " - load <path>\n"+
                          " - exit");

        while (true)
        {
            Console.Write("> ");
            var line = Console.ReadLine();
            if (line is null) return;

            var parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0) continue;

            var command = parts[0].ToLowerInvariant();
            if (command == "exit") return;

            if (command == "start")
            {
                Start(parts);
                continue;
            }

            if (command == "load")
            {
                Load(parts);
                continue;
            }

            if (game is null)
            {
                Console.WriteLine("No game running. Use: start [seed]");
                continue;
            }

            if (command == "save")
            {
                Save(parts);
                continue;
            }

            bool? succeeded = command switch
            {
                "move" => Move(parts),
                "clean" => game.Clean(),
                "wait" => game.Wait(),
                _ => null,
            };

            if (succeeded is null)
            {
                Console.WriteLine("Unknown command.");
                continue;
            }

            // A failed action already explained itself; keep that text on screen.
            if (succeeded == false) continue;

            AfterRobotAction();
        }
    }

    private void Start(string[] parts)
    {
        int seed;
        if (parts.Length == 1)
            seed = Environment.TickCount;
        else if (parts.Length != 2 || !int.TryParse(parts[1], out seed))
        {
            Console.WriteLine("Usage: start [seed]");
            return;
        }
        
        game = new GameMode(new MapGenerator().Generate(seed));
        if (!Console.IsOutputRedirected) Console.Clear();
        game.RenderInformation();
    }

    private void Save(string[] parts)
    {
        if (parts.Length != 2)
        {
            Console.WriteLine("Usage: save <path>");
            return;
        }

        Console.WriteLine(saver.Save(parts[1], game!) ? "Game saved." : "Save failed.");
    }

    private void Load(string[] parts)
    {
        if (parts.Length != 2)
        {
            Console.WriteLine("Usage: load <path>");
            return;
        }

        var loaded = loader.Load(parts[1]);
        if (loaded is null)
        {
            Console.WriteLine("Load failed.");
            return;
        }

        game = loaded;
        if (!Console.IsOutputRedirected) Console.Clear();
        game.RenderInformation();
    }

    private bool? Move(string[] parts)
    {
        if (parts.Length != 2 || !dirMapping.TryGetValue(parts[1].ToLowerInvariant(), out var direction))
        {
            Console.WriteLine("Usage: move <up|down|left|right>");
            return false;
        }

        return game!.MoveRobot(direction);
    }

    private void AfterRobotAction()
    {
        if (!Console.IsOutputRedirected) Console.Clear();
        if (game!.UpdateGameState() == GameState.InProcess && !game.IsRobotTurn())
            game.EnemiesTurn();

        game.RenderInformation();

        var state = game.UpdateGameState();
        if (state == GameState.InProcess) return;

        Console.WriteLine(state == GameState.Victory
            ? "All the dust is gone. You won!"
            : "The battery is dead and dust is left. You lost.");
        game = null;
    }
}
