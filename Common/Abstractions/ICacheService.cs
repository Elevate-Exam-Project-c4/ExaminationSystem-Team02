namespace exam_system.Common.Abstractions
{
    public interface ICacheService
    {
        Task<T?> GetAsync<T>(
            string key,
            CancellationToken cancellationToken)
            where T : class;
        Task SetAsync<T>(
           string key,
           T data,
           TimeSpan expiration,
           CancellationToken cancellationToken)
           where T : class;
    }
}
