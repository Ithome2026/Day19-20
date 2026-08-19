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
    
    public bool ResolvePull()
    {
        var isPity = CheckCondition();
        Increment();
        if (isPity) Reset();
        
        return isPity;
    }

    private bool CheckCondition()
        => PullCount >= _threshold || _isGuaranteed;

    private void Increment() => PullCount++;

    private void Reset()
    {
        PullCount     = 0;
        _isGuaranteed  = false;
    }
}