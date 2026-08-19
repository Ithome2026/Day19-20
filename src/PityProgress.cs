namespace src;

public class PityProgress
{
    public int PullCount { get; private set; }
    private readonly int _threshold;
    private bool _isGuaranteed;

    public PityProgress(int threshold)
    {
        _threshold = threshold;
    }

    public bool CheckCondition()
        => PullCount >= _threshold || _isGuaranteed;

    public void Increment() => PullCount++;

    public void Reset()
    {
        PullCount     = 0;
        _isGuaranteed  = false;
    }
}