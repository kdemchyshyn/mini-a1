using RobotVacuumMapStarter;

namespace RobotVacuum.Model;

public interface IMovable
{
    Position Pos { get; }
    bool Move(Map map, Position position);
}
