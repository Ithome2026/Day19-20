using src;

namespace test.Support;

internal sealed class RecordingInventoryRepository : IInventoryRepository
{
    public List<string> DeductedItemIds { get; } = [];
    public HashSet<string> ItemsInStock { get; } = [];

    public void Deduct(string itemId) => DeductedItemIds.Add(itemId);

    public bool HasStock(string itemId) => ItemsInStock.Contains(itemId);
}

internal sealed class RecordingPullHistoryRepository : IPullHistoryRepository
{
    public List<(string PlayerId, PullResult Result)> RecordedPulls { get; } = [];
    public List<string> RequestedPlayerIds { get; } = [];
    public List<PullHistory> HistoryToReturn { get; set; } = [];

    public void Record(string playerId, PullResult result)
        => RecordedPulls.Add((playerId, result));

    public List<PullHistory> GetHistory(string playerId)
    {
        RequestedPlayerIds.Add(playerId);
        return HistoryToReturn;
    }
}

internal sealed class RecordingNotificationService : INotificationService
{
    public List<(string PlayerId, string ItemId)> Notifications { get; } = [];

    public void NotifyRareItem(string playerId, string itemId)
        => Notifications.Add((playerId, itemId));
}
