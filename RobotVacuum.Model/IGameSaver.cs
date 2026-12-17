namespace RobotVacuum.Model;

public interface IGameSaver
{
    void Save(string path, GameMode game);
}
