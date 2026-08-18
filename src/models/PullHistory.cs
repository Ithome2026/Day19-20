namespace src;

public class PullHistory
{
    public string PlayerId { get; init; } = string.Empty;
    public string ItemId { get; init; } = string.Empty;
    public bool IsPity { get; init; }
    public DateTime PulledAt { get; init; }
    public decimal Cost { get; init; }
}
