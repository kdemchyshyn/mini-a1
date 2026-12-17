using System.Text.Json;
using RobotVacuum.Model;
using RobotVacuumMapStarter;

namespace RobotVacuum.App;

public sealed class JSONSaveService : IGameSaver, IGameLoader
{
    public bool Save(string path, GameMode game)
    {
        try
        {
            using var stream = new FileStream(path, FileMode.Create, FileAccess.Write);
            JsonSerializer.Serialize(stream, game.Save());
            return true;
        }
        catch (Exception e) when (IsFileOrDataError(e))
        {
            return false;
        }
    }

    public GameMode? Load(string path)
    {
        try
        {
            using var stream = new FileStream(path, FileMode.Open, FileAccess.Read);
            var snapshot = JsonSerializer.Deserialize<GameSnapshot>(stream);
            return snapshot is null ? null : Restore(snapshot);
        }
        catch (Exception e) when (IsFileOrDataError(e))
        {
            return null;
        }
    }

    private static bool IsFileOrDataError(Exception e) =>
        e is IOException or UnauthorizedAccessException or JsonException or InvalidDataException;

    private static GameMode Restore(GameSnapshot snapshot)
    {
        var saved = snapshot.Map;
        var map = new MapGenerator().Generate(saved.Seed);

        map.MoveRobot(saved.Robot);

        foreach (var dust in map.Dust.ToList())
            map.ModifyDust(dust, add: false);
        foreach (var dust in saved.Dust)
            map.ModifyDust(dust, add: true);
        
        for (var i = saved.Pets.Count - 1; i >= 0; i--)
            map.ChangePetPosition(map.Pets[i].Position, saved.Pets[i].Position);

        return new GameMode(snapshot.State, snapshot.AP, snapshot.APMax, snapshot.Turn,
            map, snapshot.Battery, snapshot.BatteryMax);
    }
}
