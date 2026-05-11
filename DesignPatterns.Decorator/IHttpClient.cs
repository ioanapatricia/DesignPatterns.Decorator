namespace DesignPatterns.Decorator
{
    public interface IHttpClient
    {
        Task<string> GetAsync(string url);
    }
}
