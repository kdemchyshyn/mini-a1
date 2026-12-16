namespace RobotVacuumMapStarter;

// You're free to refactor this code if needed

public enum Tile { Wall, Floor, Charger }
public enum PetKind { Cat, Dog }

public readonly record struct Position(int X, int Y)
{
    public IEnumerable<Position> Neighbours()
    {
        yield return this with { Y = Y - 1 };
        yield return this with { X = X + 1 };
        yield return this with { Y = Y + 1 };
        yield return this with { X = X - 1 };
    }
}

public sealed record PetSpawn(PetKind Kind, Position Position);

// Generated or parsed terrain and starting positions, not live game state.
// Walls include the outer walls, the inner walls between rooms and the furniture.
public sealed class Map
{
    private readonly Tile[,] tiles;

    public int Width => tiles.GetLength(1);
    public int Height => tiles.GetLength(0);
    public int? Seed { get; }
    public Position RobotStart { get; }
    public IReadOnlyList<Position> Dust { get; }

    // In reading order: left to right, top to bottom.
    public IReadOnlyList<PetSpawn> Pets { get; }

    public Tile this[int x, int y] => tiles[y, x];
    public Tile this[Position position] => tiles[position.Y, position.X];

    internal Map(Tile[,] tiles, int? seed, Position robotStart, IEnumerable<Position> dust,
        IEnumerable<PetSpawn> pets)
    {
        this.tiles = tiles;
        Seed = seed;
        RobotStart = robotStart;
        Dust = dust.OrderBy(p => p.Y).ThenBy(p => p.X).ToArray().AsReadOnly();
        Pets = pets.OrderBy(p => p.Position.Y).ThenBy(p => p.Position.X).ToArray().AsReadOnly();
    }

    public bool Contains(Position position) =>
        position.X >= 0 && position.X < Width &&
        position.Y >= 0 && position.Y < Height;

    public bool IsWalkable(Position position) => Contains(position) && this[position] != Tile.Wall;
}
