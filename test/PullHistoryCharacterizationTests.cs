using src;
using test.Support;
using static test.Support.TestConstants;

namespace test;

public class PullHistoryCharacterizationTests
{
    [Fact]
    public void 查詢歷史時_會回傳目前保存的紀錄()
    {
        var firstPulledAt  = new DateTime(2026, 8, 18, 10, 0, 0, DateTimeKind.Utc);
        var secondPulledAt = new DateTime(2026, 8, 18, 10, 1, 0, DateTimeKind.Utc);
        var harness = new GachaServiceTestHarness();
        harness.History.HistoryToReturn =
        [
            CommonPull(DefaultPlayerId, firstPulledAt),
            PityPull(DefaultPlayerId, secondPulledAt)
        ];
        var service = harness.Create();

        var history = service.GetHistory(DefaultPlayerId);

        Assert.Equal([DefaultPlayerId], harness.History.RequestedPlayerIds);
        Assert.Collection(
            history,
            first  => AssertCommonPull(first,  DefaultPlayerId, firstPulledAt),
            second => AssertPityPull(second, DefaultPlayerId, secondPulledAt));
    }

    private static PullHistory CommonPull(string playerId, DateTime pulledAt)
        => new() { PlayerId = playerId, ItemId = "common", IsPity = false, PulledAt = pulledAt, Cost = 10m };

    private static PullHistory PityPull(string playerId, DateTime pulledAt)
        => new() { PlayerId = playerId, ItemId = "guaranteed_rare", IsPity = true, PulledAt = pulledAt, Cost = 10m };

    private static void AssertCommonPull(PullHistory entry, string playerId, DateTime pulledAt)
    {
        Assert.Equal(playerId,    entry.PlayerId);
        Assert.Equal("common",    entry.ItemId);
        Assert.False(entry.IsPity);
        Assert.Equal(pulledAt,    entry.PulledAt);
        Assert.Equal(10m,         entry.Cost);
    }

    private static void AssertPityPull(PullHistory entry, string playerId, DateTime pulledAt)
    {
        Assert.Equal(playerId,          entry.PlayerId);
        Assert.Equal("guaranteed_rare", entry.ItemId);
        Assert.True(entry.IsPity);
        Assert.Equal(pulledAt,          entry.PulledAt);
        Assert.Equal(10m,               entry.Cost);
    }
}
