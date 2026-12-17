using RobotVacuumMapStarter;

namespace RobotVacuum.Model;

public sealed record MapSnapshot(
    int Seed,
    Position Robot,
    IReadOnlyList<PetSpawn> Pets,
    IReadOnlyList<Position> Dust);
