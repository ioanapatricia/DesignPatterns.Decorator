namespace DesignPatterns.Decorator
{
    public class CachingHttpClient : HttpClientDecorator
    {
        private readonly Dictionary<string, string> _cache = new();

        public CachingHttpClient(IHttpClient inner) : base(inner) { }

        public override async Task<string> GetAsync(string url)
        {
            if (_cache.TryGetValue(url, out var cached))
            {
                Console.WriteLine($"Cache hit: {url}");
                return cached;
            }
            var result = await _inner.GetAsync(url);
            _cache[url] = result;
            return result;
        }
    }
}
