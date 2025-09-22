namespace DomainLayer.Contracts
{
    public interface ICacheRepository
    {
        Task<string>GetAsync(string Cachekey);
        Task SetAsync(string Cachekey, string Cachevalue,TimeSpan TimeToLive);
    }
}
