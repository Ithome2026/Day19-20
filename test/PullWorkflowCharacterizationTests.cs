using test.Support;
using static test.Support.TestConstants;

namespace test;

public class PullWorkflowCharacterizationTests
{
    [Fact]
    public void 一般抽卡完成後_扣除庫存並記錄歷史但不通知稀有道具()
    {
        var harness = new GachaServiceTestHarness();
        var service = harness.Create();

        var result = service.Pull(DefaultPlayerId);

        Assert.Equal("common", result.Item.Id);
        Assert.False(result.IsPity);
        Assert.Equal(["common"], harness.Inventory.DeductedItemIds);

        var recordedPull = Assert.Single(harness.History.RecordedPulls);
        Assert.Equal(DefaultPlayerId, recordedPull.PlayerId);
        Assert.Same(result, recordedPull.Result);
        Assert.Empty(harness.Notification.Notifications);
    }

    [Fact]
    public void 保底抽卡完成後_扣除庫存記錄歷史並通知稀有道具()
    {
        var harness = new GachaServiceTestHarness();
        var service = harness.Create(pityThreshold: 0);

        var result = service.Pull(DefaultPlayerId);

        Assert.Equal("guaranteed_rare", result.Item.Id);
        Assert.True(result.Item.IsRare);
        Assert.True(result.IsPity);
        Assert.Equal(["guaranteed_rare"], harness.Inventory.DeductedItemIds);

        var recordedPull = Assert.Single(harness.History.RecordedPulls);
        Assert.Equal(DefaultPlayerId, recordedPull.PlayerId);
        Assert.Same(result, recordedPull.Result);
        Assert.Equal(
            [(DefaultPlayerId, "guaranteed_rare")],
            harness.Notification.Notifications);
    }
}
