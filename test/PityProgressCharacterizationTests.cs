using src;
using test.Support;
using static test.Support.TestConstants;

namespace test;

public class PityProgressCharacterizationTests
{
    [Fact]
    public void 未達門檻時_抽卡不會觸發保底且進度增加()
    {
        var service = new GachaServiceTestHarness().Create();

        var result = service.Pull(DefaultPlayerId);

        Assert.False(result.IsPity);
        Assert.Equal(1, service.GetPityProgress(DefaultPlayerId));
    }

    [Fact]
    public void 進度等於門檻時_下一抽會觸發保底並歸零()
    {
        var service = new GachaServiceTestHarness().Create(pityThreshold: 2);
        AdvancePityWithoutTriggering(service, times: 2);

        var result = service.Pull(DefaultPlayerId);

        Assert.True(result.IsPity);
        Assert.Equal("guaranteed_rare", result.Item.Id);
        Assert.Equal("Guaranteed Rare", result.Item.Name);
        Assert.Equal(0, service.GetPityProgress(DefaultPlayerId));
    }

    [Fact]
    public void 保底歸零後_下一抽會重新開始普通累積()
    {
        var service = new GachaServiceTestHarness().Create(pityThreshold: 2);
        AdvancePityWithoutTriggering(service, times: 2);
        service.Pull(DefaultPlayerId);

        var result = service.Pull(DefaultPlayerId);

        Assert.False(result.IsPity);
        Assert.Equal(1, service.GetPityProgress(DefaultPlayerId));
    }

    private static void AdvancePityWithoutTriggering(GachaService service, int times)
    {
        for (var i = 0; i < times; i++)
            service.Pull(DefaultPlayerId);
    }
}
