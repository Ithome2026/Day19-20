using test.Support;
using static test.Support.TestConstants;

namespace test;

public class ItemSelectionCharacterizationTests
{
    [Fact]
    public void 機率表沒有任何累積值涵蓋抽樣時_會退回第一個道具()
    {
        var service = new GachaServiceTestHarness().Create(
            new Dictionary<string, decimal>
            {
                ["fallback"] = NoCoverageRate,
                ["other"]    = NoCoverageRate
            });

        var result = service.Pull(DefaultPlayerId);

        Assert.False(result.IsPity);
        Assert.Equal("fallback", result.Item.Id);
        Assert.Equal("fallback", result.Item.Name);
        Assert.False(result.Item.IsRare);
    }

    [Fact]
    public void 第一個累積機率已涵蓋抽樣時_不會繼續選擇後續道具()
    {
        var service = new GachaServiceTestHarness().Create(
            new Dictionary<string, decimal>
            {
                ["first"]  = FullCoverageRate,
                ["second"] = NoCoverageRate
            });

        var result = service.Pull(DefaultPlayerId);

        Assert.Equal("first", result.Item.Id);
    }

    [Fact]
    public void 機率由前往後正確累積_使後續道具也能被選中()
    {
        var service = new GachaServiceTestHarness().Create(
            new Dictionary<string, decimal>
            {
                ["first"]  = NoCoverageRate,
                ["target"] = FullCoverageRate - NoCoverageRate  
            });

        var result = service.Pull(DefaultPlayerId);

        Assert.Equal("target", result.Item.Id);
    }

    [Fact]
    public void 機率表為空時_普通抽卡會拋出InvalidOperationException()
    {
        var service = new GachaServiceTestHarness().Create([]);

        var action = () => service.Pull(DefaultPlayerId);

        Assert.Throws<InvalidOperationException>(action);
    }
}
