namespace RobotVacuum.Model;

public sealed record GameSnapshot(
    GameState State,
    int Turn,
    int AP,
    int APMax,
    int Battery,
    int BatteryMax,
    MapSnapshot Map);
