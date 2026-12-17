using RobotVacuumMapStarter;

namespace RobotVacuum.Model;

public sealed class Robot : IMovable
{
    public int MaxBattery { get; }
    public Position Pos { get; private set; }
    public int Battery { get; private set; }

    public Robot(Position pos, int maxBattery)
    {
        Pos = pos;
        MaxBattery = maxBattery;
        Battery = maxBattery;
    }

    public bool Move(Map map, Position position)
    {
        if (!map.IsWalkable(position))
        {
            Console.Error.WriteLine($"Tile {position} is not walkable.");
            return false;
        }

        if (map.Pets.Any(pet => pet.Position == position))
        {
            Console.Error.WriteLine($"Tile {position} is occupied by a pet.");
            return false;
        }

        if (!map.MoveRobot(position))
        {
            Console.Error.WriteLine($"Cannot move robot from {Pos} to {position}.");
            return false;
        }
            
        Pos = position;
        DecrementBattery(1);
        return true;
    }

    public bool Clean(Map map)
    {
        if (!map.ModifyDust(Pos, add: false))
        {
            Console.WriteLine("No dust on this tile");
            return false;
        }

        DecrementBattery(1);
        return true;
    }

    public void FinishTurn(Map map)
    {
        if (map[Pos] != Tile.Charger) return;
        Charging();
    }

    public void ReceiveDamage(int damage) => Battery = Math.Max(0, Battery - damage);

    private void DecrementBattery(int amount) => Battery = Math.Max(0, Battery - amount);

    private void Charging() => Battery = Math.Min(MaxBattery, Battery + 5);
}
