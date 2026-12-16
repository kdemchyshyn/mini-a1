using RobotVacuumMapStarter;

namespace RobotVacuum.Model;

public sealed class Dog : IPet
{
    private const int BiteDamage = 3;

    public Position Pos { get; private set; }
    public PetKind Kind => PetKind.Dog;

    public Dog(Position pos) => Pos = pos;

    public bool MakeTurn(Robot robot, Map map)
    {
        var step = StepTowards(robot.Pos);
        var blocked = !map.IsWalkable(step) || step == robot.Pos ||
                      map.Pets.Any(pet => pet.Position == step);

        if (step != Pos && !blocked && !Move(map, step))
            return false;

        if (Pos.Neighbours().Contains(robot.Pos))
            BiteRobot(robot);
        return true;
    }

    public bool Move(Map map, Position position)
    {
        if (!map.ChangePetPosition(Pos, position))
        {
            Console.Error.WriteLine($"Cannot move dog from {Pos} to {position}.");
            return false;
        }
        
        Pos = position;
        Console.WriteLine($"Dog moved to ({position.X}, {position.Y}).");
        return true;
    }

    private void BiteRobot(Robot robot)
    {
        robot.ReceiveDamage(BiteDamage);
        Console.WriteLine($"Dog bit the robot, battery is now {robot.Battery}.");
    }

    private Position StepTowards(Position target)
    {
        if (target.X != Pos.X) return Pos with { X = Pos.X + Math.Sign(target.X - Pos.X) };
        if (target.Y != Pos.Y) return Pos with { Y = Pos.Y + Math.Sign(target.Y - Pos.Y) };
        return Pos;
    }
}
