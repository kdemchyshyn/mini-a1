using RobotVacuumMapStarter;

namespace RobotVacuum.Model;

public sealed class Cat : IPet
{
    private Random random;
    private const double DustChance = 0.3;

    public Position Pos { get; private set; }
    public PetKind Kind => PetKind.Cat;

    public Cat(Position pos, int seed)
    {
        random = new Random(seed);
        Pos = pos;
    }

    public bool MakeTurn(Robot robot, Map map)
    {
        if (map.Seed == null)
        {
            Console.Error.WriteLine($"Cat failed to make a turn: Map has no seed");
            return false;
        }

        var seed = (int)map.Seed;
        var available = Pos.Neighbours()
            .Where(map.IsWalkable)
            .Where(p => p != robot.Pos && map.Pets.All(pet => pet.Position != p))
            .ToArray();
        
        if (available.Length == 0) return false;

        return Move(map, available[random.Next(available.Length)]);
    }

    public bool Move(Map map, Position position)
    {
        var from = Pos;
        var leftDust = LeaveDust(map) && map.ModifyDust(from, add: true);

        if (!map.ChangePetPosition(from, position))
        {
            Console.Error.WriteLine($"Cannot move cat from {from} to {position}.");
            return false;
        }
            
        Pos = position;
        Console.WriteLine($"Cat moved to ({position.X}, {position.Y}) and {(leftDust ? "" : "not ")}left dust.");
        return true;
    }

    private bool LeaveDust(Map map)
    {
        if (map.Seed == null)
        {
            Console.Error.WriteLine($"Cat failed to make a turn: Map has no seed");
            return false;
        }
        
        var seed = (int)map.Seed;
        return random.NextDouble() < DustChance;
    }
}
