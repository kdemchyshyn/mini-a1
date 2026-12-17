using RobotVacuumMapStarter;

namespace RobotVacuum.Model;

public enum GameState { InProcess, Victory, Defeat }

public sealed class GameMode
{
    private GameState state;
    private readonly APCounter apCnt;
    private readonly TurnCounter turnCnt;

    private readonly Robot robot;
    private readonly List<IPet> pets = new();
    private readonly Map map;

    public GameMode(Map map)
    {
        apCnt =  new APCounter(2);
        turnCnt = new TurnCounter(1);
        this.map = map;
        robot = new Robot(map.RobotPosition, 20);
        foreach (var spawn in map.Pets)
            pets.Add(spawn.Kind == PetKind.Cat ? new Cat(spawn.Position, (this.map.Seed ?? 0)) : new Dog(spawn.Position));
        state = GameState.InProcess;
    }

    internal GameMode(GameState state, int ap, int apMax, int turn, Map map, int battery, int maxBattery)
        : this(map)
    {
        this.state = state;

        apCnt = new APCounter(apMax);
        while (apCnt.Value > ap) apCnt.Decrement();

        turnCnt = new TurnCounter(turn);

        robot = new Robot(map.RobotPosition, maxBattery);
        robot.ReceiveDamage(maxBattery - battery);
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
        while (apCnt.Value > 0)
            apCnt.Decrement();
        return true;
    }

    public bool IsRobotTurn() => apCnt.Value > 0;

    public void EnemiesTurn()
    {
        foreach (var pet in pets)
        {
            pet.MakeTurn(robot, map);
            UpdateGameState();
        }

        robot.FinishTurn(map);
        UpdateGameState();
        apCnt.Reset();
        turnCnt.Increment();
    }

    public void RenderInformation()
    {
        Console.Write(MapText.Render(map));
        Console.WriteLine(MapText.Legend);
        Console.WriteLine();
        Console.WriteLine($"Turn: {turnCnt.Value}   " +
                          $"Battery: {robot.Battery}/{robot.MaxBattery}   " +
                          $"AP: {apCnt.Value}/{apCnt.MaxValue}   " +
                          $"Dust left:{map.Dust.Count}   " +
                          $"Seed: {map.Seed}");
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

    public GameSnapshot Save()
    {
        var mapSnapshot = new MapSnapshot(map.Seed ?? 0, map.RobotPosition, map.Pets.ToList(), map.Dust.ToList());
        return new GameSnapshot(state, turnCnt.Value, apCnt.Value, apCnt.MaxValue,
            robot.Battery, robot.MaxBattery, mapSnapshot);
    }
}
