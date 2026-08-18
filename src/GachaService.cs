namespace src;

public class GachaService
{
    private readonly Dictionary<string, decimal> _rateTable;
    private readonly int _pityThreshold;

    private int  _pullCount;
    private bool _isGuaranteed;

    private readonly IInventoryRepository   _inventory;
    private readonly IPullHistoryRepository _historyRepo;
    private readonly INotificationService   _notification;

    public GachaService(
        Dictionary<string, decimal> rateTable,
        int pityThreshold,
        IInventoryRepository inventory,
        IPullHistoryRepository historyRepo,
        INotificationService notification)
    {
        _rateTable    = rateTable;
        _pityThreshold = pityThreshold;
        _inventory    = inventory;
        _historyRepo  = historyRepo;
        _notification = notification;
    }

    public PullResult Pull(string playerId)
    {
        var isPity = CheckPityCondition();
        var item   = isPity ? GetGuaranteedItem() : SelectItemByRate();
        var result = new PullResult(item, isPity);

        IncrementPityCounter();
        if (isPity) ResetPityCounter();

        DeductInventory(item.Id);
        RecordHistory(playerId, result);
        if (item.IsRare) NotifyRareItem(playerId, item.Id);

        return result;
    }

    private Item SelectItemByRate()
    {
        var roll = (decimal)Random.Shared.NextDouble();
        decimal cumulative = 0;
        foreach (var (itemId, rate) in _rateTable)
        {
            cumulative += rate;
            if (roll <= cumulative)
                return new Item { Id = itemId, Name = itemId, IsRare = false };
        }
        var first = _rateTable.Keys.First();
        return new Item { Id = first, Name = first, IsRare = false };
    }

    private Item GetGuaranteedItem()
        => new Item { Id = "guaranteed_rare", Name = "Guaranteed Rare", IsRare = true };

    private bool CheckPityCondition()
        => _pullCount >= _pityThreshold || _isGuaranteed;

    private void IncrementPityCounter() => _pullCount++;

    private void ResetPityCounter()
    {
        _pullCount     = 0;
        _isGuaranteed  = false;
    }

    public int GetPityProgress(string playerId) => _pullCount;

    private void DeductInventory(string itemId) => _inventory.Deduct(itemId);

    public bool HasStock(string itemId) => _inventory.HasStock(itemId);

    private void RecordHistory(string playerId, PullResult result)
        => _historyRepo.Record(playerId, result);

    public List<PullHistory> GetHistory(string playerId)
        => _historyRepo.GetHistory(playerId);

    private void NotifyRareItem(string playerId, string itemId)
        => _notification.NotifyRareItem(playerId, itemId);

    public GachaReport GenerateReport(string playerId)
    {
        var history = _historyRepo.GetHistory(playerId);
        return new GachaReport
        {
            PlayerId      = playerId,
            TotalSpending = SumSpending(history),
            PullCount     = history.Count
        };
    }

    private decimal SumSpending(List<PullHistory> history)
        => history.Sum(h => h.Cost);
}
