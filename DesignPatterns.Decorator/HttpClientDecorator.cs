namespace DesignPatterns.Decorator
{
    public abstract class HttpClientDecorator : IHttpClient
    {
        protected readonly IHttpClient _inner;
        protected HttpClientDecorator(IHttpClient inner) => _inner = inner;
        public abstract Task<string> GetAsync(string url);
    }
}
