using test.Support;

namespace test;

public class InventoryCharacterizationTests
{
    private const string ItemId = "item-1";

    [Fact]
    public void 有庫存時_查詢回傳true()
    {
        var harness = new GachaServiceTestHarness();
        harness.Inventory.ItemsInStock.Add(ItemId);

        Assert.True(harness.Create().HasStock(ItemId));
    }

    [Fact]
    public void 無庫存時_查詢回傳false()
    {
        Assert.False(new GachaServiceTestHarness().Create().HasStock(ItemId));
    }
}
