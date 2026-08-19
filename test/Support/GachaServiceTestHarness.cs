using src;

namespace test.Support;

internal sealed class GachaServiceTestHarness
{
    public RecordingInventoryRepository Inventory { get; } = new();
    public RecordingPullHistoryRepository History { get; } = new();
    public RecordingNotificationService Notification { get; } = new();

    public GachaService Create(
        Dictionary<string, decimal>? rateTable = null,
        int pityThreshold = 2)
        => new(
            rateTable ?? new Dictionary<string, decimal> { ["common"] = 1m },
            pityThreshold,
            Inventory,
            History,
            Notification);
}
