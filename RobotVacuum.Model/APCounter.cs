namespace RobotVacuum.Model;

public sealed class APCounter
{
    private int maxValue;
    public int AP { get; private set; }

    public APCounter(int ap)
    {
        maxValue = ap;
        AP = maxValue;
    }

    public void Reset() => AP = maxValue;
    public void Decrement() => AP--;
}
