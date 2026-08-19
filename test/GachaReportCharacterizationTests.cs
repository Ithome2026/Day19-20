using src;
using test.Support;
using static test.Support.TestConstants;

namespace test;

public class GachaReportCharacterizationTests
{
    [Fact]
    public void 產生報表時_會彙總玩家抽卡次數與消費金額()
    {
        var harness = new GachaServiceTestHarness();
        harness.History.HistoryToReturn =
        [
            new PullHistory { PlayerId = DefaultPlayerId, Cost = 10m },
            new PullHistory { PlayerId = DefaultPlayerId, Cost = 15m }
        ];
        var service = harness.Create();

        var report = service.GenerateReport(DefaultPlayerId);

        Assert.Equal([DefaultPlayerId], harness.History.RequestedPlayerIds);
        Assert.Equal(DefaultPlayerId, report.PlayerId);
        Assert.Equal(2, report.PullCount);
        Assert.Equal(25m, report.TotalSpending);
    }
}
