using RobotVacuum.Model;

namespace RobotVacuum.App;

public sealed class JSONSaveService : IGameSaver, IGameLoader
{
    public void Save(string path, GameMode game) => throw new NotImplementedException();

    public GameMode Load(string path) => throw new NotImplementedException();
}
