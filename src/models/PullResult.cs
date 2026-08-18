namespace src;

public class PullResult
{
    public Item Item { get; }
    public bool IsPity { get; }

    public PullResult(Item item, bool isPity)
    {
        Item = item;
        IsPity = isPity;
    }
}
