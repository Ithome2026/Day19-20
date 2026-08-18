namespace src;

public interface IInventoryRepository
{
    void Deduct(string itemId);
    bool HasStock(string itemId);
}
