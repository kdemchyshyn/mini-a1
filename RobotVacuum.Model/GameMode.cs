using RobotVacuumMapStarter;

namespace RobotVacuum.Model;

public enum GameState { InProcess, Victory, Defeat }

public sealed class GameMode
{
    private GameState state;
    private readonly APCounter apCnt = new(2);

    private readonly Robot robot;
    private readonly List<IPet> pets = new();
    private readonly Map map;

    public GameMode(Map map)
    {
        this.map = map;
        robot = new Robot(map.RobotPosition, 20);
        foreach (var spawn in map.Pets)
            pets.Add(spawn.Kind == PetKind.Cat ? new Cat(spawn.Position) : new Dog(spawn.Position));
        state = GameState.InProcess;
    }

    public bool MoveRobot(Direction direction)
    {
        var target = robot.Pos with
        {
            X = robot.Pos.X + (direction.Axis == 0 ? direction.Step : 0),
            Y = robot.Pos.Y + (direction.Axis == 1 ? direction.Step : 0),
        };

        if (!robot.Move(map, target)) return false;

        apCnt.Decrement();
        UpdateGameState();
        return true;
    }

    public bool Clean()
    {
        if (!robot.Clean(map)) return false;

        apCnt.Decrement();
        UpdateGameState();
        return true;
    }

    public bool Wait()
    {
        while (apCnt.AP > 0)
            apCnt.Decrement();
        return true;
    }

    public bool IsRobotTurn() => apCnt.AP > 0;

    public void EnemiesTurn()
    {
        foreach (var pet in pets)
        {
            pet.MakeTurn(robot, map);
            UpdateGameState();
        }

        robot.FinishTurn(map);
        apCnt.Reset();
        UpdateGameState();
    }

    public void RenderInformation()
    {
        if (!Console.IsOutputRedirected) Console.Clear();
        Console.Write(MapText.Render(map));
        Console.WriteLine(MapText.Legend);
        Console.WriteLine();
        Console.WriteLine($"Battery: {robot.Battery}");
        Console.WriteLine($"Actions left this turn: {apCnt.AP}");
        Console.WriteLine($"Dust left: {map.Dust.Count}");
        Console.WriteLine($"State: {state}");
    }

    public GameState UpdateGameState()
    {
        if (state != GameState.InProcess) return state;

        if (map.Dust.Count == 0)
            state = GameState.Victory;
        else if (robot.Battery <= 0)
            state = GameState.Defeat;

        return state;
    }
}
