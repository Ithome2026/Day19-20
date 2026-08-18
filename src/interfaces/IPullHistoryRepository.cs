namespace src;

public interface IPullHistoryRepository
{
    void Record(string playerId, PullResult result);
    List<PullHistory> GetHistory(string playerId);
}
